// Copyright (c) 2023-2026 ktsu-dev contributors

namespace CodeBlocker.Tests;

using ktsu.CodeBlocker;
using ktsu.CodeBlocker.Templates;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Pins where <see cref="TemplateRendering.SplitLines"/> splits a fragment: at every terminator
/// except one inside a verbatim string literal, however that literal is reached.
/// </summary>
[TestClass]
public sealed class SplitLinesTests
{
	private static string Split(string fragment, string newLine = NewLines.Lf)
	{
		using CodeBlocker parent = CodeBlocker.Create(CodeBlocker.DefaultIndentString, newLine);
		return string.Join("|", TemplateRendering.SplitLines(parent, fragment));
	}

	[TestMethod]
	[DataRow("a\nb\n", "a|b", DisplayName = "Plain lines, trailing terminator dropped")]
	[DataRow("a = @\"p\nq\";\nb", "a = @\"p\nq\";|b", DisplayName = "Verbatim")]
	[DataRow("a = @\"p\"\"\nq\";\nb", "a = @\"p\"\"\nq\";|b", DisplayName = "Verbatim with an escaped quote")]
	[DataRow("a = @\"p\nq", "a = @\"p\nq", DisplayName = "Unterminated verbatim")]
	[DataRow("s = $\"{f(new[] { 1 })}\" + @\"p\nq\";\nb", "s = $\"{f(new[] { 1 })}\" + @\"p\nq\";|b", DisplayName = "Nested braces in a hole")]
	[DataRow("s = $\"{{\" + @\"p\nq\";\nb", "s = $\"{{\" + @\"p\nq\";|b", DisplayName = "Escaped brace in an interpolated string")]
	[DataRow("s = \"\\\"\" + @\"p\nq\";\nb", "s = \"\\\"\" + @\"p\nq\";|b", DisplayName = "Escaped quote in a regular string")]
	[DataRow("s = \"\" + @\"p\nq\";\nb", "s = \"\" + @\"p\nq\";|b", DisplayName = "Empty regular string")]
	[DataRow("s = \"\"\"a\"\"b\"\"\" + @\"p\nq\";\nb", "s = \"\"\"a\"\"b\"\"\" + @\"p\nq\";|b", DisplayName = "Raw string with a shorter run of quotes inside")]
	[DataRow("c = '\\'' + @\"p\nq\";\nb", "c = '\\'' + @\"p\nq\";|b", DisplayName = "Escaped quote in a char literal")]
	[DataRow("@class = 1; // @\"\nb", "@class = 1; // @\"|b", DisplayName = "Verbatim identifier, and a quote in a line comment")]
	[DataRow("s = $\"{d:yyyy//MM}\" + @\"p\nq\";\nb", "s = $\"{d:yyyy//MM}\" + @\"p\nq\";|b", DisplayName = "Slash pair in a format specifier")]
	[DataRow("s = $\"{d:h' o''clock'}\" + @\"p\nq\";\nb", "s = $\"{d:h' o''clock'}\" + @\"p\nq\";|b", DisplayName = "Apostrophes in a format specifier")]
	[DataRow("s = $\"{(a ? b : @\"p\nq\")}\";\nb", "s = $\"{(a ? b : @\"p\nq\")}\";|b", DisplayName = "Conditional in a hole is not a format specifier")]
	[DataRow("s = $\"{global::X.Y:@\"}\" + @\"p\nq\";\nb", "s = $\"{global::X.Y:@\"}\" + @\"p\nq\";|b", DisplayName = "Alias qualifier, then a quote in a format specifier")]
	[DataRow("c = '\nb", "c = '|b", DisplayName = "Unterminated char literal")]
	[DataRow("s = \"p\nb", "s = \"p|b", DisplayName = "Unterminated regular string")]
	[DataRow("/* @\"\nb", "/* @\"|b", DisplayName = "Unterminated block comment")]
	[DataRow("#region a @\"C:\\\nint a;\n#endregion", "#region a @\"C:\\|int a;|#endregion", DisplayName = "Verbatim prefix in a #region name")]
	[DataRow("\t #error $@\"x\nb", "\t #error $@\"x|b", DisplayName = "Interpolated verbatim prefix in an indented #error")]
	[DataRow("#warning @$\"x\nb", "#warning @$\"x|b", DisplayName = "Verbatim interpolated prefix in a #warning")]
	[DataRow("#pragma warning disable // @\"\nb", "#pragma warning disable // @\"|b", DisplayName = "Verbatim prefix in a #pragma comment")]
	[DataRow("s = @\"p\n#q\";\nb", "s = @\"p\n#q\";|b", DisplayName = "Verbatim line starting with # stays in its literal")]
	[DataRow("s = @\"p\n  #region @\"\"q\";\nb", "s = @\"p\n  #region @\"\"q\";|b", DisplayName = "Directive-like line inside a verbatim literal is literal text")]
	[DataRow("a = b # @\"p\nq\";\nc", "a = b # @\"p\nq\";|c", DisplayName = "A # mid-line starts no directive")]
	public void SplitsOnlyOutsideVerbatimStrings(string fragment, string expected) =>
		Assert.AreEqual(expected, Split(fragment));

	[TestMethod]
	public void ACrLfTerminatorInsideAVerbatimStringIsNotASplitPoint() =>
		Assert.AreEqual("a = @\"p\r\nq\";|b", Split("a = @\"p\r\nq\";\r\nb\r\n", NewLines.CrLf));

	// A callback's text follows the line endings of the generator's own source file, not the
	// writer's, so every line break splits whatever the configured terminator (ktsu-dev/CodeBlocker#123).
	[TestMethod]
	[DataRow("a\r\nb\r\n", NewLines.Lf, "a|b", DisplayName = "CRLF text, LF writer")]
	[DataRow("a\nb\n", NewLines.CrLf, "a|b", DisplayName = "LF text, CRLF writer")]
	[DataRow("a\rb\r", NewLines.Lf, "a|b", DisplayName = "CR text, LF writer")]
	[DataRow("a\r\nb\nc\rd", NewLines.CrLf, "a|b|c|d", DisplayName = "Mixed text, CRLF writer")]
	[DataRow("a\r\n\r\nb", NewLines.Lf, "a||b", DisplayName = "A blank CRLF line stays one blank line")]
	[DataRow("a\r\nb", "\r", "a|b", DisplayName = "CRLF is one break under a CR writer")]
	[DataRow("a<EOL>b\nc", "<EOL>", "a|b|c", DisplayName = "A terminator that is no line break, and a line break")]
	public void SplitsOnEveryLineBreak(string fragment, string newLine, string expected) =>
		Assert.AreEqual(expected, Split(fragment, newLine));

	[TestMethod]
	public void ALineBreakOfTheOtherKindInsideAVerbatimStringIsKeptAsWritten()
	{
		Assert.AreEqual("a = @\"p\r\nq\";|b", Split("a = @\"p\r\nq\";\nb\n", NewLines.Lf));
		Assert.AreEqual("a = @\"p\nq\";|b", Split("a = @\"p\nq\";\r\nb\r\n", NewLines.CrLf));
	}

	[TestMethod]
	public void AnEmptyTerminatorLeavesTheFragmentWhole()
	{
		Assert.AreEqual("a\nb", Split("a\nb", string.Empty));
		Assert.AreEqual(string.Empty, Split(string.Empty, string.Empty));
	}
}
