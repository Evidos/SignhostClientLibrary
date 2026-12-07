using System;
using System.Text.Json;
using FluentAssertions;
using Signhost.APIClient.Rest.DataObjects;
using Xunit;

namespace Signhost.APIClient.Rest.Tests;

public class TeamModelTests
{
	private static readonly Guid TeamId = Guid.Parse("0f8fad5b-d9cb-469f-a165-70867728950e");

	[Fact]
	public void CreateTransactionRequest_with_TeamId_should_serialize_the_team_id()
	{
		var request = new CreateTransactionRequest { TeamId = TeamId };

		string json = JsonSerializer.Serialize(request, SignhostJsonSerializerOptions.Default);

		using var document = JsonDocument.Parse(json);
		document.RootElement.GetProperty("TeamId").GetGuid().Should().Be(TeamId);
	}

	[Fact]
	public void CreateTransactionRequest_without_TeamId_should_omit_the_team_id()
	{
		string json = JsonSerializer.Serialize(new CreateTransactionRequest(), SignhostJsonSerializerOptions.Default);

		json.Should().NotContain("TeamId");
	}

	[Fact]
	public void Transaction_with_Team_should_deserialize_the_team()
	{
		string json = $$"""{ "Id": "t1", "Team": { "Id": "{{TeamId}}", "Name": "Sales" } }""";

		var transaction = JsonSerializer.Deserialize<Transaction>(json, SignhostJsonSerializerOptions.Default);

		transaction!.Team.Should().NotBeNull();
		transaction.Team!.Id.Should().Be(TeamId);
		transaction.Team.Name.Should().Be("Sales");
	}

	[Fact]
	public void Transaction_with_null_Team_should_deserialize_to_null()
	{
		var transaction = JsonSerializer.Deserialize<Transaction>(
			"""{ "Id": "t1", "Team": null }""",
			SignhostJsonSerializerOptions.Default);

		transaction!.Team.Should().BeNull();
	}

	[Fact]
	public void PostbackTransaction_with_Team_should_deserialize_the_team()
	{
		string json = $$"""{ "Id": "t1", "Checksum": "abc", "Team": { "Id": "{{TeamId}}", "Name": "Sales" } }""";

		var postback = JsonSerializer.Deserialize<PostbackTransaction>(json, SignhostJsonSerializerOptions.Default);

		postback!.Team!.Id.Should().Be(TeamId);
		postback.Team.Name.Should().Be("Sales");
	}
}
