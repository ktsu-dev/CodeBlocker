// Copyright (c) 2023-2026 ktsu-dev contributors

namespace CodeBlocker.Tests;

using ktsu.CodeBlocker;
using ktsu.CodeBlocker.Templates;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Compiles files written by <see cref="SourceFileTemplateExtensions.AddSourceFile"/>, to pin how
/// their using directives bind rather than only how they are laid out.
/// </summary>
[TestClass]
public sealed class SourceFileCompileTests
{
	private const string ModelsSource = "namespace Contoso.Widgets.Models { public class Widget { } }";

	[TestMethod]
	public void ARelativeUsingBindsInsideTheNamespaceWithoutAttributes() =>
		AssertCompiles(WidgetFile());

	[TestMethod]
	public void ARelativeUsingStillBindsInsideTheNamespaceOnceTheFileHasAnAttribute()
	{
		SourceFileTemplate file = WidgetFile();
		file.Attributes.Add("assembly: System.CLSCompliant(true)");

		AssertCompiles(file);
	}

	[TestMethod]
	public void AFileWithNoNamespaceAndAnAttributeCompiles()
	{
		SourceFileTemplate file = new()
		{
			Usings = { "System" },
			Attributes = { "assembly: CLSCompliant(true)" },
			Classes = { new ClassTemplate { Name = "A", Keywords = { "public" } } },
		};

		AssertCompiles(file);
	}

	private static SourceFileTemplate WidgetFile() => new()
	{
		Namespace = "Contoso.Widgets",
		Usings = { "Models" },
		Classes =
		{
			new ClassTemplate
			{
				Name = "A",
				Keywords = { "public" },
				Members = { new FieldTemplate { Type = "Widget", Name = "W", Keywords = { "public" } } },
			},
		},
	};

	private static void AssertCompiles(SourceFileTemplate file)
	{
		using CodeBlocker codeBlocker = CodeBlocker.Create(CodeBlocker.DefaultIndentString, NewLines.Lf);
		codeBlocker.AddSourceFile(file);
		string source = codeBlocker.ToString();

		string[] errors = CompileErrors(source);
		Assert.IsEmpty(errors, $"{source}\n{string.Join("\n", errors)}");
	}

	private static string[] CompileErrors(string source)
	{
		CSharpCompilation compilation = CSharpCompilation.Create(
			"SourceFileCompileTests",
			[CSharpSyntaxTree.ParseText(source), CSharpSyntaxTree.ParseText(ModelsSource)],
			PlatformReferences(),
			new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

		return [.. compilation.GetDiagnostics()
			.Where(d => d.Severity == DiagnosticSeverity.Error)
			.Select(d => d.ToString())];
	}

	private static MetadataReference[] PlatformReferences() =>
		[.. ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
			.Split(Path.PathSeparator)
			.Select(path => MetadataReference.CreateFromFile(path))];
}
