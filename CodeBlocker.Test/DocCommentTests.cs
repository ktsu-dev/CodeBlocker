// Copyright (c) 2023-2026 ktsu-dev contributors

namespace CodeBlocker.Tests;

using ktsu.CodeBlocker;
using ktsu.CodeBlocker.Templates;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Covers XML documentation modelled as data: escaping, tag order, multi-line layout, and
/// validation against the documented member.
/// </summary>
[TestClass]
public sealed class DocCommentTests
{
	private static string Render(Action<CodeBlocker> write)
	{
		using CodeBlocker codeBlocker = CodeBlocker.Create(CodeBlocker.DefaultIndentString, NewLines.Lf);
		write(codeBlocker);
		return codeBlocker.ToString();
	}

	private static string Render(DocComment documentation) => Render(documentation.WriteTo);

	[TestMethod]
	public void AnEmptyCommentWritesNothing()
	{
		DocComment documentation = new();

		Assert.IsTrue(documentation.IsEmpty);
		Assert.AreEqual(string.Empty, Render(documentation));
	}

	[TestMethod]
	public void ASingleLineSummaryStaysOnOneLine() =>
		Assert.AreEqual(
			"/// <summary>How many widgets.</summary>\n",
			Render(new DocComment { Summary = "How many widgets." }));

	[TestMethod]
	public void AMultiLineSummaryPrefixesEveryLine()
	{
		DocComment documentation = new()
		{
			Summary = "How many widgets.\nCounted lazily.",
		};

		Assert.AreEqual(
			"""
			/// <summary>
			/// How many widgets.
			/// Counted lazily.
			/// </summary>

			""".ReplaceLineEndings("\n"),
			Render(documentation));
	}

	[TestMethod]
	[DataRow("\n", DisplayName = "LF")]
	[DataRow("\r\n", DisplayName = "CRLF")]
	[DataRow("\u2028", DisplayName = "LINE SEPARATOR")]
	public void ASingleLineSummaryWithATrailingLineTerminatorStaysOnOneLine(string terminator) =>
		Assert.AreEqual(
			"/// <summary>Hello.</summary>\n",
			Render(new DocComment { Summary = $"Hello.{terminator}" }));

	[TestMethod]
	public void AMultiLineSummaryWithATrailingLineTerminatorHasNoEmptyLine() =>
		Assert.AreEqual(
			"/// <summary>\n/// A\n/// B\n/// </summary>\n",
			Render(new DocComment { Summary = "A\nB\n" }));

	[TestMethod]
	public void ANamedTagWithATrailingLineTerminatorStaysOnOneLine()
	{
		DocComment documentation = new();
		documentation.Params.Add(new DocTag { Name = "a", Text = "The value.\n" });

		Assert.AreEqual("/// <param name=\"a\">The value.</param>\n", Render(documentation));
	}

	[TestMethod]
	public void ABlankLineInsideATagIsWrittenWithoutTrailingWhitespace()
	{
		DocComment documentation = new() { Remarks = "First.\n\nSecond." };

		Assert.AreEqual(
			"/// <remarks>\n/// First.\n///\n/// Second.\n/// </remarks>\n",
			Render(documentation));
	}

	[TestMethod]
	public void EitherLineTerminatorSplitsTheText()
	{
		Assert.AreEqual(
			Render(new DocComment { Summary = "a\nb" }),
			Render(new DocComment { Summary = "a\r\nb" }));
	}

	[TestMethod]
	[DataRow("\u0085", DisplayName = "NEL")]
	[DataRow("\u2028", DisplayName = "LINE SEPARATOR")]
	[DataRow("\u2029", DisplayName = "PARAGRAPH SEPARATOR")]
	public void EveryLineTerminatorTheCompilerRecognisesStartsANewCommentLine(string separator)
	{
		// The compiler ends a /// comment at each of these, so text after one left inside a line is
		// parsed as code and the generated file does not compile.
		string rendered = Render(new DocComment { Summary = $"Line one{separator}Line two" });

		Assert.AreEqual(Render(new DocComment { Summary = "Line one\nLine two" }), rendered);
		foreach (string line in rendered.Split('\n', '\r', '\u0085', '\u2028', '\u2029'))
		{
			Assert.IsTrue(line.Length == 0 || line.StartsWith("///", StringComparison.Ordinal), $"Not inside the comment: \"{line}\"");
		}
	}

	[TestMethod]
	[DataRow("First\vSecond", DisplayName = "vertical tab")]
	[DataRow("Red \u001b[31m", DisplayName = "ESC")]
	[DataRow("a\fb", DisplayName = "form feed")]
	[DataRow("tab\a", DisplayName = "bell")]
	[DataRow("nul\0", DisplayName = "NUL")]
	[DataRow("not a character \uFFFE \uFFFF", DisplayName = "U+FFFE and U+FFFF")]
	public void CharactersXmlCannotHoldAreReplacedSoTheCommentIsWellFormed(string text) => AssertReplacedAndWellFormed(text);

	// Lone surrogates can't go through a DataRow: attribute strings are stored as UTF-8, which already turns
	// them into U+FFFD before the test sees them.
	[TestMethod]
	public void ALoneHighSurrogateIsReplaced() => AssertReplacedAndWellFormed("Smile \ud83d");

	[TestMethod]
	public void ALoneLowSurrogateIsReplaced() => AssertReplacedAndWellFormed("\ude00 low");

	private static void AssertReplacedAndWellFormed(string text)
	{
		DocComment documentation = new() { Summary = text, Remarks = text };
		documentation.Params.Add(new DocTag { Name = text, Text = text });

		string rendered = Render(documentation);

		// The compiler reports CS1570 and drops the member's documentation for anything XmlReader refuses.
		string xml = string.Concat(rendered.Split('\n').Select(line => line.StartsWith("///", StringComparison.Ordinal) ? line[3..] : line));
		_ = System.Xml.Linq.XElement.Parse($"<doc>{xml}</doc>");
		StringAssert.Contains(rendered, "\uFFFD");
		Assert.IsFalse(rendered.Any(char.IsSurrogate), "A lone surrogate was written.");
	}

	[TestMethod]
	public void CharactersXmlCanHoldAreKept()
	{
		const string Text = "tab\there, smile \ud83d\ude00";

		Assert.AreEqual($"/// <summary>{Text}</summary>\n", Render(new DocComment { Summary = Text }));
	}

	[TestMethod]
	public void TextContentIsEscapedByDefault()
	{
		// "values in the range <0, 1>" is an entirely ordinary thing for metadata to say, and it
		// used to emit malformed XML.
		DocComment documentation = new() { Summary = "Values in the range <0, 1> & beyond." };

		Assert.AreEqual(
			"/// <summary>Values in the range &lt;0, 1&gt; &amp; beyond.</summary>\n",
			Render(documentation));
	}

	[TestMethod]
	public void EscapingCanBeTurnedOffForTextThatEmbedsMarkup()
	{
		DocComment documentation = new()
		{
			EscapeText = false,
			Summary = "Wraps <see cref=\"System.Int32\"/>.",
		};

		Assert.AreEqual(
			"/// <summary>Wraps <see cref=\"System.Int32\"/>.</summary>\n",
			Render(documentation));
	}

	[TestMethod]
	public void AttributeValuesAreAlwaysEscaped()
	{
		DocComment documentation = new() { EscapeText = false };
		documentation.Params.Add(new DocTag { Name = "a<b", Text = "x" });

		Assert.AreEqual("/// <param name=\"a&lt;b\">x</param>\n", Render(documentation));
	}

	[TestMethod]
	public void TagsAreWrittenInCanonicalOrder()
	{
		DocComment documentation = new()
		{
			Remarks = "Remarks.",
			Returns = "The sum.",
			Value = "The value.",
			Summary = "Adds.",
		};
		documentation.SeeAlso.Add("System.Math");
		documentation.Exceptions.Add(new DocTag { Name = "System.OverflowException", Text = "It overflowed." });
		documentation.Params.Add(new DocTag { Name = "a", Text = "First." });
		documentation.TypeParams.Add(new DocTag { Name = "T", Text = "The type." });

		Assert.AreEqual(
			"""
			/// <summary>Adds.</summary>
			/// <typeparam name="T">The type.</typeparam>
			/// <param name="a">First.</param>
			/// <returns>The sum.</returns>
			/// <value>The value.</value>
			/// <exception cref="System.OverflowException">It overflowed.</exception>
			/// <remarks>Remarks.</remarks>
			/// <seealso cref="System.Math"/>

			""".ReplaceLineEndings("\n"),
			Render(documentation));
	}

	[TestMethod]
	public void InheritDocIsWrittenFirst()
	{
		DocComment bare = new() { InheritDoc = true };
		DocComment withCref = new() { InheritDoc = true, InheritDocCref = "IWidget.Count", Summary = "Count." };

		Assert.AreEqual("/// <inheritdoc/>\n", Render(bare));
		Assert.AreEqual(
			"/// <inheritdoc cref=\"IWidget.Count\"/>\n/// <summary>Count.</summary>\n",
			Render(withCref));
	}

	[TestMethod]
	public void ValidationAcceptsAMatchingComment()
	{
		DocComment documentation = new();
		documentation.Params.Add(new DocTag { Name = "a", Text = "First." });
		documentation.TypeParams.Add(new DocTag { Name = "T", Text = "The type." });

		Assert.IsEmpty(documentation.Validate(["a"], ["T"]));
	}

	[TestMethod]
	public void ValidationReportsATagThatNamesNothing()
	{
		DocComment documentation = new();
		documentation.Params.Add(new DocTag { Name = "typo", Text = "First." });

		IReadOnlyList<string> issues = documentation.Validate(["a"], []);

		Assert.HasCount(2, issues);
		Assert.Contains("typo", issues[0]);
		Assert.Contains("'a' has no <param> entry", issues[1]);
	}

	[TestMethod]
	public void ValidationReportsADuplicateTag()
	{
		DocComment documentation = new();
		documentation.Params.Add(new DocTag { Name = "a", Text = "First." });
		documentation.Params.Add(new DocTag { Name = "a", Text = "Again." });

		IReadOnlyList<string> issues = documentation.Validate(["a"], []);

		Assert.HasCount(1, issues);
		Assert.Contains("more than once", issues[0]);
	}

	[TestMethod]
	public void ValidationReportsADuplicateUndeclaredTagOnce()
	{
		DocComment documentation = new();
		documentation.Params.Add(new DocTag { Name = "y", Text = "First." });
		documentation.Params.Add(new DocTag { Name = "y", Text = "Again." });
		documentation.Params.Add(new DocTag { Name = "y", Text = "Third." });

		IReadOnlyList<string> issues = documentation.Validate(["x"], []);

		Assert.HasCount(4, issues);
		Assert.AreEqual("<param name=\"y\"> does not match any declared parameter.", issues[0]);
		Assert.AreEqual("<param name=\"y\"> is documented more than once.", issues[1]);
		Assert.AreEqual("<param name=\"y\"> is documented more than once.", issues[2]);
		Assert.AreEqual("The parameter 'x' has no <param> entry.", issues[3]);
	}

	[TestMethod]
	public void ValidationReportsADuplicateUndeclaredTypeParameterTagOnce()
	{
		DocComment documentation = new();
		documentation.TypeParams.Add(new DocTag { Name = "U", Text = "First." });
		documentation.TypeParams.Add(new DocTag { Name = "U", Text = "Again." });

		IReadOnlyList<string> issues = documentation.Validate([], []);

		Assert.HasCount(2, issues);
		Assert.AreEqual("<typeparam name=\"U\"> does not match any declared type parameter.", issues[0]);
		Assert.AreEqual("<typeparam name=\"U\"> is documented more than once.", issues[1]);
	}

	[TestMethod]
	public void ANamedTagWithEmptyTextIsStillWritten()
	{
		DocComment documentation = new() { Summary = "S" };
		documentation.TypeParams.Add(new DocTag { Name = "T", Text = "" });
		documentation.Params.Add(new DocTag { Name = "a", Text = "A" });
		documentation.Params.Add(new DocTag { Name = "b", Text = "" });
		documentation.Exceptions.Add(new DocTag { Name = "ArgumentException", Text = "" });

		Assert.IsEmpty(documentation.Validate(["a", "b"], ["T"]));
		Assert.AreEqual(
			"""
			/// <summary>S</summary>
			/// <typeparam name="T"></typeparam>
			/// <param name="a">A</param>
			/// <param name="b"></param>
			/// <exception cref="ArgumentException"></exception>

			""".ReplaceLineEndings("\n"),
			Render(documentation));
	}

	[TestMethod]
	public void ACommentHoldingOnlyAnEmptyParamIsNotEmptyAndWritesIt()
	{
		DocComment documentation = new();
		documentation.Params.Add(new DocTag { Name = "b", Text = "" });

		Assert.IsFalse(documentation.IsEmpty);
		Assert.AreEqual("/// <param name=\"b\"></param>\n", Render(documentation));
	}

	[TestMethod]
	public void ValidationRejectsNullArguments()
	{
		DocComment documentation = new();

		Assert.ThrowsExactly<ArgumentNullException>(() => documentation.Validate(null!, []));
		Assert.ThrowsExactly<ArgumentNullException>(() => documentation.Validate([], null!));
	}

	[TestMethod]
	public void ATemplateWritesItsDocumentationAboveItsAttributes()
	{
		MethodTemplate method = new()
		{
			Type = "int",
			Name = "Add",
			Keywords = { "public" },
			Attributes = { "Pure" },
			Comments = { "// Runs in constant time." },
			Parameters =
			{
				new ParameterTemplate { Type = "int", Name = "a" },
				new ParameterTemplate { Type = "int", Name = "b" },
			},
			Documentation = new DocComment
			{
				Summary = "Adds two numbers.",
				Returns = "Their sum.",
				Params =
				{
					new DocTag { Name = "a", Text = "The first." },
					new DocTag { Name = "b", Text = "The second." },
				},
			},
			BodyFactory = codeBlocker => codeBlocker.Write("=> a + b;"),
		};

		Assert.AreEqual(
			"""
			/// <summary>Adds two numbers.</summary>
			/// <param name="a">The first.</param>
			/// <param name="b">The second.</param>
			/// <returns>Their sum.</returns>
			// Runs in constant time.
			[Pure]
			public int Add(int a, int b) => a + b;

			""".ReplaceLineEndings("\n"),
			Render(method.WriteTo));
	}

	[TestMethod]
	[DataRow("\n", DisplayName = "LF")]
	[DataRow("\r\n", DisplayName = "CRLF")]
	[DataRow("\r", DisplayName = "CR")]
	[DataRow("\u0085", DisplayName = "NEL")]
	[DataRow("\u2028", DisplayName = "LINE SEPARATOR")]
	[DataRow("\u2029", DisplayName = "PARAGRAPH SEPARATOR")]
	public void ALineBreakInAnAttributeValueIsRejectedBeforeWriting(string terminator)
	{
		string value = $"A{terminator}B";
		DocComment[] comments =
		[
			new() { Summary = "s", SeeAlso = { value } },
			new() { Summary = "s", InheritDoc = true, InheritDocCref = value },
			new() { Summary = "s", Params = { new DocTag { Name = value, Text = "t" } } },
			new() { Summary = "s", TypeParams = { new DocTag { Name = value, Text = "t" } } },
			new() { Summary = "s", Exceptions = { new DocTag { Name = value, Text = "t" } } },
		];

		foreach (DocComment documentation in comments)
		{
			using CodeBlocker codeBlocker = CodeBlocker.Create(CodeBlocker.DefaultIndentString, NewLines.Lf);
			Assert.ThrowsExactly<ArgumentException>(() => documentation.WriteTo(codeBlocker));
			Assert.AreEqual(string.Empty, codeBlocker.ToString(), "Nothing should be written before the check.");
		}
	}

	[TestMethod]
	public void BlankCrefsAreNotWritten()
	{
		// ktsu-dev/CodeBlocker#208: each of these was written as cref="" or cref="  " (CS1584).
		DocComment documentation = new() { InheritDoc = true, InheritDocCref = "  " };
		documentation.SeeAlso.Add("");
		documentation.SeeAlso.Add("  ");
		documentation.SeeAlso.Add(null!);
		documentation.SeeAlso.Add("Other");
		documentation.Exceptions.Add(new DocTag { Name = "", Text = "x" });
		documentation.Exceptions.Add(new DocTag { Name = " \t", Text = "x" });
		documentation.Exceptions.Add(new DocTag { Name = null!, Text = "x" });
		documentation.Exceptions.Add(new DocTag { Name = "InvalidOperationException", Text = "y" });

		Assert.AreEqual(
			"""
			/// <inheritdoc/>
			/// <exception cref="InvalidOperationException">y</exception>
			/// <seealso cref="Other"/>

			""".ReplaceLineEndings("\n"),
			Render(documentation));
	}

	[TestMethod]
	public void ACommentOfOnlyBlankCrefsIsEmpty()
	{
		DocComment documentation = new() { SeeAlso = { "", " " }, Exceptions = { new DocTag { Name = " ", Text = "x" } } };

		Assert.IsTrue(documentation.IsEmpty);
		Assert.AreEqual(string.Empty, Render(documentation));
	}

	[TestMethod]
	public void ANullSeeAlsoEntryKeepsTheClassWhole()
	{
		// ktsu-dev/CodeBlocker#208: a null entry threw NullReferenceException and left the class
		// without its member.
		ClassTemplate type = new()
		{
			Name = "C",
			Members =
			{
				new MethodTemplate
				{
					Type = "void",
					Name = "M",
					BodyFactory = _ => { },
					Documentation = new DocComment { Summary = "hi", SeeAlso = { null! } },
				},
			},
		};

		using CodeBlocker codeBlocker = CodeBlocker.Create(CodeBlocker.DefaultIndentString, NewLines.Lf);
		codeBlocker.AddClass(type);

		Assert.AreEqual(
			"""
			class C
			{
				/// <summary>hi</summary>
				void M() { }
			}

			""".ReplaceLineEndings("\n"),
			codeBlocker.ToString());
	}

	[TestMethod]
	public void ANullTagOrTagNameIsRejectedBeforeWriting()
	{
		DocComment[] comments =
		[
			new() { Summary = "s", Params = { null! } },
			new() { Summary = "s", TypeParams = { null! } },
			new() { Summary = "s", Exceptions = { null! } },
			new() { Summary = "s", Params = { new DocTag { Name = null!, Text = "t" } } },
			new() { Summary = "s", TypeParams = { new DocTag { Name = null!, Text = "t" } } },
		];

		foreach (DocComment documentation in comments)
		{
			using CodeBlocker codeBlocker = CodeBlocker.Create(CodeBlocker.DefaultIndentString, NewLines.Lf);
			Assert.ThrowsExactly<ArgumentException>(() => documentation.WriteTo(codeBlocker));
			Assert.AreEqual(string.Empty, codeBlocker.ToString(), "Nothing should be written before the check.");
		}
	}

	[TestMethod]
	public void ANullTagIsRejectedBeforeTheClassIsWritten()
	{
		ClassTemplate type = new()
		{
			Name = "C",
			Members =
			{
				new MethodTemplate
				{
					Type = "void",
					Name = "M",
					BodyFactory = _ => { },
					Documentation = new DocComment { Summary = "hi", Params = { null! } },
				},
			},
		};

		using CodeBlocker codeBlocker = CodeBlocker.Create(CodeBlocker.DefaultIndentString, NewLines.Lf);
		Assert.ThrowsExactly<ArgumentException>(() => codeBlocker.AddClass(type));
		Assert.AreEqual(string.Empty, codeBlocker.ToString());
	}

	[TestMethod]
	public void AnUnusedInheritDocCrefIsNotChecked() =>
		Assert.AreEqual(
			"/// <summary>s</summary>\n",
			Render(new DocComment { Summary = "s", InheritDocCref = "A\nB" }));

	[TestMethod]
	public void NullCodeBlockerIsRejected() =>
		Assert.ThrowsExactly<ArgumentNullException>(() => new DocComment().WriteTo(null!));
}
