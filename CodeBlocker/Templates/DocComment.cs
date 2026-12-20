// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.CodeBlocker.Templates;

using Polyfills;
using System.Collections.ObjectModel;
using System.Text;

/// <summary>
/// One named XML documentation tag: a <c>&lt;param&gt;</c>, <c>&lt;typeparam&gt;</c> or
/// <c>&lt;exception&gt;</c> entry.
/// </summary>
public class DocTag
{
	/// <summary>
	/// Gets or sets the tag's identifying attribute: the parameter or type parameter name, or for an
	/// exception the <c>cref</c>.
	/// </summary>
	public string Name { get; set; } = string.Empty;

	/// <summary>Gets or sets the tag's description.</summary>
	public string Text { get; set; } = string.Empty;
}

/// <summary>
/// Describes a member's XML documentation as data rather than as pre-formatted comment lines.
/// </summary>
/// <remarks>
/// Assembling doc comments by hand means every generator re-derives which tags go in which order,
/// how a long description wraps, and how a multi-line <c>&lt;remarks&gt;</c> is prefixed — and
/// nothing escapes the content, so a description that happens to contain <c>&lt;</c> or <c>&amp;</c>
/// produces malformed XML and trips the compiler's doc-comment warnings. This owns all of that.
/// </remarks>
public class DocComment
{
	/// <summary>
	/// Gets or sets a value indicating whether text content is XML-escaped when written. Defaults to
	/// <see langword="true"/>; clear it when the text deliberately embeds markup such as
	/// <c>&lt;c&gt;</c> or <c>&lt;see cref="…"/&gt;</c>, in which case escaping is the caller's job.
	/// </summary>
	public bool EscapeText { get; set; } = true;

	/// <summary>
	/// Gets or sets a value indicating whether the documentation is inherited, written as
	/// <c>&lt;inheritdoc/&gt;</c> ahead of anything else.
	/// </summary>
	public bool InheritDoc { get; set; }

	/// <summary>
	/// Gets or sets the <c>cref</c> of the member to inherit documentation from. Ignored unless
	/// <see cref="InheritDoc"/> is set; empty or white space writes a bare <c>&lt;inheritdoc/&gt;</c>.
	/// </summary>
	public string InheritDocCref { get; set; } = string.Empty;

	/// <summary>Gets or sets the <c>&lt;summary&gt;</c> text.</summary>
	public string? Summary { get; set; }

	/// <summary>Gets or sets the <c>&lt;remarks&gt;</c> text.</summary>
	public string? Remarks { get; set; }

	/// <summary>Gets or sets the <c>&lt;returns&gt;</c> text.</summary>
	public string? Returns { get; set; }

	/// <summary>Gets or sets the <c>&lt;value&gt;</c> text, describing what a property holds.</summary>
	public string? Value { get; set; }

	/// <summary>Gets the <c>&lt;typeparam&gt;</c> entries, keyed by type parameter name.</summary>
	public Collection<DocTag> TypeParams { get; } = [];

	/// <summary>Gets the <c>&lt;param&gt;</c> entries, keyed by parameter name.</summary>
	public Collection<DocTag> Params { get; } = [];

	/// <summary>
	/// Gets the <c>&lt;exception&gt;</c> entries, keyed by exception type <c>cref</c>. An entry whose
	/// <see cref="DocTag.Name"/> is <see langword="null"/>, empty or white space is skipped: it would
	/// be written as <c>cref=""</c>, which the compiler reports as CS1584.
	/// </summary>
	public Collection<DocTag> Exceptions { get; } = [];

	/// <summary>
	/// Gets the <c>&lt;seealso&gt;</c> <c>cref</c> values. A <see langword="null"/>, empty or white
	/// space entry is skipped.
	/// </summary>
	public Collection<string> SeeAlso { get; } = [];

	/// <summary>
	/// Gets a value indicating whether this comment would write anything at all.
	/// </summary>
	public bool IsEmpty =>
		!InheritDoc
		&& string.IsNullOrEmpty(Summary)
		&& string.IsNullOrEmpty(Remarks)
		&& string.IsNullOrEmpty(Returns)
		&& string.IsNullOrEmpty(Value)
		&& TypeParams.Count == 0
		&& Params.Count == 0
		&& !WrittenExceptions.Any()
		&& !WrittenSeeAlso.Any();

	/// <summary>Gets the <see cref="Exceptions"/> entries that are written: those with a cref.</summary>
	private IEnumerable<DocTag> WrittenExceptions =>
		Exceptions.Where(exception => exception is not null && !string.IsNullOrWhiteSpace(exception.Name));

	/// <summary>Gets the <see cref="SeeAlso"/> entries that are written: those that are not blank.</summary>
	private IEnumerable<string> WrittenSeeAlso => TemplateRendering.NonBlank(SeeAlso);

	/// <summary>
	/// Writes the documentation in the canonical tag order: <c>inheritdoc</c>, <c>summary</c>,
	/// <c>typeparam</c>, <c>param</c>, <c>returns</c>, <c>value</c>, <c>exception</c>,
	/// <c>remarks</c>, <c>seealso</c>.
	/// </summary>
	/// <param name="codeBlocker">The <see cref="CodeBlocker"/> to write to.</param>
	/// <exception cref="ArgumentNullException"><paramref name="codeBlocker"/> is <see langword="null"/>.</exception>
	/// <exception cref="ArgumentException">
	/// <see cref="InheritDocCref"/>, a <see cref="SeeAlso"/> entry, or the <see cref="DocTag.Name"/> of
	/// a <see cref="TypeParams"/>, <see cref="Params"/> or <see cref="Exceptions"/> entry contains a
	/// line break; or <see cref="TypeParams"/>, <see cref="Params"/> or <see cref="Exceptions"/> holds
	/// a <see langword="null"/> entry, or a <see cref="TypeParams"/> or <see cref="Params"/> entry has a
	/// <see langword="null"/> <see cref="DocTag.Name"/>. Nothing is written.
	/// </exception>
	public void WriteTo(CodeBlocker codeBlocker)
	{
		Ensure.NotNull(codeBlocker);

		// Checked before the first line is written: a cref or name cannot be split across /// lines
		// the way element text is, and left as it is the rest of it would be compiled as code.
		ValidateAttributes();

		if (InheritDoc)
		{
			codeBlocker.WriteLine(string.IsNullOrWhiteSpace(InheritDocCref)
				? "/// <inheritdoc/>"
				: $"/// <inheritdoc cref=\"{EscapeAttribute(InheritDocCref)}\"/>");
		}

		WriteElement(codeBlocker, "summary", null, Summary);

		foreach (DocTag typeParam in TypeParams)
		{
			WriteNamedElement(codeBlocker, "typeparam", $" name=\"{EscapeAttribute(typeParam.Name)}\"", typeParam.Text);
		}

		foreach (DocTag param in Params)
		{
			WriteNamedElement(codeBlocker, "param", $" name=\"{EscapeAttribute(param.Name)}\"", param.Text);
		}

		WriteElement(codeBlocker, "returns", null, Returns);
		WriteElement(codeBlocker, "value", null, Value);

		foreach (DocTag exception in WrittenExceptions)
		{
			WriteNamedElement(codeBlocker, "exception", $" cref=\"{EscapeAttribute(exception.Name)}\"", exception.Text);
		}

		WriteElement(codeBlocker, "remarks", null, Remarks);

		foreach (string cref in WrittenSeeAlso)
		{
			codeBlocker.WriteLine($"/// <seealso cref=\"{EscapeAttribute(cref)}\"/>");
		}
	}

	/// <summary>
	/// Checks that every <c>&lt;param&gt;</c> and <c>&lt;typeparam&gt;</c> entry names something the
	/// documented member actually declares, and that nothing is documented twice.
	/// </summary>
	/// <param name="parameterNames">The member's parameter names.</param>
	/// <param name="typeParameterNames">The member's type parameter names.</param>
	/// <returns>
	/// One message per problem found, empty when there are none. Nothing is thrown: a generator can
	/// report these as build diagnostics, which is far easier to act on than the CS1572 and CS1573
	/// warnings the mismatch would otherwise raise inside generated source.
	/// </returns>
	/// <exception cref="ArgumentNullException">Either argument is <see langword="null"/>.</exception>
	public IReadOnlyList<string> Validate(IEnumerable<string> parameterNames, IEnumerable<string> typeParameterNames)
	{
		Ensure.NotNull(parameterNames);
		Ensure.NotNull(typeParameterNames);

		List<string> issues = [];
		Check(Params, [.. parameterNames], "param", "parameter");
		Check(TypeParams, [.. typeParameterNames], "typeparam", "type parameter");
		return issues;

		void Check(Collection<DocTag> tags, HashSet<string> declared, string tagName, string what)
		{
			HashSet<string> documented = [];
			foreach (string name in tags.Select(tag => tag.Name))
			{
				if (!documented.Add(name))
				{
					issues.Add($"<{tagName} name=\"{name}\"> is documented more than once.");
				}
				else if (!declared.Contains(name))
				{
					issues.Add($"<{tagName} name=\"{name}\"> does not match any declared {what}.");
				}
			}

			foreach (string name in declared.Where(name => !documented.Contains(name)))
			{
				issues.Add($"The {what} '{name}' has no <{tagName}> entry.");
			}
		}
	}

	/// <summary>
	/// Throws if <see cref="WriteTo"/> would refuse this comment, without writing anything.
	/// </summary>
	/// <remarks>
	/// <see cref="TemplateBase.Validate"/> calls this for a template's <see cref="TemplateBase.Documentation"/>,
	/// so a container refuses a bad doc comment before writing any of itself, not partway through.
	/// </remarks>
	/// <exception cref="ArgumentException">
	/// <see cref="InheritDocCref"/>, a <see cref="SeeAlso"/> entry, or a tag name contains a line break;
	/// a tag collection holds a <see langword="null"/> entry; or a <c>param</c> or <c>typeparam</c>
	/// entry has a <see langword="null"/> name.
	/// </exception>
	internal void ValidateAttributes()
	{
		if (InheritDoc)
		{
			EnsureSingleLine(InheritDocCref, "inheritdoc cref", nameof(InheritDocCref));
		}

		// Null entries are refused here rather than found while writing, where they would throw a
		// bare NullReferenceException with the doc comment, and its container, partly written. A
		// blank exception cref is skipped when writing instead, like a blank seealso entry; a param
		// or typeparam must name something, so a null name is refused.
		EnsureNames(TypeParams, "typeparam name", nameof(TypeParams), nameRequired: true);
		EnsureNames(Params, "param name", nameof(Params), nameRequired: true);
		EnsureNames(Exceptions, "exception cref", nameof(Exceptions), nameRequired: false);

		foreach (string cref in SeeAlso)
		{
			EnsureSingleLine(cref, "seealso cref", nameof(SeeAlso));
		}

		static void EnsureNames(Collection<DocTag> tags, string what, string paramName, bool nameRequired)
		{
			foreach (DocTag tag in tags)
			{
				if (tag is null)
				{
					throw new ArgumentException($"A doc comment has a null entry in {paramName}.", paramName);
				}

				if (nameRequired && tag.Name is null)
				{
					throw new ArgumentException($"A doc comment {what} must not be null.", paramName);
				}

				EnsureSingleLine(tag.Name, what, paramName);
			}
		}

		static void EnsureSingleLine(string? value, string what, string paramName)
		{
			if (value is not null && LineTerminators.Contains(value))
			{
				throw new ArgumentException($"A doc comment {what} must fit on one /// line.", paramName);
			}
		}
	}

	private void WriteElement(CodeBlocker codeBlocker, string tagName, string? attributes, string? text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return;
		}

		WriteNamedElement(codeBlocker, tagName, attributes, text);
	}

	/// <summary>
	/// Writes an element whose attribute names what it documents. Unlike the unnamed elements, it is
	/// written even when its text is empty: <see cref="Validate"/> counts it as documenting that
	/// name, and leaving it out would raise the CS1573 the validation promised was not coming.
	/// </summary>
	/// <param name="codeBlocker">The <see cref="CodeBlocker"/> to write to.</param>
	/// <param name="tagName">The element name.</param>
	/// <param name="attributes">The element's attributes, already escaped.</param>
	/// <param name="text">The element's content.</param>
	private void WriteNamedElement(CodeBlocker codeBlocker, string tagName, string? attributes, string? text)
	{
		string[] lines = LineTerminators.Split(text ?? string.Empty);
		if (lines.Length == 1)
		{
			codeBlocker.WriteLine($"/// <{tagName}{attributes}>{Escape(lines[0])}</{tagName}>");
			return;
		}

		codeBlocker.WriteLine($"/// <{tagName}{attributes}>");
		foreach (string line in lines)
		{
			codeBlocker.WriteLine(line.Length == 0 ? "///" : $"/// {Escape(line)}");
		}

		codeBlocker.WriteLine($"/// </{tagName}>");
	}

	private string Escape(string text) => EscapeText ? EscapeContent(text) : text;

	/// <summary>
	/// Escapes the characters that would otherwise be read as markup in element content, and replaces
	/// the characters XML 1.0 cannot hold at all with U+FFFD.
	/// </summary>
	/// <param name="text">The text to escape.</param>
	/// <returns>The escaped text.</returns>
	/// <remarks>
	/// C0 controls other than tab, unpaired surrogates, U+FFFE and U+FFFF have no XML escape
	/// (<c>&amp;#x1B;</c> is invalid too), and the compiler drops a member's documentation with CS1570 when
	/// it meets one. Line terminators never get here: the text has already been split on them.
	/// </remarks>
	private static string EscapeContent(string text)
	{
		StringBuilder builder = new(text.Length);
		for (int i = 0; i < text.Length; i++)
		{
			char character = text[i];
			if (IsInvalidInXml(text, i))
			{
				builder.Append('\uFFFD');
				continue;
			}

			switch (character)
			{
				case '&':
					builder.Append("&amp;");
					break;

				case '<':
					builder.Append("&lt;");
					break;

				case '>':
					builder.Append("&gt;");
					break;

				default:
					builder.Append(character);
					break;
			}
		}

		return builder.ToString();
	}

	/// <summary>
	/// Escapes an attribute value. Always escaped, regardless of <see cref="EscapeText"/>: an
	/// attribute value is never a place to embed markup, so there is nothing to opt out of.
	/// </summary>
	/// <param name="value">The value to escape.</param>
	/// <returns>The escaped value.</returns>
	private static string EscapeAttribute(string value) =>
		EscapeContent(value).Replace("\"", "&quot;");

	/// <summary>
	/// Reports whether the character at <paramref name="index"/> is one that XML 1.0 does not allow in a
	/// document, escaped or not.
	/// </summary>
	/// <param name="text">The text.</param>
	/// <param name="index">The position of the character to test.</param>
	/// <returns><see langword="true"/> when the character cannot appear in XML; otherwise <see langword="false"/>.</returns>
	private static bool IsInvalidInXml(string text, int index)
	{
		char character = text[index];
		return (character < '\u0020' && character is not '\t' and not '\n' and not '\r')
			|| character is '\uFFFE' or '\uFFFF'
			|| TemplateRendering.IsLoneSurrogate(text, index);
	}
}
