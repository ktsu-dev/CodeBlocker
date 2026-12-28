## v2.4.8-pre.1 (prerelease)

Changes since v2.4.7:

- Bump Polyfill from 12.1.0 to 12.2.0 (dependabot[bot])
- Bump the ktsu group with 9 updates (dependabot[bot])

## v2.4.7 (patch)

Changes since v2.4.6:

- Keep a source file's usings inside its namespace when it has attributes [patch] (Claude)
- Merge remote-tracking branch 'origin/main' into claude/codeblocker-123-mixed-line-endings (Claude)
- Split template callback text on every line break, not only the writer's terminator [patch] (Claude)

## v2.4.7-pre.1 (prerelease)

Changes since v2.4.6:

- Bump the ktsu group with 9 updates (dependabot[bot])

## v2.4.6 (patch)

Changes since v2.4.5:

- Leave WriteBody's doc comment as it was, so it does not collide with #222 (Claude)
- Keep a multi-line expression body's arrow on the declaration line [patch] (Claude)
- Render template callbacks before writing the declaration they belong to [patch] (Claude)

## v2.4.6-pre.1 (prerelease)

Changes since v2.4.5:

- Bump Polyfill from 12.0.0 to 12.1.0 (dependabot[bot])

## v2.4.5 (patch)

Changes since v2.4.4:

- Replace characters XML cannot hold in escaped doc comments [patch] (Claude)
- Refuse keywords on a source file and write its documentation as plain comments [patch] (Claude)
- Keep initialised static properties in place among fields when sorting members [patch] (Claude)

## v2.4.5-pre.1 (prerelease)

Changes since v2.4.4:

- Bump the ktsu group with 10 updates (dependabot[bot])

## v2.4.4 (patch)

Changes since v2.4.3:

- ci: call the shared Update SDKs workflow instead of the inline script (#214) (matt-edmondson)

## v2.4.4-pre.2 (prerelease)

Changes since v2.4.4-pre.1:

- Bump Polyfill from 11.4.5 to 12.0.0 (dependabot[bot])

## v2.4.4-pre.1 (prerelease)

Changes since v2.4.3:

- Bump the ktsu group with 9 updates (dependabot[bot])

## v2.4.3 (patch)

Changes since v2.4.2:

- Write no namespace line for a whitespace-only namespace [patch] (#204) (matt-edmondson)
- Check a type once per write, so a nested expression body runs twice, not depth + 3 times [patch] (#205) (matt-edmondson)
- Write a null quoted DefaultValue as "" instead of throwing [patch] (#210) (matt-edmondson)
- Skip blank doc crefs and refuse null doc tags before writing [patch] (#211) (matt-edmondson)

## v2.4.3-pre.2 (prerelease)

Changes since v2.4.3-pre.1:

- Bump MSTest.Sdk from 4.5.2 to 4.5.3 (dependabot[bot])
- Bump the ktsu group with 1 update (dependabot[bot])

## v2.4.3-pre.1 (prerelease)

Changes since v2.4.2:

- Bump the ktsu group with 9 updates (dependabot[bot])

## v2.4.2 (patch)

Changes since v2.4.1:

- Skip a preprocessor line's text when looking for verbatim strings [patch] (#195) (matt-edmondson)
- Refuse a null parameter, member or nested type before writing [patch] (#199) (matt-edmondson)

## v2.4.1 (patch)

Changes since v2.4.0:

- Check an expression body's expression before writing its class, and refuse a comment-only one [patch] (#186) (matt-edmondson)
- Drop the blank lines around a braced member body [patch] (#182) (matt-edmondson)
- Brace a member body that holds only a block comment [patch] (#187) (matt-edmondson)
- Skip blank entries in WriteUsings instead of writing `using ;` [patch] (#191) (matt-edmondson)
- Reject an expression-bodied property that also has a default value [patch] (#192) (matt-edmondson)
- Check a template's doc comment before writing the class that holds it [patch] (#193) (matt-edmondson)

## v2.4.0 (minor)

Changes since v2.3.0:

- Skip blank entries in type and member lists instead of writing broken syntax [patch] (#200) (matt-edmondson)
- Refuse an expression body that writes no expression, before writing [patch] (#178) (matt-edmondson)
- Write a quoted empty default as "" instead of dropping it [patch] (#177) (matt-edmondson)
- Add a SessionStart hook for Claude Code cloud sessions (#145) (matt-edmondson)
- Keep a preprocessor directive in an expression body off the arrow line and out of the semicolon [patch] (#162) (matt-edmondson)
- Add WriteLines to write multi-line text at the current indent [minor] (#181) (matt-edmondson)
- Ignore a trailing line terminator in comment text [patch] (#173) (matt-edmondson)
- Report an undeclared duplicate doc tag once [patch] (#172) (matt-edmondson)
- Check a class's members before writing any of it [patch] (#169) (matt-edmondson)
- Read an interpolation format specifier as text, not code [patch] (#168) (matt-edmondson)
- Skip empty entries in a PragmaScope warning list [patch] (#167) (matt-edmondson)
- Brace a member body that holds only comments or directives [patch] (#161) (matt-edmondson)
- Refuse a line break in a doc comment cref or name before writing [patch] (#160) (matt-edmondson)
- Regenerate CompatibilitySuppressions.xml after the Polyfill 11.4.5 bump [patch] (#156) (matt-edmondson)
- Refuse an empty #if condition and a multi-line directive argument [patch] (#155) (matt-edmondson)
- Comment every line of a multi-line copyright, and refuse a multi-line region name [patch] (Claude)
- Reject an unknown type or accessor kind, or a bodiless expression accessor, before writing [patch] (Claude)
- Put an expression body's semicolon before a trailing line comment [patch] (Claude)
- Write a source file's global attributes after its usings [patch] (Claude)
- Leave the pending indentation alone on an empty Write [patch] (Claude)
- Reject an accessorless property or unknown operator kind before writing anything [patch] (Claude)
- Escape a lone surrogate in a quoted string literal [patch] (Claude)
- Start a new doc comment line at NEL, LINE SEPARATOR and PARAGRAPH SEPARATOR [patch] (Claude)
- Pin SplitLines' handling of every literal the scanner walks [patch] (Claude)
- Cover the terminating writer's forwarding members directly [patch] (Claude)
- Keep a verbatim string's continuation lines as written in template bodies [patch] (Claude)
- Leave the caller's TextWriter.NewLine as it was [patch] (Claude)
- Render a body of only blank lines as an empty block [patch] (Claude)
- Write param, typeparam and exception tags even when their text is empty [patch] (Claude)
- Move CI onto the shared ci-shared.yml pipeline (Claude)
- Keep the next line indented when NewLine() ends a partial Write() [patch] (Claude)

## v2.3.6-pre.1 (prerelease)

Changes since v2.3.5:

- Bump Polyfill from 11.4.3 to 11.4.4 (dependabot[bot])

## v2.3.5 (patch)

Changes since v2.3.4:

- Pin SplitLines' handling of every literal the scanner walks [patch] (Claude)
- Cover the terminating writer's forwarding members directly [patch] (Claude)
- Keep a verbatim string's continuation lines as written in template bodies [patch] (Claude)
- Leave the caller's TextWriter.NewLine as it was [patch] (Claude)

## v2.3.5-pre.1 (prerelease)

Changes since v2.3.4:

- Bump MSTest.Sdk from 4.4.1 to 4.5.1 (dependabot[bot])

## v2.3.4 (patch)

Changes since v2.3.3:

- Render a body of only blank lines as an empty block [patch] (Claude)

## v2.3.3 (patch)

Changes since v2.3.2:

- Write param, typeparam and exception tags even when their text is empty [patch] (Claude)

## v2.3.3-pre.2 (prerelease)

Changes since v2.3.3-pre.1:

- Bump Polyfill from 11.4.1 to 11.4.2 (dependabot[bot])

## v2.3.3-pre.1 (prerelease)

Changes since v2.3.2:

- Bump the ktsu group with 1 update (dependabot[bot])

## v2.3.2 (patch)

Changes since v2.3.1:

- Move CI onto the shared ci-shared.yml pipeline (Claude)

## v2.3.2-pre.1 (prerelease)

Changes since v2.3.1:

- Bump Polyfill from 11.4.0 to 11.4.1 (dependabot[bot])

## v2.3.1 (patch)

Changes since v2.3.0:

- Keep the next line indented when NewLine() ends a partial Write() [patch] (Claude)

## v2.3.0 (minor)

Changes since v2.2.0:

- Cover the blank-line and empty-expression paths of WriteExpressionBody (Claude)
- Merge remote-tracking branch 'origin/main' into fix/splice-multiline-expression-bodies (Claude)
- Move WriteExpressionBody after WriteBody (Claude)
- Keep the enclosing indent on multi-line expression bodies (Claude)

## v2.2.0 (minor)

Changes since v2.1.0:

- Escape quoted default values so the generated literal compiles (Claude)
- chore: close the local SonarCloud calibration gap (Claude)
- Gate Dependabot auto-merge on CI actually being green (Claude)
- ci: adopt the consolidated .NET workflow [patch] (Claude)

## v2.1.12 (patch)

Changes since v2.1.11:

- Bump the ktsu group with 1 update (dependabot[bot])

## v2.1.11 (patch)

Changes since v2.1.10:

- Bump the ktsu group with 10 updates (dependabot[bot])

## v2.1.10 (patch)

Changes since v2.1.9:

- Bump the ktsu group with 10 updates (dependabot[bot])

## v2.1.9 (patch)

Changes since v2.1.8:

- Bump the ktsu group with 10 updates (dependabot[bot])

## v2.1.8 (patch)

Changes since v2.1.7:

- chore: close the local SonarCloud calibration gap (Claude)

## v2.1.7 (patch)

Changes since v2.1.6:

- Bump Polyfill from 11.3.0 to 11.4.0 (dependabot[bot])

## v2.1.6 (patch)

Changes since v2.1.5:

- Bump the ktsu group with 10 updates (dependabot[bot])

## v2.1.5 (patch)

Changes since v2.1.4:

- Bump MSTest.Sdk from 4.4.0 to 4.4.1 (dependabot[bot])

## v2.1.4 (patch)

Changes since v2.1.3:

- Bump the ktsu group with 10 updates (dependabot[bot])

## v2.1.3 (patch)

Changes since v2.1.2:

- Gate Dependabot auto-merge on CI actually being green (Claude)

## v2.1.2 (patch)

Changes since v2.1.1:

- Bump the ktsu group with 10 updates (dependabot[bot])

## v2.1.1 (patch)

Changes since v2.1.0:

- ci: adopt the consolidated .NET workflow [patch] (Claude)

## v2.1.0 (minor)

Changes since v2.0.0:

- test: make ScopeAfterManualDispose actually dispose while a scope is active [patch] (Claude)

## v2.0.5 (patch)

Changes since v2.0.4:

- Bump Polyfill from 11.2.0 to 11.3.0 (dependabot[bot])

## v2.0.4 (patch)

Changes since v2.0.3:

- test: make ScopeAfterManualDispose actually dispose while a scope is active [patch] (Claude)

## v2.0.3 (patch)

Changes since v2.0.2:

- Bump the ktsu group with 1 update (dependabot[bot])

## v2.0.2 (patch)

No significant changes detected since v2.0.1.

## v2.0.1 (patch)

Changes since v2.0.0:

- Bump the ktsu group with 1 update (dependabot[bot])

## v2.0.0 (major)

Changes since v1.0.0:

- chore: add a local SonarCloud reproduction [patch] (Claude)
- feat: default to LF line endings [major] (Claude)
- refactor: clear the three Sonar findings on new code [patch] (Claude)
- test: adopt main's host-terminator expectations [patch] (Claude)
- Merge remote-tracking branch 'origin/main' into claude/extract-generalize-codegen-hjt2iy (Claude)
- fix: guard arguments with Ensure.NotNull [patch] (Claude)
- feat: add the C# template object model [minor] (Claude)
- test: expect the host line terminator, not CRLF [patch] (matt-edmondson)
- feat: add scope and preprocessor-directive helpers [minor] (Claude)
- feat: accept any TextWriter, not just StringWriter [minor] (Claude)
- feat: make the line terminator configurable [minor] (Claude)
- ci: make the SonarQube quality gate opt in [patch] (matt-edmondson)
- ci: adopt the unified dotnet workflow [patch] (matt-edmondson)
- chore: store icon.png in LFS as .gitattributes declares (matt-edmondson)
- docs: scope build badge to the default branch (matt-edmondson)
- docs: correct README, DESCRIPTION and TAGS metadata (matt-edmondson)
- Stop Update SDKs failing when there is nothing to update (matt-edmondson)
- Fix build for ktsu.Sdk 2.26.1+: migrate file headers (IDE0073), normalize line endings (IDE0055), Polyfill PrivateAssets (KTSU0007), InternalsVisibleTo for test project (KTSU0002), remove duplicate MSTest extension pins (NU1506) [patch] (matt-edmondson)
- Sync .github\workflows\dotnet.yml (KtsuTools)
- Sync .runsettings (KtsuTools)
- Sync .editorconfig (KtsuTools)
- Sync .gitattributes (KtsuTools)
- Sync .github\workflows\dotnet.yml (KtsuTools)
- chore: remove unused SourceLink package versions (matt-edmondson)
- Remove unused package references from project files (matt-edmondson)
- Add TAGS.md with NuGet package tags (matt-edmondson)
- Sync .github\workflows\dotnet.yml (KtsuTools)
- Enhance Scope Management: Introduce ScopeWithTrailingSemicolon class and update related documentation and tests (matt-edmondson)
- Remove legacy build scripts (matt-edmondson)
- Enhance test assertions with descriptive messages for clarity (matt-edmondson)
- Remove .github\workflows\project.yml (matt-edmondson)
- feat: Upgrade to .NET 10.0 and update project dependencies (matt-edmondson)
- Update configuration files for line endings and build settings (matt-edmondson)
- Enhance CodeBlocker functionality with new methods and improved documentation (matt-edmondson)
- Add ktsu.ScopedAction dependency; enhance CodeBlocker with custom indentation support and Scope management (matt-edmondson)
- Integrate CodeBlocker.Test project with unit and integration tests; update dependencies and solution configuration for testing support (matt-edmondson)
- Add unit and integration tests for CodeBlocker functionality; include test dependencies in project configuration (matt-edmondson)
- Enhance .NET workflow with manual trigger support, JDK setup, and SonarQube integration; update PSBuild script to allow optional NuGet API key and handle changelog length limits. (matt-edmondson)
- Support net9.0;net8.0;net7.0;net6.0;net5.0;netstandard2.0;netstandard2.1 (matt-edmondson)
- Update configuration files and scripts for improved build and test processes (matt-edmondson)
- Remove Directory.Build.props and Directory.Build.targets files, delete commit metadata and changelog scripts, and add copyright notice to CodeBlocker.cs. (matt-edmondson)
- Enhance documentation and project metadata. Updated DESCRIPTION.md to clarify the purpose of CodeBlocker and expanded README.md with detailed introduction, features, installation instructions, usage examples, and API reference. Changed project SDK in CodeBlocker.csproj to ktsu.Sdk.Lib/1.8.0. (matt-edmondson)
- Add LICENSE template (matt-edmondson)
- Update .editorconfig for improved code style and naming (matt-edmondson)
- Add automation scripts for metadata management and versioning (matt-edmondson)
- Renamed metadata files (matt-edmondson)
- Replace LICENSE file with LICENSE.md and update copyright information (matt-edmondson)
- Update VERSION (matt-edmondson)
- Migrate ktsu.io to ktsu namespace (matt-edmondson)

## v1.3.0 (minor)

Changes since v1.2.0:

- refactor: clear the three Sonar findings on new code [patch] (Claude)
- test: adopt main's host-terminator expectations [patch] (Claude)
- Merge remote-tracking branch 'origin/main' into claude/extract-generalize-codegen-hjt2iy (Claude)
- fix: guard arguments with Ensure.NotNull [patch] (Claude)
- feat: add the C# template object model [minor] (Claude)
- test: expect the host line terminator, not CRLF [patch] (matt-edmondson)
- feat: add scope and preprocessor-directive helpers [minor] (Claude)
- feat: accept any TextWriter, not just StringWriter [minor] (Claude)
- feat: make the line terminator configurable [minor] (Claude)
- ci: make the SonarQube quality gate opt in [patch] (matt-edmondson)
- ci: adopt the unified dotnet workflow [patch] (matt-edmondson)
- chore: store icon.png in LFS as .gitattributes declares (matt-edmondson)
- docs: scope build badge to the default branch (matt-edmondson)
- docs: correct README, DESCRIPTION and TAGS metadata (matt-edmondson)
- Stop Update SDKs failing when there is nothing to update (matt-edmondson)
- Fix build for ktsu.Sdk 2.26.1+: migrate file headers (IDE0073), normalize line endings (IDE0055), Polyfill PrivateAssets (KTSU0007), InternalsVisibleTo for test project (KTSU0002), remove duplicate MSTest extension pins (NU1506) [patch] (matt-edmondson)
- Sync .github\workflows\dotnet.yml (KtsuTools)
- Sync .runsettings (KtsuTools)
- Sync .editorconfig (KtsuTools)
- Sync .gitattributes (KtsuTools)
- Sync .github\workflows\dotnet.yml (KtsuTools)
- chore: remove unused SourceLink package versions (matt-edmondson)
- Remove unused package references from project files (matt-edmondson)
- Add TAGS.md with NuGet package tags (matt-edmondson)
- Sync .github\workflows\dotnet.yml (KtsuTools)

## v1.2.16 (patch)

Changes since v1.2.15:

- test: expect the host line terminator, not CRLF [patch] (matt-edmondson)
- ci: make the SonarQube quality gate opt in [patch] (matt-edmondson)
- ci: adopt the unified dotnet workflow [patch] (matt-edmondson)

## v1.2.15 (patch)

Changes since v1.2.14:

- Bump the ktsu group with 1 update (dependabot[bot])

## v1.2.14 (patch)

No significant changes detected since v1.2.13.

## v1.2.13 (patch)

Changes since v1.2.12:

- Bump the ktsu group with 10 updates (dependabot[bot])

## v1.2.12 (patch)

Changes since v1.2.11:

- Bump the ktsu group with 10 updates (dependabot[bot])

## v1.2.11 (patch)

Changes since v1.2.10:

- chore: store icon.png in LFS as .gitattributes declares (matt-edmondson)
- docs: scope build badge to the default branch (matt-edmondson)
- docs: correct README, DESCRIPTION and TAGS metadata (matt-edmondson)

## v1.2.10 (patch)

Changes since v1.2.9:

- Stop Update SDKs failing when there is nothing to update (matt-edmondson)

## v1.2.9 (patch)

Changes since v1.2.8:

- Fix build for ktsu.Sdk 2.26.1+: migrate file headers (IDE0073), normalize line endings (IDE0055), Polyfill PrivateAssets (KTSU0007), InternalsVisibleTo for test project (KTSU0002), remove duplicate MSTest extension pins (NU1506) [patch] (matt-edmondson)
- Sync .github\workflows\dotnet.yml (KtsuTools)
- Sync .runsettings (KtsuTools)
- Sync .editorconfig (KtsuTools)
- Sync .gitattributes (KtsuTools)
- Sync .github\workflows\dotnet.yml (KtsuTools)

## v1.2.8 (patch)

Changes since v1.2.7:

- Bump the ktsu group with 1 update (dependabot[bot])

## v1.2.7 (patch)

Changes since v1.2.6:

- Bump the ktsu group with 1 update (dependabot[bot])

## v1.2.6 (patch)

Changes since v1.2.5:

- Bump the ktsu group with 9 updates (dependabot[bot])

## v1.2.5 (patch)

Changes since v1.2.4:

- Bump Polyfill from 10.11.0 to 10.11.2 (dependabot[bot])
- Bump the ktsu group with 8 updates (dependabot[bot])

## v1.2.4 (patch)

Changes since v1.2.3:

- Bump the ktsu group with 1 update (dependabot[bot])

## v1.2.3 (patch)

Changes since v1.2.2:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync global.json (ktsu[bot])

## v1.2.2 (patch)

Changes since v1.2.1:

- chore: remove unused SourceLink package versions (matt-edmondson)
- Remove unused package references from project files (matt-edmondson)

## v1.2.1 (patch)

Changes since v1.2.0:

- Add TAGS.md with NuGet package tags (matt-edmondson)
- Sync .github\workflows\dotnet.yml (KtsuTools)

## v1.2.1-pre.1 (prerelease)

Changes since v1.2.0:

- Sync .github\workflows\dotnet.yml (KtsuTools)

## v1.2.0 (minor)

Changes since v1.1.0:

- Enhance Scope Management: Introduce ScopeWithTrailingSemicolon class and update related documentation and tests (matt-edmondson)
- Remove legacy build scripts (matt-edmondson)
- Enhance test assertions with descriptive messages for clarity (matt-edmondson)
- Remove .github\workflows\project.yml (matt-edmondson)
- feat: Upgrade to .NET 10.0 and update project dependencies (matt-edmondson)
- Update configuration files for line endings and build settings (matt-edmondson)
- Enhance CodeBlocker functionality with new methods and improved documentation (matt-edmondson)
- Add ktsu.ScopedAction dependency; enhance CodeBlocker with custom indentation support and Scope management (matt-edmondson)
- Integrate CodeBlocker.Test project with unit and integration tests; update dependencies and solution configuration for testing support (matt-edmondson)
- Add unit and integration tests for CodeBlocker functionality; include test dependencies in project configuration (matt-edmondson)
- Enhance .NET workflow with manual trigger support, JDK setup, and SonarQube integration; update PSBuild script to allow optional NuGet API key and handle changelog length limits. (matt-edmondson)
- Support net9.0;net8.0;net7.0;net6.0;net5.0;netstandard2.0;netstandard2.1 (matt-edmondson)
- Update configuration files and scripts for improved build and test processes (matt-edmondson)
- Remove Directory.Build.props and Directory.Build.targets files, delete commit metadata and changelog scripts, and add copyright notice to CodeBlocker.cs. (matt-edmondson)
- Enhance documentation and project metadata. Updated DESCRIPTION.md to clarify the purpose of CodeBlocker and expanded README.md with detailed introduction, features, installation instructions, usage examples, and API reference. Changed project SDK in CodeBlocker.csproj to ktsu.Sdk.Lib/1.8.0. (matt-edmondson)

## v1.1.12 (patch)

Changes since v1.1.11:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.1.12-pre.1 (prerelease)

Changes since v1.1.11:

- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.1.11 (patch)

Changes since v1.1.10:

- Remove legacy build scripts (matt-edmondson)

## v1.1.10 (patch)

Changes since v1.1.9:

- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync global.json (ktsu[bot])
- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync scripts\update-winget-manifests.ps1 (ktsu[bot])
- Sync scripts\update-winget-manifests.ps1 (ktsu[bot])
- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync global.json (ktsu[bot])
- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync global.json (ktsu[bot])
- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync global.json (ktsu[bot])
- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync global.json (ktsu[bot])
- Sync COPYRIGHT.md (ktsu[bot])
- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync scripts\update-winget-manifests.ps1 (ktsu[bot])
- Sync global.json (ktsu[bot])
- Sync COPYRIGHT.md (ktsu[bot])

## v1.1.10-pre.7 (prerelease)

Changes since v1.1.10-pre.6:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync scripts\update-winget-manifests.ps1 (ktsu[bot])

## v1.1.10-pre.6 (prerelease)

Changes since v1.1.10-pre.5:

- Sync scripts\update-winget-manifests.ps1 (ktsu[bot])
- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync global.json (ktsu[bot])

## v1.1.10-pre.5 (prerelease)

Changes since v1.1.10-pre.4:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync global.json (ktsu[bot])

## v1.1.10-pre.4 (prerelease)

Changes since v1.1.10-pre.3:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync global.json (ktsu[bot])

## v1.1.10-pre.3 (prerelease)

Changes since v1.1.10-pre.2:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync global.json (ktsu[bot])
- Sync COPYRIGHT.md (ktsu[bot])

## v1.1.10-pre.2 (prerelease)

Changes since v1.1.10-pre.1:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync scripts\PSBuild.psm1 (ktsu[bot])

## v1.1.10-pre.1 (prerelease)

Changes since v1.1.9:

- Sync scripts\update-winget-manifests.ps1 (ktsu[bot])
- Sync global.json (ktsu[bot])
- Sync COPYRIGHT.md (ktsu[bot])

## v1.1.9 (patch)

Changes since v1.1.8:

- Enhance test assertions with descriptive messages for clarity (matt-edmondson)
- Remove .github\workflows\project.yml (matt-edmondson)

## v1.1.9-pre.4 (prerelease)

Changes since v1.1.9-pre.3:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync global.json (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .gitignore (ktsu[bot])

## v1.1.9-pre.3 (prerelease)

Changes since v1.1.9-pre.2:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync scripts\update-winget-manifests.ps1 (ktsu[bot])

## v1.1.9-pre.2 (prerelease)

Changes since v1.1.9-pre.1:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync global.json (ktsu[bot])

## v1.1.9-pre.1 (prerelease)

Changes since v1.1.8:

- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync .gitignore (ktsu[bot])

## v1.1.8 (patch)

Changes since v1.1.7:

- feat: Upgrade to .NET 10.0 and update project dependencies (matt-edmondson)

## v1.1.8-pre.3 (prerelease)

Changes since v1.1.8-pre.2:

- Sync scripts\update-winget-manifests.ps1 (ktsu[bot])

## v1.1.8-pre.2 (prerelease)

Changes since v1.1.8-pre.1:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.1.8-pre.1 (prerelease)

Changes since v1.1.7:

- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.1.7 (patch)

Changes since v1.1.6:

- Update configuration files for line endings and build settings (matt-edmondson)

## v1.1.6 (patch)

Changes since v1.1.5:

- Enhance CodeBlocker functionality with new methods and improved documentation (matt-edmondson)

## v1.1.5 (patch)

Changes since v1.1.4:

- Add ktsu.ScopedAction dependency; enhance CodeBlocker with custom indentation support and Scope management (matt-edmondson)

## v1.1.4 (patch)

Changes since v1.1.3:

- Integrate CodeBlocker.Test project with unit and integration tests; update dependencies and solution configuration for testing support (matt-edmondson)

## v1.1.3 (patch)

Changes since v1.1.2:

- Add unit and integration tests for CodeBlocker functionality; include test dependencies in project configuration (matt-edmondson)

## v1.1.2 (patch)

Changes since v1.1.1:

- Enhance .NET workflow with manual trigger support, JDK setup, and SonarQube integration; update PSBuild script to allow optional NuGet API key and handle changelog length limits. (matt-edmondson)
- Support net9.0;net8.0;net7.0;net6.0;net5.0;netstandard2.0;netstandard2.1 (matt-edmondson)
- Update configuration files and scripts for improved build and test processes (matt-edmondson)

## v1.1.2-pre.17 (prerelease)

Changes since v1.1.2-pre.16:

- Merge remote-tracking branch 'refs/remotes/origin/main' (ktsu[bot])
- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync .editorconfig (ktsu[bot])
- Sync .gitattributes (ktsu[bot])
- Sync .gitignore (ktsu[bot])
- Sync .mailmap (ktsu[bot])
- Sync .runsettings (ktsu[bot])

## v1.1.2-pre.16 (prerelease)

Changes since v1.1.2-pre.15:

- Sync scripts\PSBuild.psm1 (ktsu[bot])
- Sync .editorconfig (ktsu[bot])
- Sync .gitattributes (ktsu[bot])
- Sync .gitignore (ktsu[bot])
- Sync .mailmap (ktsu[bot])
- Sync .runsettings (ktsu[bot])

## v1.1.2-pre.15 (prerelease)

No significant changes detected since v1.1.2-pre.14.

## v1.1.2-pre.14 (prerelease)

No significant changes detected since v1.1.2-pre.13.

## v1.1.2-pre.13 (prerelease)

No significant changes detected since v1.1.2-pre.12.

## v1.1.2-pre.12 (prerelease)

No significant changes detected since v1.1.2-pre.11.

## v1.1.2-pre.11 (prerelease)

No significant changes detected since v1.1.2-pre.10.

## v1.1.2-pre.10 (prerelease)

No significant changes detected since v1.1.2-pre.9.

## v1.1.2-pre.9 (prerelease)

No significant changes detected since v1.1.2-pre.8.

## v1.1.2-pre.8 (prerelease)

No significant changes detected since v1.1.2-pre.7.

## v1.1.2-pre.7 (prerelease)

No significant changes detected since v1.1.2-pre.6.

## v1.1.2-pre.6 (prerelease)

No significant changes detected since v1.1.2-pre.5.

## v1.1.2-pre.5 (prerelease)

No significant changes detected since v1.1.2-pre.4.

## v1.1.2-pre.4 (prerelease)

No significant changes detected since v1.1.2-pre.3.

## v1.1.2-pre.3 (prerelease)

No significant changes detected since v1.1.2-pre.2.

## v1.1.2-pre.2 (prerelease)

No significant changes detected since v1.1.2-pre.1.

## v1.1.2-pre.1 (prerelease)

Changes since v1.1.1:

- Sync scripts\PSBuild.psm1 (ktsu[bot])

## v1.1.1 (patch)

Changes since v1.1.0:

- Remove Directory.Build.props and Directory.Build.targets files, delete commit metadata and changelog scripts, and add copyright notice to CodeBlocker.cs. (matt-edmondson)
- Enhance documentation and project metadata. Updated DESCRIPTION.md to clarify the purpose of CodeBlocker and expanded README.md with detailed introduction, features, installation instructions, usage examples, and API reference. Changed project SDK in CodeBlocker.csproj to ktsu.Sdk.Lib/1.8.0. (matt-edmondson)

## v1.1.1-pre.2 (prerelease)

Changes since v1.1.1-pre.1:

- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .editorconfig (ktsu[bot])
- Sync .runsettings (ktsu[bot])

## v1.1.1-pre.1 (prerelease)

Changes since v1.1.0:

- Sync .editorconfig (ktsu[bot])

## v1.1.0 (minor)

Changes since v1.0.0:

- Add LICENSE template (matt-edmondson)
- Update .editorconfig for improved code style and naming (matt-edmondson)
- Add automation scripts for metadata management and versioning (matt-edmondson)
- Renamed metadata files (matt-edmondson)
- Replace LICENSE file with LICENSE.md and update copyright information (matt-edmondson)
- Update VERSION (matt-edmondson)
- Migrate ktsu.io to ktsu namespace (matt-edmondson)

## v1.0.32-pre.2 (prerelease)

Changes since v1.0.32-pre.1:

- Sync scripts\make-version.ps1 (ktsu[bot])
- Sync scripts\make-changelog.ps1 (ktsu[bot])

## v1.0.32-pre.1 (prerelease)

Changes since v1.0.31:

- Sync scripts\make-version.ps1 (ktsu[bot])
- Sync scripts\make-changelog.ps1 (ktsu[bot])
- Sync .editorconfig (ktsu[bot])
- Sync .gitignore (ktsu[bot])
- Sync Directory.Build.targets (ktsu[bot])

## v1.0.31 (patch)

Changes since v1.0.30:

- Update .editorconfig for improved code style and naming (matt-edmondson)

## v1.0.31-pre.3 (prerelease)

Changes since v1.0.31-pre.2:

- Sync scripts\make-version.ps1 (ktsu[bot])
- Sync scripts\make-changelog.ps1 (ktsu[bot])

## v1.0.31-pre.2 (prerelease)

Changes since v1.0.31-pre.1:

- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.0.31-pre.1 (prerelease)

Changes since v1.0.30:

- Sync scripts\make-version.ps1 (ktsu[bot])
- Sync scripts\make-changelog.ps1 (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Bump MSTest from 3.7.2 to 3.7.3 (dependabot[bot])
- Bump MSTest from 3.7.1 to 3.7.2 (dependabot[bot])
- Bump coverlet.collector from 6.0.3 to 6.0.4 (dependabot[bot])
- Bump MSTest from 3.7.0 to 3.7.1 (dependabot[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync scripts\make-version.ps1 (ktsu[bot])
- Sync scripts\make-changelog.ps1 (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync scripts\make-version.ps1 (ktsu[bot])
- Sync .mailmap (ktsu[bot])
- Sync scripts\make-changelog.ps1 (ktsu[bot])
- Sync .mailmap (ktsu[bot])
- Sync Directory.Build.targets (ktsu[bot])
- Sync Directory.Build.props (ktsu[bot])

## v1.0.30

No significant changes detected since v1.0.30-pre.29.

## v1.0.30-pre.29 (prerelease)

Changes since v1.0.30-pre.28:

- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.0.30-pre.28 (prerelease)

Changes since v1.0.30-pre.27:

- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.0.30-pre.27 (prerelease)

No significant changes detected since v1.0.30-pre.26.

## v1.0.30-pre.26 (prerelease)

No significant changes detected since v1.0.30-pre.25.

## v1.0.30-pre.25 (prerelease)

Changes since v1.0.30-pre.24:

- Bump MSTest from 3.7.2 to 3.7.3 (dependabot[bot])

## v1.0.30-pre.24 (prerelease)

No significant changes detected since v1.0.30-pre.23.

## v1.0.30-pre.23 (prerelease)

No significant changes detected since v1.0.30-pre.22.

## v1.0.30-pre.22 (prerelease)

Changes since v1.0.30-pre.21:

- Bump MSTest from 3.7.1 to 3.7.2 (dependabot[bot])

## v1.0.30-pre.21 (prerelease)

Changes since v1.0.30-pre.20:

- Bump coverlet.collector from 6.0.3 to 6.0.4 (dependabot[bot])

## v1.0.30-pre.20 (prerelease)

No significant changes detected since v1.0.30-pre.19.

## v1.0.30-pre.19 (prerelease)

No significant changes detected since v1.0.30-pre.18.

## v1.0.30-pre.18 (prerelease)

Changes since v1.0.30-pre.17:

- Bump MSTest from 3.7.0 to 3.7.1 (dependabot[bot])

## v1.0.30-pre.17 (prerelease)

No significant changes detected since v1.0.30-pre.16.

## v1.0.30-pre.16 (prerelease)

No significant changes detected since v1.0.30-pre.15.

## v1.0.30-pre.15 (prerelease)

Changes since v1.0.30-pre.14:

- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.0.30-pre.14 (prerelease)

Changes since v1.0.30-pre.13:

- Sync scripts\make-version.ps1 (ktsu[bot])
- Sync scripts\make-changelog.ps1 (ktsu[bot])

## v1.0.30-pre.13 (prerelease)

No significant changes detected since v1.0.30-pre.12.

## v1.0.30-pre.12 (prerelease)

Changes since v1.0.30-pre.11:

- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.0.30-pre.11 (prerelease)

No significant changes detected since v1.0.30-pre.10.

## v1.0.30-pre.10 (prerelease)

No significant changes detected since v1.0.30-pre.9.

## v1.0.30-pre.9 (prerelease)

Changes since v1.0.30-pre.8:

- Sync scripts\make-version.ps1 (ktsu[bot])
- Sync .mailmap (ktsu[bot])

## v1.0.30-pre.8 (prerelease)

Changes since v1.0.30-pre.7:

- Sync scripts\make-changelog.ps1 (ktsu[bot])

## v1.0.30-pre.7 (prerelease)

Changes since v1.0.30-pre.6:

- Add automation scripts for metadata management and versioning (matt-edmondson)

## v1.0.30-pre.6 (prerelease)

No significant changes detected since v1.0.30-pre.5.

## v1.0.30-pre.5 (prerelease)

Changes since v1.0.30-pre.4:

- Bump coverlet.collector from 6.0.2 to 6.0.3 (dependabot[bot])

## v1.0.30-pre.4 (prerelease)

No significant changes detected since v1.0.30-pre.3.

## v1.0.30-pre.3 (prerelease)

Changes since v1.0.30-pre.2:

- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.0.30-pre.2 (prerelease)

Changes since v1.0.30-pre.1:

- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.0.30-pre.1 (prerelease)

Changes since v1.0.29-pre.1:

- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.0.29-pre.1 (prerelease)

Changes since v1.0.28:

- Renamed metadata files (matt-edmondson)

## v1.0.28 (patch)

Changes since v1.0.27:

- Sync icon.png (ktsu[bot])

## v1.0.27 (patch)

Changes since v1.0.26:

- Sync Directory.Build.props (ktsu[bot])

## v1.0.26 (patch)

Changes since v1.0.25:

- Sync Directory.Build.props (ktsu[bot])

## v1.0.25 (patch)

Changes since v1.0.24:

- Sync Directory.Build.props (ktsu[bot])

## v1.0.24 (patch)

Changes since v1.0.23:

- Replace LICENSE file with LICENSE.md and update copyright information (matt-edmondson)

## v1.0.23 (patch)

Changes since v1.0.22:

- Sync Directory.Build.targets (ktsu[bot])

## v1.0.22 (patch)

Changes since v1.0.21:

- Sync Directory.Build.targets (ktsu[bot])
- Sync Directory.Build.targets (ktsu[bot])
- Sync Directory.Build.targets (ktsu[bot])
- Sync icon.png (ktsu[bot])
- Sync Directory.Build.props (ktsu[bot])
- Sync Directory.Build.targets (ktsu[bot])
- Sync Directory.Build.props (ktsu[bot])

## v1.0.21 (patch)

Changes since v1.0.20:

- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.0.20 (patch)

Changes since v1.0.19:

- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.0.19 (patch)

Changes since v1.0.18:

- Sync Directory.Build.targets (ktsu[bot])
- Sync Directory.Build.props (ktsu[bot])

## v1.0.18 (patch)

Changes since v1.0.17:

- Sync Directory.Build.targets (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync Directory.Build.targets (ktsu[bot])
- Sync Directory.Build.props (ktsu[bot])
- Sync Directory.Build.props (ktsu[bot])
- Sync Directory.Build.targets (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.0.17 (patch)

Changes since v1.0.16:

- Bump MSTest.TestFramework from 3.6.3 to 3.6.4 (dependabot[bot])
- Bump MSTest.TestAdapter from 3.6.3 to 3.6.4 (dependabot[bot])

## v1.0.16 (patch)

Changes since v1.0.15:

- Sync Directory.Build.targets (ktsu[bot])

## v1.0.15 (patch)

Changes since v1.0.14:

- Sync Directory.Build.props (ktsu[bot])

## v1.0.14 (patch)

Changes since v1.0.13:

- Sync Directory.Build.targets (ktsu[bot])
- Sync Directory.Build.props (ktsu[bot])

## v1.0.13 (patch)

Changes since v1.0.12:

- Bump MSTest.TestAdapter from 3.6.2 to 3.6.3 (dependabot[bot])
- Bump Microsoft.NET.Test.Sdk in the microsoft group (dependabot[bot])

## v1.0.12 (patch)

Changes since v1.0.11:

- Bump MSTest.TestFramework from 3.6.2 to 3.6.3 (dependabot[bot])

## v1.0.11 (patch)

Changes since v1.0.10:

- Bump MSTest.TestAdapter from 3.6.1 to 3.6.2 (dependabot[bot])
- Bump MSTest.TestFramework from 3.6.0 to 3.6.2 (dependabot[bot])

## v1.0.10 (patch)

Changes since v1.0.9:

- Bump MSTest.TestAdapter from 3.6.0 to 3.6.1 (dependabot[bot])

## v1.0.10-pre.1 (prerelease)

Changes since v1.0.9:

- Renamed metadata files (matt-edmondson)
- Replace LICENSE file with LICENSE.md and update copyright information (matt-edmondson)
- Update VERSION to 1.0.17 (matt-edmondson)
- Update VERSION to 1.0.16 (matt-edmondson)
- Update VERSION to 1.0.15 (matt-edmondson)
- Update VERSION to 1.0.14 (matt-edmondson)
- Update VERSION to 1.0.13 (matt-edmondson)
- Update VERSION to 1.0.12 (matt-edmondson)
- Update VERSION to 1.0.11 (matt-edmondson)
- Update VERSION to 1.0.10 (matt-edmondson)

## v1.0.9 (patch)

Changes since v1.0.8:

- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.0.8 (patch)

Changes since v1.0.7:

- Update VERSION to 1.0.8 (matt-edmondson)

## v1.0.7 (patch)

Changes since v1.0.6:

- Sync .github\dependabot.yml (ktsu[bot])
- Sync .github\dependabot.yml (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.0.6 (patch)

Changes since v1.0.5:

- Sync .github\workflows\dependabot-merge.yml (ktsu[bot])

## v1.0.5 (patch)

Changes since v1.0.4:

- Sync .github\workflows\dependabot-merge.yml (ktsu[bot])

## v1.0.4 (patch)

Changes since v1.0.3:

- Sync .github\workflows\dependabot-merge.yml (ktsu[bot])

## v1.0.3 (patch)

Changes since v1.0.2:

- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Sync .github\workflows\dependabot-merge.yml (ktsu[bot])
- Bump MSTest.TestAdapter from 3.5.2 to 3.6.0 (dependabot[bot])
- Sync .github\workflows\dependabot-merge.yml (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])
- Bump MSTest.TestFramework from 3.5.2 to 3.6.0 (dependabot[bot])

## v1.0.2 (patch)

Changes since v1.0.1:

- Sync .github\dependabot.yml (ktsu[bot])
- Sync .github\workflows\dotnet.yml (ktsu[bot])

## v1.0.1 (patch)

Changes since v1.0.0:

- Update VERSION (matt-edmondson)
- Migrate ktsu.io to ktsu namespace (matt-edmondson)

## v1.0.0 (major)

- Update dotnet.yml (matt-edmondson)
- Update dotnet.yml (matt-edmondson)
- Update build scripts (matt-edmondson)
- Update dotnet.yml (matt-edmondson)
- Update Directory.Build.targets (matt-edmondson)
- Update Directory.Build.props (matt-edmondson)
- Update build config (matt-edmondson)
- Update LICENSE (matt-edmondson)
- Update nuget.config (matt-edmondson)
- Update nuget.config (matt-edmondson)
- Add github package support (matt-edmondson)
- Update description and readme (matt-edmondson)
- Update LICENSE (matt-edmondson)
- Create dependabot-merge.yml (matt-edmondson)
- Update dotnet.yml (matt-edmondson)
- Update Directory.Build.props (matt-edmondson)
- Read from AUTHORS file during build (matt-edmondson)
- Read PackageDescription from DESCRIPTION file (matt-edmondson)
- Create VERSION (matt-edmondson)
- Read from VERSION when building (matt-edmondson)
- Assign dependabot PRs to matt (matt-edmondson)
- Dont try to push packages when building pull requests (matt-edmondson)
- Avoid double upload of symbols package (matt-edmondson)
- Enable dependabot and sourcelink (matt-edmondson)
- Migrate from .project.props to Directory.Build.props (matt-edmondson)
- Add XML documentation (matt-edmondson)
- Set GenerateDocumentationFile (matt-edmondson)
- Fix code style errors (matt-edmondson)
- Update .editorconfig (matt-edmondson)
- Update README.md (matt-edmondson)
- Initial commit after extricating out of Schema Tools project (matt-edmondson)
- Initial commit (matt-edmondson)

