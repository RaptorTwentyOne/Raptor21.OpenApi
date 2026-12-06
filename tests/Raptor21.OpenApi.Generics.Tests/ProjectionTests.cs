using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Mvc.Testing;

using Xunit;

namespace Raptor21.OpenApi.Generics.Tests;

/// <summary>
/// Runs the sample service and reads the document it serves.
/// </summary>
/// <remarks>
/// The emitter tests work from committed documents, so nothing else loads the projection together with the
/// Swashbuckle version it is built for. That gap let 0.2.1 build cleanly against a newer Swashbuckle and then
/// answer 500 for every document: the filters were compiled against members the newer Microsoft.OpenApi no
/// longer has. This test fails on that, and on any change to what the projection writes.
/// </remarks>
public sealed class ProjectionTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task The_sample_service_serves_the_committed_document()
    {
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/swagger/v1/swagger.json");
        var body = await response.Content.ReadAsStringAsync();

        Assert.True(response.StatusCode == HttpStatusCode.OK, $"The document answered {(int)response.StatusCode}: {body}");
        var committed = JsonNode.Parse(File.ReadAllText(CommittedDocumentPath()));
        Assert.True(
            JsonNode.DeepEquals(committed, JsonNode.Parse(body)),
            $"The served document differs from samples/Raptor21.OpenApi.Generics.Sample/openapi.json. Served: {body}");
    }

    private static string CommittedDocumentPath([CallerFilePath] string thisFilePath = "")
        => Path.GetFullPath(Path.Combine(
            Path.GetDirectoryName(thisFilePath)!, "..", "..", "samples", "Raptor21.OpenApi.Generics.Sample", "openapi.json"));
}
