// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.CodeBlocker.Templates;

using Polyfills;

/// <summary>
/// How a property accessor is written.
/// </summary>
public enum AccessorKind
{
	/// <summary>An automatic accessor: <c>get;</c>.</summary>
	Auto,

	/// <summary>An expression-bodied accessor: <c>get =&gt; expression;</c>.</summary>
	Expression,

	/// <summary>A block-bodied accessor: <c>get</c> followed by a braced body.</summary>
	Block,
}

/// <summary>
/// Describes one accessor of a property.
/// </summary>
/// <remarks>
/// The accessor's shape is data — <see cref="Kind"/> — rather than something the model infers by
/// comparing callback instances, so a caller-supplied body is never mistaken for an automatic
/// accessor and an accessor can carry its own accessibility modifier.
/// </remarks>
public class AccessorTemplate
{
	/// <summary>Gets or sets how the accessor is written. Defaults to <see cref="AccessorKind.Auto"/>.</summary>
	public AccessorKind Kind { get; set; } = AccessorKind.Auto;

	/// <summary>
	/// Gets or sets the accessor's own accessibility modifier, for example <c>private</c>. Empty
	/// writes none, which is the usual case.
	/// </summary>
	public string Modifier { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the callback that writes the accessor body.
	/// </summary>
	/// <remarks>
	/// For <see cref="AccessorKind.Expression"/> the callback writes only the expression: the model
	/// supplies the <c>=&gt;</c> and the terminating semicolon. For
	/// <see cref="AccessorKind.Block"/> it writes the statements only: the model supplies the
	/// braces. It is ignored for <see cref="AccessorKind.Auto"/>.
	/// </remarks>
	public Action<CodeBlocker>? BodyFactory { get; set; }

	/// <summary>
	/// Creates an automatic accessor.
	/// </summary>
	/// <returns>A new <see cref="AccessorTemplate"/>.</returns>
	public static AccessorTemplate Auto() => new() { Kind = AccessorKind.Auto };

	/// <summary>
	/// Creates an expression-bodied accessor.
	/// </summary>
	/// <param name="expression">Writes the expression, without <c>=&gt;</c> or a semicolon.</param>
	/// <returns>A new <see cref="AccessorTemplate"/>.</returns>
	public static AccessorTemplate Expression(Action<CodeBlocker> expression) =>
		new() { Kind = AccessorKind.Expression, BodyFactory = expression };

	/// <summary>
	/// Creates a block-bodied accessor.
	/// </summary>
	/// <param name="body">Writes the statements, without the enclosing braces.</param>
	/// <returns>A new <see cref="AccessorTemplate"/>.</returns>
	public static AccessorTemplate Block(Action<CodeBlocker> body) =>
		new() { Kind = AccessorKind.Block, BodyFactory = body };

	/// <summary>
	/// Writes the accessor.
	/// </summary>
	/// <param name="codeBlocker">The <see cref="CodeBlocker"/> to write to.</param>
	/// <param name="keyword">The accessor keyword: <c>get</c>, <c>set</c> or <c>init</c>.</param>
	/// <exception cref="ArgumentNullException"><paramref name="codeBlocker"/> is <see langword="null"/>.</exception>
	/// <exception cref="InvalidOperationException">
	/// <see cref="Kind"/> is not a known kind, or is <see cref="AccessorKind.Expression"/> with no
	/// <see cref="BodyFactory"/> or with one that writes no expression. Nothing is written.
	/// </exception>
	public void WriteTo(CodeBlocker codeBlocker, string keyword)
	{
		Ensure.NotNull(codeBlocker);
		Validate();

		WriteTo(codeBlocker, keyword, RenderBody(codeBlocker, keyword));
	}

	/// <summary>
	/// Renders the expression of an <see cref="AccessorKind.Expression"/> accessor, so an empty one
	/// is rejected before the property it belongs to writes anything.
	/// </summary>
	/// <param name="codeBlocker">The <see cref="CodeBlocker"/> the accessor will be written to.</param>
	/// <param name="keyword">The accessor keyword, for the exception message.</param>
	/// <returns>The expression's lines, or <see langword="null"/> for any other kind.</returns>
	/// <exception cref="InvalidOperationException">The <see cref="BodyFactory"/> wrote no expression.</exception>
	internal string[]? RenderExpression(CodeBlocker codeBlocker, string keyword) =>
		Kind == AccessorKind.Expression
			? TemplateRendering.RenderExpression(codeBlocker, BodyFactory, $"The '{keyword}' accessor")
			: null;

	/// <summary>
	/// Renders the body of an <see cref="AccessorKind.Expression"/> or <see cref="AccessorKind.Block"/>
	/// accessor, so that a callback that throws, or writes no expression, does so before the property
	/// it belongs to writes anything (ktsu-dev/CodeBlocker#176).
	/// </summary>
	/// <param name="codeBlocker">The <see cref="CodeBlocker"/> the accessor will be written to.</param>
	/// <param name="keyword">The accessor keyword, for the exception message.</param>
	/// <returns>The body's lines, or <see langword="null"/> for an automatic accessor.</returns>
	/// <exception cref="InvalidOperationException">An expression accessor's <see cref="BodyFactory"/> wrote no expression.</exception>
	internal string[]? RenderBody(CodeBlocker codeBlocker, string keyword) => Kind switch
	{
		AccessorKind.Expression => RenderExpression(codeBlocker, keyword),
		AccessorKind.Block => TemplateRendering.SplitLines(codeBlocker, TemplateRendering.RenderFragment(codeBlocker, BodyFactory)),
		_ => null,
	};

	/// <summary>
	/// Writes the accessor, using a body already rendered by <see cref="RenderBody"/>.
	/// </summary>
	/// <param name="codeBlocker">The <see cref="CodeBlocker"/> to write to.</param>
	/// <param name="keyword">The accessor keyword: <c>get</c>, <c>set</c> or <c>init</c>.</param>
	/// <param name="body">The rendered body, for an <see cref="AccessorKind.Expression"/> or <see cref="AccessorKind.Block"/> accessor.</param>
	internal void WriteTo(CodeBlocker codeBlocker, string keyword, string[]? body)
	{
		string prefix = string.IsNullOrEmpty(Modifier) ? keyword : $"{Modifier} {keyword}";

		switch (Kind)
		{
			case AccessorKind.Auto:
				codeBlocker.WriteLine($"{prefix};");
				break;

			case AccessorKind.Expression:
				codeBlocker.Write(prefix);
				TemplateRendering.WriteExpressionBody(codeBlocker, body ?? RenderExpression(codeBlocker, keyword)!);
				break;

			case AccessorKind.Block:
				codeBlocker.WriteLine(prefix);
				using (new Scope(codeBlocker))
				{
					TemplateRendering.SpliceLines(codeBlocker, body ?? RenderBody(codeBlocker, keyword)!);
				}

				break;

			default:
				throw new InvalidOperationException($"Unknown accessor kind '{Kind}'.");
		}
	}

	/// <summary>
	/// Throws when the accessor cannot be written, so a caller can check before writing anything.
	/// </summary>
	/// <exception cref="InvalidOperationException">
	/// <see cref="Kind"/> is not a known kind, or is <see cref="AccessorKind.Expression"/> with no
	/// <see cref="BodyFactory"/>, which would render as <c>get =&gt; ;</c>.
	/// </exception>
	/// <remarks>
	/// This never runs <see cref="BodyFactory"/>. A factory that runs and writes no expression is
	/// caught by <see cref="RenderExpression"/>, which the writers, and a property's own validation,
	/// call before writing anything.
	/// </remarks>
	internal void Validate()
	{
		if (Kind is not (AccessorKind.Auto or AccessorKind.Expression or AccessorKind.Block))
		{
			throw new InvalidOperationException($"Unknown accessor kind '{Kind}'.");
		}

		if (Kind == AccessorKind.Expression && BodyFactory is null)
		{
			throw new InvalidOperationException(
				"An expression-bodied accessor needs a BodyFactory to write its expression.");
		}
	}

	/// <summary>
	/// Gets a value indicating whether this accessor can appear in the one-line
	/// <c>{ get; set; }</c> shorthand.
	/// </summary>
	internal bool IsShorthandEligible => Kind == AccessorKind.Auto && string.IsNullOrEmpty(Modifier);
}
