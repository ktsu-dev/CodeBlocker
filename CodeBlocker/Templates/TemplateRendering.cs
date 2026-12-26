// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.CodeBlocker.Templates;

using System.Globalization;
using System.Text;

/// <summary>
/// The rendering steps shared by more than one template.
/// </summary>
/// <remarks>
/// Methods, constructors and operators differ only in their signature, so their parameter list and
/// body are written from here rather than implemented once per member kind.
/// </remarks>
internal static class TemplateRendering
{
	/// <summary>
	/// Renders a fragment — a body, an expression, a parameter — into its own buffer.
	/// </summary>
	/// <param name="parent">The <see cref="CodeBlocker"/> the fragment will be spliced into.</param>
	/// <param name="factory">The callback that writes the fragment, or <see langword="null"/>.</param>
	/// <returns>The rendered fragment, empty when <paramref name="factory"/> is <see langword="null"/>.</returns>
	/// <remarks>
	/// The buffer is configured exactly like <paramref name="parent"/>, so the fragment's own
	/// indentation and line terminators match the document it is going into. In particular the
	/// terminator is the configured one and never the host's, which is what lets a body assembled on
	/// one platform lay out identically on another.
	/// </remarks>
	internal static string RenderFragment(CodeBlocker parent, Action<CodeBlocker>? factory)
	{
		if (factory is null)
		{
			return string.Empty;
		}

		using CodeBlocker fragmentWriter = CodeBlocker.Create(parent.IndentString, parent.NewLineString);
		factory(fragmentWriter);
		return fragmentWriter.ToString();
	}

	/// <summary>
	/// Splits a rendered fragment into its lines, discarding the empty tail a trailing terminator
	/// leaves behind.
	/// </summary>
	/// <param name="parent">The <see cref="CodeBlocker"/> the fragment was rendered for.</param>
	/// <param name="fragment">The rendered fragment.</param>
	/// <returns>The fragment's lines.</returns>
	/// <remarks>
	/// <para>
	/// Every line break splits: <c>\r\n</c>, <c>\n</c> and <c>\r</c> as well as the configured
	/// terminator. A callback's text often comes from a verbatim or raw string literal in the
	/// generator's own source, whose line endings follow how that file was checked out rather than
	/// the writer's setting. Each line goes back out through <see cref="CodeBlocker.WriteLine(string)"/>,
	/// so splitting on all of them gives the output the configured terminator throughout, and lays it
	/// out the same whichever way the generator was checked out (ktsu-dev/CodeBlocker#123), as
	/// <c>DocComment</c> already does for documentation text.
	/// </para>
	/// <para>
	/// A line break inside a verbatim string literal (<c>@"..."</c>, <c>$@"..."</c>, <c>@$"..."</c>)
	/// is part of the string's value, not a line break in the code, so it is not a split point: the
	/// line that holds it keeps the break as written, and writing that line through
	/// <see cref="CodeBlocker.WriteLine(string)"/> indents only its first physical line. Re-indenting
	/// the continuation lines, or changing their terminator, would change the string's value.
	/// </para>
	/// </remarks>
	internal static string[] SplitLines(CodeBlocker parent, string fragment)
	{
		string terminator = parent.NewLineString;
		if (terminator.Length == 0)
		{
			return fragment.Length == 0 ? [] : [fragment];
		}

		bool[] inVerbatimText = VerbatimStringScanner.FindVerbatimText(fragment);
		List<string> lines = [];
		int lineStart = 0;
		int i = 0;
		while (i < fragment.Length)
		{
			int breakLength = inVerbatimText[i] ? 0 : LineBreakLengthAt(fragment, i, terminator);
			if (breakLength == 0)
			{
				i++;
				continue;
			}

			lines.Add(fragment[lineStart..i]);
			i += breakLength;
			lineStart = i;
		}

		// A trailing terminator leaves an empty tail, which is not a line of its own.
		if (lineStart < fragment.Length)
		{
			lines.Add(fragment[lineStart..]);
		}

		return [.. lines];
	}

	/// <summary>
	/// Gets the length of the line break that starts at <paramref name="index"/>, or 0 when none does.
	/// </summary>
	/// <param name="fragment">The rendered fragment.</param>
	/// <param name="index">The position to look at.</param>
	/// <param name="terminator">The configured terminator, which is a break even when it is not a line break.</param>
	/// <returns>The number of characters the break spans.</returns>
	/// <remarks>
	/// The longest break that matches wins, so <c>\r\n</c> is one break, not two, under a <c>\r</c>
	/// or <c>\n</c> terminator.
	/// </remarks>
	private static int LineBreakLengthAt(string fragment, int index, string terminator)
	{
		int lineBreak = fragment[index] switch
		{
			'\r' when index + 1 < fragment.Length && fragment[index + 1] == '\n' => 2,
			'\r' or '\n' => 1,
			_ => 0,
		};

		bool atTerminator = string.CompareOrdinal(fragment, index, terminator, 0, terminator.Length) == 0;
		return atTerminator ? Math.Max(lineBreak, terminator.Length) : lineBreak;
	}

	/// <summary>
	/// Writes a rendered fragment through <paramref name="parent"/> one line at a time, so every
	/// line picks up the indentation of the position it is being spliced into.
	/// </summary>
	/// <param name="parent">The <see cref="CodeBlocker"/> to write to.</param>
	/// <param name="fragment">The rendered fragment.</param>
	/// <remarks>
	/// Writing the fragment as one string instead would splice it verbatim: only its first line
	/// would land at the current indent and every following line would keep the indentation it had
	/// in its own buffer, which is why a nested body used to come out flush against the left margin.
	/// </remarks>
	internal static void SpliceFragment(CodeBlocker parent, string fragment) =>
		SpliceLines(parent, SplitLines(parent, fragment));

	/// <summary>
	/// Writes already-split lines at the parent's current indent, as <see cref="SpliceFragment"/> does
	/// for a whole fragment.
	/// </summary>
	/// <param name="parent">The <see cref="CodeBlocker"/> to write the lines to.</param>
	/// <param name="lines">The lines, as <see cref="SplitLines"/> returns them.</param>
	internal static void SpliceLines(CodeBlocker parent, IEnumerable<string> lines)
	{
		foreach (string line in lines)
		{
			if (line.Length == 0)
			{
				parent.NewLine();
			}
			else
			{
				parent.WriteLine(line);
			}
		}
	}

	/// <summary>
	/// Formats raw text as a C# regular string literal, quoted and escaped so that it compiles and
	/// evaluates back to exactly <paramref name="value"/>.
	/// </summary>
	/// <param name="value">The raw text of the string.</param>
	/// <returns>The quoted literal.</returns>
	/// <remarks>
	/// Backslashes, quotes and the common control characters take their short escapes; any other
	/// control character, the line and paragraph separators the compiler also treats as line
	/// breaks, and any surrogate that is not half of a valid pair take a <c>\uXXXX</c> escape. A
	/// lone surrogate has no UTF-8 encoding, so written raw it would make the generated file
	/// impossible to save faithfully: a strict encoder throws and a replacing one changes the value.
	/// </remarks>
	internal static string QuoteStringLiteral(string value)
	{
		StringBuilder literal = new(value.Length + 2);
		literal.Append('"');
		for (int i = 0; i < value.Length; i++)
		{
			char c = value[i];
			string? escape = c switch
			{
				'\\' => @"\\",
				'"' => "\\\"",
				'\0' => @"\0",
				'\a' => @"\a",
				'\b' => @"\b",
				'\f' => @"\f",
				'\n' => @"\n",
				'\r' => @"\r",
				'\t' => @"\t",
				'\v' => @"\v",
				_ when char.IsControl(c) || c is '\u2028' or '\u2029' || IsLoneSurrogate(value, i) =>
					@"\u" + ((int)c).ToString("x4", CultureInfo.InvariantCulture),
				_ => null,
			};

			if (escape is null)
			{
				literal.Append(c);
			}
			else
			{
				literal.Append(escape);
			}
		}

		literal.Append('"');
		return literal.ToString();
	}

	/// <summary>
	/// Reports whether the character at <paramref name="index"/> is a surrogate that is not half of
	/// a high-low pair.
	/// </summary>
	/// <param name="value">The text.</param>
	/// <param name="index">The position of the character to test.</param>
	/// <returns><see langword="true"/> for an unpaired surrogate; otherwise <see langword="false"/>.</returns>
	internal static bool IsLoneSurrogate(string value, int index)
	{
		char c = value[index];
		if (char.IsHighSurrogate(c))
		{
			return index + 1 >= value.Length || !char.IsLowSurrogate(value[index + 1]);
		}

		if (char.IsLowSurrogate(c))
		{
			return index == 0 || !char.IsHighSurrogate(value[index - 1]);
		}

		return false;
	}

	/// <summary>
	/// Throws if a template's collection holds a <see langword="null"/> entry, which would otherwise
	/// only be found partway through writing the declaration that lists it.
	/// </summary>
	/// <typeparam name="T">The entry type.</typeparam>
	/// <param name="entries">The collection to check.</param>
	/// <param name="collectionName">The collection's property name, for the message.</param>
	/// <param name="owner">The template that holds the collection, for the message.</param>
	/// <exception cref="InvalidOperationException">An entry is <see langword="null"/>.</exception>
	internal static void EnsureNoNullEntries<T>(IEnumerable<T?> entries, string collectionName, string owner)
		where T : class
	{
		if (entries.Any(entry => entry is null))
		{
			throw new InvalidOperationException($"{owner} has a null entry in {collectionName}.");
		}
	}

	/// <summary>
	/// Drops the <see langword="null"/>, empty and whitespace entries from a list of verbatim
	/// fragments, so that a generator can pass <c>condition ? "IFoo" : ""</c> without the blank
	/// entry turning into broken syntax such as <c>class C : </c>, <c>&lt;&gt;</c> or <c>[]</c>.
	/// </summary>
	/// <param name="entries">The entries, in order.</param>
	/// <returns>The entries that have text, in the same order.</returns>
	internal static List<string> NonBlank(IEnumerable<string?> entries) =>
		[.. entries.Where(entry => !string.IsNullOrWhiteSpace(entry)).Select(entry => entry!)];

	/// <summary>
	/// Writes a parenthesised, comma-separated parameter list.
	/// </summary>
	/// <param name="codeBlocker">The <see cref="CodeBlocker"/> to write to.</param>
	/// <param name="parameters">The parameters, in declaration order.</param>
	internal static void WriteParameterList(CodeBlocker codeBlocker, IEnumerable<ParameterTemplate> parameters)
	{
		List<string> parameterStrings = [];
		foreach (ParameterTemplate parameterTemplate in parameters)
		{
			parameterStrings.Add(RenderFragment(codeBlocker, parameterTemplate.WriteTo));
		}

		codeBlocker.Write("(");
		codeBlocker.Write(string.Join(", ", parameterStrings));
		codeBlocker.Write(")");
	}

	/// <summary>
	/// Writes the angle-bracketed type parameter list, or nothing when there are none.
	/// </summary>
	/// <param name="codeBlocker">The <see cref="CodeBlocker"/> to write to.</param>
	/// <param name="typeParameters">The type parameter names. Blank entries are skipped.</param>
	internal static void WriteTypeParameterList(CodeBlocker codeBlocker, IEnumerable<string> typeParameters)
	{
		List<string> names = NonBlank(typeParameters);
		if (names.Count == 0)
		{
			return;
		}

		codeBlocker.Write($"<{string.Join(", ", names)}>");
	}

	/// <summary>
	/// Writes each generic constraint clause on its own line, indented one level below the
	/// declaration it constrains.
	/// </summary>
	/// <param name="codeBlocker">The <see cref="CodeBlocker"/> to write to.</param>
	/// <param name="constraints">The constraint clauses, each written verbatim. Blank entries are skipped.</param>
	/// <remarks>
	/// The last clause is left unterminated so that whatever follows still sees an open declaration
	/// line: a member with no body attaches its semicolon to the clause
	/// (<c>where T : struct;</c>), and an expression body attaches its arrow.
	/// </remarks>
	internal static void WriteConstraints(CodeBlocker codeBlocker, IEnumerable<string> constraints)
	{
		List<string> clauses = NonBlank(constraints);
		if (clauses.Count == 0)
		{
			return;
		}

		// Terminate the declaration line the constraints hang off.
		codeBlocker.WriteLine();

		using IndentScope indent = new(codeBlocker);
		int remaining = clauses.Count;
		foreach (string constraint in clauses)
		{
			remaining--;
			if (remaining == 0)
			{
				codeBlocker.Write(constraint);
			}
			else
			{
				codeBlocker.WriteLine(constraint);
			}
		}
	}

	/// <summary>
	/// Renders a member body, so that a callback that throws does so before anything of the
	/// declaration it belongs to is written.
	/// </summary>
	/// <param name="codeBlocker">The <see cref="CodeBlocker"/> the body will be written to.</param>
	/// <param name="bodyFactory">The callback that writes the body, or <see langword="null"/>.</param>
	/// <returns>
	/// The rendered body for <see cref="WriteBody"/>, or <see langword="null"/> when
	/// <paramref name="bodyFactory"/> is <see langword="null"/>.
	/// </returns>
	internal static string? RenderBody(CodeBlocker codeBlocker, Action<CodeBlocker>? bodyFactory) =>
		bodyFactory is null ? null : RenderFragment(codeBlocker, bodyFactory);

	/// <summary>
	/// Writes a member body, terminating the declaration line.
	/// </summary>
	/// <param name="codeBlocker">The <see cref="CodeBlocker"/> to write to.</param>
	/// <param name="body">
	/// The body, as <see cref="RenderBody"/> rendered it, supplying its own braces or expression-body
	/// arrow. <see langword="null"/> writes a terminating semicolon instead, for a declaration with no
	/// body — an abstract, partial or interface member.
	/// </param>
	internal static void WriteBody(CodeBlocker codeBlocker, string? body)
	{
		if (body is null)
		{
			codeBlocker.WriteLine(";");
			return;
		}

		// Blank lines before the first and after the last line of the body are spacing the factory
		// left around it, not part of it: spliced, a leading one would separate the declaration from
		// its opening brace and a trailing one would add to the blank line between members. Blank
		// lines inside the body are kept.
		string[] lines = TrimBlankLines(SplitLines(codeBlocker, body));

		// Blank lines carry no body of their own, so they are left out when deciding its shape. A
		// factory that only wrote spacing, such as a NewLine after a loop over an empty collection,
		// would otherwise leave the declaration with no body at all.
		string[] contentLines = [.. lines.Where(line => line.Length != 0)];

		// A factory that wrote nothing means "declared, but empty" — a virtual base method, or a
		// constructor that only forwards to its base.
		if (contentLines.Length == 0)
		{
			codeBlocker.WriteLine(" { }");
			return;
		}

		// A comment or a directive is not a body either: written after the declaration it leaves the
		// member with none, so a body made only of them is wrapped in braces instead. A generator
		// writing "// no fields to reset" in place of an empty loop would otherwise emit CS1002.
		if (!HasCode(lines))
		{
			codeBlocker.WriteLine();
			using (new Scope(codeBlocker))
			{
				SpliceLines(codeBlocker, lines);
			}

			return;
		}

		if (contentLines.Length == 1)
		{
			// An expression body stays on the declaration line.
			codeBlocker.Write(" ");
			codeBlocker.WriteLine(contentLines[0]);
			return;
		}

		// A multi-line expression body keeps its arrow on the declaration line, and its remaining
		// lines are spliced at the current indent, the layout an expression-bodied property gets from
		// WriteExpressionBody. Taken for a braced body, the arrow would go on a line of its own.
		string firstLine = lines[0].TrimStart();
		if (firstLine.StartsWith("=>", StringComparison.Ordinal))
		{
			codeBlocker.Write(" ");
			codeBlocker.WriteLine(firstLine);
			SpliceLines(codeBlocker, lines.Skip(1));
			return;
		}

		// A braced body starts on the line after the declaration.
		codeBlocker.WriteLine();
		SpliceLines(codeBlocker, lines);
	}

	/// <summary>
	/// Drops the empty lines at the start and end of a body's lines, keeping those between them.
	/// </summary>
	/// <param name="lines">The lines, as <see cref="SplitLines"/> returns them.</param>
	/// <returns>The lines from the first non-empty one to the last, or none if every line is empty.</returns>
	private static string[] TrimBlankLines(string[] lines)
	{
		int first = Array.FindIndex(lines, line => line.Length != 0);
		if (first < 0)
		{
			return [];
		}

		int last = Array.FindLastIndex(lines, line => line.Length != 0);
		return [.. lines.Skip(first).Take(last - first + 1)];
	}

	/// <summary>
	/// Renders an expression body's expression into its lines, so it can be checked before anything
	/// of the declaration it belongs to is written.
	/// </summary>
	/// <param name="codeBlocker">The <see cref="CodeBlocker"/> the expression will be written to.</param>
	/// <param name="expressionFactory">
	/// The callback that writes the expression, without <c>=&gt;</c> or a semicolon.
	/// </param>
	/// <param name="owner">Names the declaration in the exception message, for example <c>Property 'P'</c>.</param>
	/// <returns>The expression's lines, for <see cref="WriteExpressionBody"/>.</returns>
	/// <exception cref="InvalidOperationException">
	/// The callback wrote nothing but blank lines, line comments and preprocessor directives. An
	/// expression body has no valid empty form: it would render as <c>=&gt; ;</c>, which does not
	/// compile.
	/// </exception>
	internal static string[] RenderExpression(CodeBlocker codeBlocker, Action<CodeBlocker>? expressionFactory, string owner)
	{
		string[] lines = SplitLines(codeBlocker, RenderFragment(codeBlocker, expressionFactory));
		// A comment or directive is no more an expression than a blank line is: a placeholder
		// comment would otherwise take the semicolon in front of it and render as "=> ;// ...".
		if (!HasCode(lines))
		{
			throw new InvalidOperationException(
				$"{owner} has an expression body whose callback wrote no expression, only blank lines, " +
				"comments or directives, which would render as \"=> ;\". Write an expression, or use a " +
				"block body or an automatic accessor instead.");
		}

		return lines;
	}

	/// <summary>
	/// Writes an expression body — the arrow, the expression and its terminating semicolon — and
	/// ends the line.
	/// </summary>
	/// <param name="codeBlocker">The <see cref="CodeBlocker"/> to write to.</param>
	/// <param name="lines">The expression, as <see cref="RenderExpression"/> rendered it.</param>
	/// <remarks>
	/// The first line of the expression stays on the declaration line, after the arrow, and every
	/// following line is spliced at the current indent, so a multi-line switch expression, collection
	/// expression or initialiser keeps the nesting it was written with. The semicolon goes on the last
	/// line that has code, so a factory that ends with a line terminator does not leave it on a line
	/// of its own. A line comment there keeps the semicolon in front of it, and a line holding only a
	/// comment is not code, so the semicolon never ends up inside a comment.
	/// </remarks>
	internal static void WriteExpressionBody(CodeBlocker codeBlocker, string[] lines)
	{
		int last = lines.Length - 1;
		while (last >= 0 && lines[last].Length == 0)
		{
			last--;
		}

		// Leading blank lines are skipped as trailing ones are, so the first line with content
		// stays on the declaration line rather than leaving the arrow dangling at its end.
		int first = 0;
		while (first < last && lines[first].Length == 0)
		{
			first++;
		}

		// A directive must be the first thing on its line (CS1040), so one that opens the
		// expression goes on the line after the arrow rather than on the declaration line.
		if (IsDirective(lines[first]))
		{
			codeBlocker.WriteLine(" =>");
		}
		else
		{
			codeBlocker.Write(" => ");
		}

		int[] codeEnds = FindCodeEnds(lines);
		int terminated = FindTerminatedLine(lines, codeEnds, first, last);
		for (int i = first; i <= last; i++)
		{
			if (i == terminated)
			{
				codeBlocker.WriteLine(Terminate(lines[i], codeEnds[i]));
			}
			else if (lines[i].Length == 0)
			{
				codeBlocker.NewLine();
			}
			else
			{
				codeBlocker.WriteLine(lines[i]);
			}
		}

		if (terminated < 0)
		{
			codeBlocker.WriteLine(";");
		}
	}

	/// <summary>
	/// Finds the line of an expression body that takes the terminating semicolon: the last line
	/// with code on it, skipping lines that hold only a comment or a directive.
	/// </summary>
	/// <param name="lines">The lines of the expression, as <see cref="SplitLines"/> returns them.</param>
	/// <param name="codeEnds">Where the code on each line ends, as <see cref="FindCodeEnds"/> found.</param>
	/// <param name="first">The first line with content.</param>
	/// <param name="last">The last line with content.</param>
	/// <returns>
	/// The line's index, or -1 when a directive follows it. That line may sit in one branch of an
	/// <c>#if</c>, and terminating it would leave every other branch unterminated, so the semicolon
	/// then goes on a line of its own after the last directive, where every branch reaches it.
	/// </returns>
	private static int FindTerminatedLine(string[] lines, int[] codeEnds, int first, int last)
	{
		int terminated = last;
		while (terminated > first && !IsCode(lines[terminated][..codeEnds[terminated]]))
		{
			terminated--;
		}

		for (int i = terminated + 1; i <= last; i++)
		{
			if (IsDirective(lines[i]))
			{
				return -1;
			}
		}

		return terminated;
	}

	/// <summary>
	/// Reports whether the code part of a line holds code: anything but whitespace or a
	/// preprocessor directive.
	/// </summary>
	/// <param name="code">The line up to where its code ends.</param>
	/// <returns><see langword="true"/> if the line has code on it.</returns>
	private static bool IsCode(string code)
	{
		string trimmed = code.Trim();
		return trimmed.Length != 0 && trimmed[0] != '#';
	}

	/// <summary>Reports whether a line is a preprocessor directive.</summary>
	/// <param name="line">The line to check.</param>
	/// <returns><see langword="true"/> if the line's first non-whitespace character is <c>#</c>.</returns>
	private static bool IsDirective(string line) => line.TrimStart().StartsWith('#');

	/// <summary>
	/// Reports whether any line of a fragment holds code: something other than a comment, line or
	/// block, or a preprocessor directive.
	/// </summary>
	/// <param name="lines">The lines of a fragment, as <see cref="SplitLines"/> returns them.</param>
	/// <returns><see langword="true"/> if at least one line has code on it.</returns>
	/// <remarks>
	/// The lines are scanned together, so a block comment that spans several lines is not code on
	/// any of them, and a <c>/*</c> or <c>//</c> inside a string literal is code, not a comment.
	/// </remarks>
	private static bool HasCode(string[] lines)
	{
		bool[] inComment = VerbatimStringScanner.FindCommentText(string.Join("\n", lines));
		int lineStart = 0;
		foreach (string line in lines)
		{
			if (!IsDirective(line) && HasCodeOutsideComments(line, inComment, lineStart))
			{
				return true;
			}

			lineStart += line.Length + 1;
		}

		return false;
	}

	/// <summary>
	/// Reports whether a line has anything other than whitespace outside its comments.
	/// </summary>
	/// <param name="line">The line to check.</param>
	/// <param name="inComment">The comment flags for the whole fragment.</param>
	/// <param name="lineStart">Where <paramref name="line"/> starts in the fragment.</param>
	/// <returns><see langword="true"/> if the line has code on it.</returns>
	private static bool HasCodeOutsideComments(string line, bool[] inComment, int lineStart)
	{
		for (int i = 0; i < line.Length; i++)
		{
			if (!inComment[lineStart + i] && !char.IsWhiteSpace(line[i]))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Finds where the code on each line ends: at the start of the line comment the line ends in,
	/// or at the end of the line when it has none.
	/// </summary>
	/// <param name="lines">The lines of a fragment, as <see cref="SplitLines"/> returns them.</param>
	/// <returns>One position per line, relative to the start of that line.</returns>
	/// <remarks>
	/// The lines are scanned together rather than one at a time, so a <c>//</c> on a line that a
	/// literal or block comment opened on an earlier line is not taken for a comment.
	/// </remarks>
	private static int[] FindCodeEnds(string[] lines)
	{
		int[] codeEnds = new int[lines.Length];
		int[] lineStarts = new int[lines.Length];
		int offset = 0;
		for (int i = 0; i < lines.Length; i++)
		{
			lineStarts[i] = offset;
			codeEnds[i] = lines[i].Length;
			offset += lines[i].Length + 1;
		}

		int line = 0;
		foreach (int commentStart in VerbatimStringScanner.FindLineComments(string.Join("\n", lines)))
		{
			while (line + 1 < lines.Length && lineStarts[line + 1] <= commentStart)
			{
				line++;
			}

			codeEnds[line] = Math.Min(codeEnds[line], commentStart - lineStarts[line]);
		}

		return codeEnds;
	}

	/// <summary>
	/// Puts the terminating semicolon on a line, after its code and before any line comment.
	/// </summary>
	/// <param name="line">The line to terminate.</param>
	/// <param name="codeEnd">Where the code on the line ends, as <see cref="FindCodeEnds"/> found.</param>
	/// <returns>The line with its semicolon.</returns>
	private static string Terminate(string line, int codeEnd)
	{
		if (codeEnd == line.Length)
		{
			return line + ";";
		}

		string code = line[..codeEnd];
		string trimmed = code.TrimEnd();
		return trimmed + ";" + code[trimmed.Length..] + line[codeEnd..];
	}
}
