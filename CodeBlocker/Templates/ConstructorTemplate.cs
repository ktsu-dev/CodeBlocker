// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.CodeBlocker.Templates;

using Polyfills;
using System.Collections.ObjectModel;

/// <summary>
/// Describes a constructor declaration.
/// </summary>
public class ConstructorTemplate : MemberTemplate
{
	/// <summary>Gets the constructor's parameters, in declaration order.</summary>
	public Collection<ParameterTemplate> Parameters { get; } = [];

	/// <summary>
	/// Gets the arguments passed to the constructor initialiser, written verbatim. Blank entries are
	/// skipped. No arguments omits the clause when <see cref="ChainsToThis"/> is <see langword="false"/> and emits <c>: this()</c>
	/// when <see cref="ChainsToThis"/> is <see langword="true"/>.
	/// </summary>
	public Collection<string> BaseParameters { get; } = [];

	/// <summary>
	/// Gets or sets a value indicating whether the initialiser chains to <c>this</c> rather than
	/// <c>base</c>. When <see langword="true"/>, an initialiser is always emitted, including the
	/// zero-argument form <c>: this()</c>.
	/// </summary>
	public bool ChainsToThis { get; set; }

	/// <summary>
	/// Gets or sets the callback that writes the constructor body. Defaults to a callback that
	/// writes nothing, which renders as <c>{ }</c>; <see langword="null"/> terminates the
	/// declaration with a semicolon instead.
	/// </summary>
	public Action<CodeBlocker>? BodyFactory { get; set; } = _ => { };

	/// <summary>
	/// Writes the declaration, its parameter list, its constructor initialiser, and its body.
	/// </summary>
	/// <param name="codeBlocker">The <see cref="CodeBlocker"/> to write to.</param>
	/// <exception cref="ArgumentNullException"><paramref name="codeBlocker"/> is <see langword="null"/>.</exception>
	/// <exception cref="InvalidOperationException">
	/// <see cref="Parameters"/> holds a <see langword="null"/> entry. Nothing is written.
	/// </exception>
	public override void WriteTo(CodeBlocker codeBlocker)
	{
		Ensure.NotNull(codeBlocker);

		Validate(codeBlocker);

		// The body is user code, rendered before the declaration so that a callback that throws
		// leaves nothing behind (ktsu-dev/CodeBlocker#176).
		string? body = TemplateRendering.RenderBody(codeBlocker, BodyFactory);
		base.WriteTo(codeBlocker);
		TemplateRendering.WriteParameterList(codeBlocker, Parameters);
		WriteInitialiserTo(codeBlocker);
		TemplateRendering.WriteBody(codeBlocker, body);
	}

	/// <inheritdoc/>
	internal override void Validate(CodeBlocker codeBlocker)
	{
		base.Validate(codeBlocker);
		TemplateRendering.EnsureNoNullEntries(Parameters, nameof(Parameters), $"Constructor '{Name}'");
	}

	private void WriteInitialiserTo(CodeBlocker codeBlocker)
	{
		List<string> arguments = TemplateRendering.NonBlank(BaseParameters);
		if (!ChainsToThis && arguments.Count == 0)
		{
			return;
		}

		// The initialiser goes on its own line, indented below the declaration it belongs to.
		codeBlocker.WriteLine();
		using IndentScope indent = new(codeBlocker);
		codeBlocker.Write($": {(ChainsToThis ? "this" : "base")}({string.Join(", ", arguments)})");
	}
}
