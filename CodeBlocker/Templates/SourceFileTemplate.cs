// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.CodeBlocker.Templates;

using Polyfills;
using System.Collections.ObjectModel;

/// <summary>
/// Describes a whole source file: its namespace, its using directives, and the types it declares.
/// </summary>
/// <remarks>
/// The inherited <see cref="TemplateBase.Keywords"/> have no place in a file, and
/// <see cref="SourceFileTemplateExtensions.AddSourceFile"/> refuses any that are not blank. The
/// inherited <see cref="TemplateBase.Documentation"/> is written as plain <c>//</c> comment lines.
/// </remarks>
public class SourceFileTemplate : TemplateBase
{
	/// <summary>
	/// Gets or sets the file name. The model does not write this anywhere; it is carried so a
	/// generator can hand it to whatever writes the file out.
	/// </summary>
	public string FileName { get; set; } = string.Empty;

	/// <summary>Gets or sets the namespace. Empty or whitespace writes no namespace declaration.</summary>
	public string Namespace { get; set; } = string.Empty;

	/// <summary>
	/// Gets the namespaces to import, without the <c>using</c> keyword or trailing semicolon.
	/// </summary>
	/// <remarks>
	/// When <see cref="Namespace"/> is set the usings are written inside it, so they bind relative to
	/// it, and global <see cref="TemplateBase.Attributes"/> written before the namespace cannot use
	/// them: name an attribute's type fully qualified.
	/// </remarks>
	public Collection<string> Usings { get; } = [];

	/// <summary>Gets the types declared in the file.</summary>
	public Collection<ClassTemplate> Classes { get; } = [];
}

/// <summary>
/// Extension methods for writing whole source files.
/// </summary>
public static class SourceFileTemplateExtensions
{
	/// <summary>
	/// Writes a source file: its shared parts, its namespace, its using directives, and its types.
	/// </summary>
	/// <param name="codeBlocker">The <see cref="CodeBlocker"/> to write to.</param>
	/// <param name="template">The file to write.</param>
	/// <returns>The same <see cref="CodeBlocker"/>, for chaining.</returns>
	/// <remarks>
	/// <para>
	/// When the file has a namespace, its usings are always written inside the file-scoped
	/// namespace, so a relative using such as <c>Models</c> binds to <c>Contoso.Widgets.Models</c>
	/// whether or not the file has attributes. The only attributes a file can carry are global ones
	/// (<c>assembly:</c>, <c>module:</c>), and C# only accepts them before the namespace, so they are
	/// written first and are not in scope of the file's usings: name their types fully qualified, for
	/// example <c>assembly: System.CLSCompliant(true)</c>.
	/// </para>
	/// <para>
	/// A file with no namespace writes its usings first and then its attributes, which is the only
	/// order C# accepts at compilation-unit level.
	/// </para>
	/// <para>
	/// <see cref="TemplateBase.Documentation"/> is written as plain <c>//</c> comment lines, because
	/// a <c>///</c> block above a namespace or using directive documents nothing (CS1587).
	/// </para>
	/// </remarks>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="codeBlocker"/> or <paramref name="template"/> is <see langword="null"/>.
	/// </exception>
	/// <exception cref="InvalidOperationException">
	/// A type in the file would be refused when written, or <see cref="TemplateBase.Keywords"/> holds
	/// a keyword that is not blank: a file has nothing a modifier could apply to, and in front of a
	/// namespace it does not compile (CS1671). Nothing is written.
	/// </exception>
	public static CodeBlocker AddSourceFile(this CodeBlocker codeBlocker, SourceFileTemplate template)
	{
		Ensure.NotNull(codeBlocker);
		Ensure.NotNull(template);

		using CodeBlocker.TemplateWriteScope scope = codeBlocker.BeginTemplateWrite();

		// Checked before the header is written, so a type that would be refused leaves nothing
		// behind rather than a file holding only the types before it.
		ValidateAll(codeBlocker, template.Classes);
		if (TemplateRendering.NonBlank(template.Keywords).Count > 0)
		{
			throw new InvalidOperationException(
				"A source file cannot carry keywords: a namespace declaration cannot have modifiers (CS1671). " +
				"Put modifiers on the types in the file instead.");
		}

		WriteDocumentationAsComments(codeBlocker, template.Documentation);
		codeBlocker.AddComments(template.Comments);
		// A list of only blank attributes writes none, so it must not leave a blank line either.
		bool hasAttributes = TemplateRendering.NonBlank(template.Attributes).Count > 0;
		if (string.IsNullOrWhiteSpace(template.Namespace))
		{
			// With no namespace every using is at compilation-unit level, where C# only accepts
			// global attributes after the last using directive.
			codeBlocker.WriteUsings(template.Usings);
			if (hasAttributes)
			{
				codeBlocker.AddAttributes(template.Attributes);
				codeBlocker.NewLine();
			}
		}
		else
		{
			// The usings stay inside the namespace whether or not the file has attributes, so a
			// relative using such as "Models" binds the same way in both cases.
			if (hasAttributes)
			{
				codeBlocker.AddAttributes(template.Attributes);
				codeBlocker.NewLine();
			}

			codeBlocker.WriteFileScopedNamespace(template.Namespace);
			codeBlocker.WriteUsings(template.Usings);
		}

		codeBlocker.AddClasses(template.Classes);
		return codeBlocker;
	}

	/// <summary>
	/// Writes each type followed by a blank line.
	/// </summary>
	/// <param name="codeBlocker">The <see cref="CodeBlocker"/> to write to.</param>
	/// <param name="classes">The types to write.</param>
	/// <returns>The same <see cref="CodeBlocker"/>, for chaining.</returns>
	/// <exception cref="ArgumentNullException">
	/// <paramref name="codeBlocker"/> or <paramref name="classes"/>, or one of the types, is
	/// <see langword="null"/>. Nothing is written.
	/// </exception>
	/// <exception cref="InvalidOperationException">
	/// One of the types would be refused when written. Nothing is written.
	/// </exception>
	public static CodeBlocker AddClasses(this CodeBlocker codeBlocker, IEnumerable<ClassTemplate> classes)
	{
		Ensure.NotNull(codeBlocker);
		Ensure.NotNull(classes);

		List<ClassTemplate> classList = [.. classes];
		using CodeBlocker.TemplateWriteScope scope = codeBlocker.BeginTemplateWrite();
		ValidateAll(codeBlocker, classList);

		foreach (ClassTemplate classTemplate in classList)
		{
			codeBlocker.AddClass(classTemplate);
			codeBlocker.NewLine();
		}

		return codeBlocker;
	}

	/// <summary>
	/// Writes a file's documentation as plain <c>//</c> lines. Nothing in a file outside its types can
	/// take an XML doc comment, so a <c>///</c> block there raises CS1587.
	/// </summary>
	private static void WriteDocumentationAsComments(CodeBlocker codeBlocker, DocComment? documentation)
	{
		if (documentation is null)
		{
			return;
		}

		// Rendered first and then written, so a doc comment that would be refused throws before
		// anything reaches the file.
		using CodeBlocker scratch = CodeBlocker.Create(CodeBlocker.DefaultIndentString, NewLines.Lf);
		documentation.WriteTo(scratch);

		foreach (string line in scratch.ToString().Split('\n'))
		{
			if (line.Length == 0)
			{
				continue;
			}

			codeBlocker.WriteLine(line.StartsWith("///", StringComparison.Ordinal) ? line[1..] : line);
		}
	}

	private static void ValidateAll(CodeBlocker codeBlocker, IEnumerable<ClassTemplate> classes)
	{
		foreach (ClassTemplate classTemplate in classes)
		{
			Ensure.NotNull(classTemplate);
			if (!codeBlocker.IsChecked(classTemplate))
			{
				classTemplate.Validate(codeBlocker);
			}
		}
	}
}
