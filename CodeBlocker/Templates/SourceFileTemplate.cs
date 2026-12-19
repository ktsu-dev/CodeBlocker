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
	/// The only attributes a file can carry are global ones (<c>assembly:</c>, <c>module:</c>), and
	/// C# only accepts them after every using directive and before the namespace. So when the file
	/// has attributes, its usings come first, then the attributes, then the namespace; that is the one
	/// order in which an attribute can be named through the file's own usings. A file with no
	/// attributes keeps the usings inside its file-scoped namespace.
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
		// A list of only blank attributes writes none, so it must not move the usings either.
		if (TemplateRendering.NonBlank(template.Attributes).Count > 0)
		{
			codeBlocker.WriteUsings(template.Usings);
			codeBlocker.AddAttributes(template.Attributes);
			codeBlocker.NewLine();
			codeBlocker.WriteFileScopedNamespace(template.Namespace);
		}
		else
		{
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
