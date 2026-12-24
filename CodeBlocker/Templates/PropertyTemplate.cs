// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.CodeBlocker.Templates;

using Polyfills;

/// <summary>
/// Describes a property declaration.
/// </summary>
public class PropertyTemplate : MemberTemplate
{
	/// <summary>Gets or sets the getter. <see langword="null"/> declares no getter.</summary>
	public AccessorTemplate? Getter { get; set; }

	/// <summary>Gets or sets the setter. <see langword="null"/> declares no setter.</summary>
	public AccessorTemplate? Setter { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether the setter is written as <c>init</c> rather than
	/// <c>set</c>.
	/// </summary>
	public bool SetterIsInitOnly { get; set; }

	/// <summary>
	/// Gets or sets the callback that writes an expression body, producing
	/// <c>Type Name =&gt; expression;</c>. It writes only the expression: the model supplies the
	/// <c>=&gt;</c> and the semicolon.
	/// </summary>
	/// <remarks>
	/// An expression body replaces the accessor list, so <see cref="Getter"/> and
	/// <see cref="Setter"/> are ignored when this is set. A callback that writes no expression, or
	/// only blank lines, is rejected: <c>=&gt; ;</c> does not compile.
	/// </remarks>
	public Action<CodeBlocker>? ExpressionBodyFactory { get; set; }

	/// <summary>
	/// Writes the property.
	/// </summary>
	/// <param name="codeBlocker">The <see cref="CodeBlocker"/> to write to.</param>
	/// <remarks>
	/// An expression body is written on the declaration line. Otherwise, accessors that are all
	/// automatic and unqualified collapse to <c>{ get; set; }</c> on one line, with any
	/// <see cref="TemplateBase.DefaultValue"/> as its initialiser; anything else gets a braced
	/// accessor list. A property with no accessors and no expression body, or with an accessor that
	/// cannot be written, is rejected before anything is written, so a caller that catches the
	/// exception can keep using <paramref name="codeBlocker"/>.
	/// </remarks>
	/// <exception cref="ArgumentNullException"><paramref name="codeBlocker"/> is <see langword="null"/>.</exception>
	/// <exception cref="InvalidOperationException">
	/// <see cref="Getter"/>, <see cref="Setter"/> and <see cref="ExpressionBodyFactory"/> are all
	/// <see langword="null"/>; or <see cref="ExpressionBodyFactory"/> is set together with a
	/// <see cref="TemplateBase.DefaultValue"/>; or, with no expression body, an accessor's kind is unknown, or is
	/// <see cref="AccessorKind.Expression"/> with no <see cref="AccessorTemplate.BodyFactory"/>; or
	/// the expression body, or an expression accessor's body, writes no expression. Nothing is
	/// written in any of these cases.
	/// </exception>
	public override void WriteTo(CodeBlocker codeBlocker)
	{
		Ensure.NotNull(codeBlocker);

		ValidateDeclaration(codeBlocker);

		if (ExpressionBodyFactory is not null)
		{
			// Rendered before the declaration is written: an empty expression is only found by
			// running the callback, and "Type Name =>" would otherwise be left behind.
			string[] expression = TemplateRendering.RenderExpression(codeBlocker, ExpressionBodyFactory, $"Property '{Name}'");
			base.WriteTo(codeBlocker);
			TemplateRendering.WriteExpressionBody(codeBlocker, expression);
			return;
		}

		// Likewise rendered up front, for an accessor's body: a callback that throws must leave
		// nothing of the declaration behind (ktsu-dev/CodeBlocker#176).
		string[]? getterBody = Getter?.RenderBody(codeBlocker, "get");
		string[]? setterBody = Setter?.RenderBody(codeBlocker, SetterKeyword);

		base.WriteTo(codeBlocker);

		if (CanUseShorthand)
		{
			WriteShorthand(codeBlocker);
			return;
		}

		WriteAccessorList(codeBlocker, getterBody, setterBody);
	}

	/// <inheritdoc/>
	/// <remarks>
	/// The expression body, or an expression accessor's body, is rendered to check that it writes an
	/// expression, so a class holding this property refuses it before writing its own header rather
	/// than after the members ahead of it. That runs the callback once more when the property is
	/// then written, and no more than that: a type is checked once per write, however deeply it is
	/// nested.
	/// </remarks>
	internal override void Validate(CodeBlocker codeBlocker)
	{
		ValidateDeclaration(codeBlocker);

		if (ExpressionBodyFactory is not null)
		{
			_ = TemplateRendering.RenderExpression(codeBlocker, ExpressionBodyFactory, $"Property '{Name}'");
			return;
		}

		_ = Getter?.RenderExpression(codeBlocker, "get");
		_ = Setter?.RenderExpression(codeBlocker, SetterKeyword);
	}

	/// <summary>
	/// Throws when the property cannot be written whatever its callbacks write: when its doc
	/// comment is refused, it has no accessors and no expression body, it has both an expression
	/// body and a default value, or it has an accessor that cannot be written.
	/// </summary>
	/// <param name="codeBlocker">The <see cref="CodeBlocker"/> the property will be written to.</param>
	private void ValidateDeclaration(CodeBlocker codeBlocker)
	{
		base.Validate(codeBlocker);

		if (ExpressionBodyFactory is null && Getter is null && Setter is null)
		{
			// Writing "Type Name;" here would emit a field, not a property — which is what an
			// accessorless property used to render as. An abstract or interface property is
			// spelled with accessors that have no body: Getter = AccessorTemplate.Auto().
			// Checked before the declaration is written, which would otherwise be left unfinished.
			throw new InvalidOperationException(
				$"Property '{Name}' declares no accessors and no expression body. Set Getter, " +
				"Setter, or ExpressionBodyFactory.");
		}

		if (ExpressionBodyFactory is not null && HasDefaultValue)
		{
			// C# has no initialiser on an expression-bodied property, so writing either one would
			// silently drop the other.
			throw new InvalidOperationException(
				$"Property '{Name}' has both an expression body and a default value. An " +
				"expression-bodied property cannot have an initialiser; clear ExpressionBodyFactory " +
				"or DefaultValue.");
		}

		if (ExpressionBodyFactory is null)
		{
			// Likewise checked up front: the accessor list is only reached after "Type Name {".
			Getter?.Validate();
			Setter?.Validate();
		}
	}

	/// <summary>The keyword the setter is written with.</summary>
	private string SetterKeyword => SetterIsInitOnly ? "init" : "set";

	/// <summary>
	/// Gets a value indicating whether every declared accessor is automatic and unqualified, in
	/// which case the whole property fits on one line.
	/// </summary>
	private bool CanUseShorthand =>
		(Getter is null || Getter.IsShorthandEligible)
		&& (Setter is null || Setter.IsShorthandEligible);

	private void WriteShorthand(CodeBlocker codeBlocker)
	{
		codeBlocker.Write(" { ");
		if (Getter is not null)
		{
			codeBlocker.Write("get;");
		}

		if (Getter is not null && Setter is not null)
		{
			codeBlocker.Write(" ");
		}

		if (Setter is not null)
		{
			codeBlocker.Write($"{SetterKeyword};");
		}

		codeBlocker.Write(" }");
		WriteDefaultValueTo(codeBlocker);
		codeBlocker.WriteLine(HasDefaultValue ? ";" : string.Empty);
	}

	private void WriteAccessorList(CodeBlocker codeBlocker, string[]? getterBody, string[]? setterBody)
	{
		codeBlocker.WriteLine();
		codeBlocker.WriteLine("{");
		codeBlocker.Indent();

		Getter?.WriteTo(codeBlocker, "get", getterBody);
		Setter?.WriteTo(codeBlocker, SetterKeyword, setterBody);

		codeBlocker.Outdent();

		// Written rather than WriteLine'd so an initialiser can follow the closing brace, which a
		// Scope would not allow.
		codeBlocker.Write("}");
		WriteDefaultValueTo(codeBlocker);
		codeBlocker.WriteLine(HasDefaultValue ? ";" : string.Empty);
	}
}
