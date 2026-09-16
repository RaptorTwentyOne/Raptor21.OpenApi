using System.Threading.Tasks;

using Raptor21.OpenApi.Generics.CodeGen;

using Xunit;

namespace Raptor21.OpenApi.Generics.Tests;

/// <summary>
/// The type imports of client.ts and queries.ts are decided by code, never by doc comments. A summary that
/// names a type the operation does not use ("the same rows the ProductDto grid shows") must not import it:
/// the consumer's noUnusedLocals and eslint no-unused-vars fail on the unused import.
/// </summary>
public sealed class TypeScriptImportsTests
{
    private const string Document = """
        {
          "openapi": "3.0.4",
          "info": { "title": "Imports", "version": "1.0" },
          "paths": {
            "/things": {
              "get": {
                "tags": [ "Things" ],
                "summary": "Lists things — the same rows the Other grid shows, see Other for the columns.",
                "responses": {
                  "200": {
                    "description": "OK",
                    "content": { "application/json": { "schema": { "$ref": "#/components/schemas/Thing" } } }
                  }
                }
              }
            }
          },
          "components": {
            "schemas": {
              "Thing": { "type": "object", "properties": { "id": { "type": "string" } } },
              "Other": { "type": "object", "properties": { "name": { "type": "string" } } }
            }
          }
        }
        """;

    [Fact]
    public async Task A_type_named_only_in_a_doc_comment_is_not_imported()
    {
        var document = await Documents.FromJsonAsync(Document);
        var output = new TypeScriptClientGenerator(new TypeScriptClientGeneratorSettings { GenerateQueries = true }).Generate(document);

        Assert.Contains("import type { Thing } from './types';", output.Client);
        Assert.DoesNotContain("Other }", output.Client);
        Assert.DoesNotContain("{ Other", output.Client);
        // The comment itself still carries the name — only the import line changed.
        Assert.Contains("see Other for the columns", output.Client);
        // Both types are still emitted; the model file is not what changed.
        Assert.Contains("export interface Other", output.Types);
    }
}
