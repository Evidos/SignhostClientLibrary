using System;
using System.Text.Json.Serialization;

namespace Signhost.APIClient.Rest.DataObjects;

internal class SetTransactionTeamRequest
{
	// A null team id makes the transaction personal, so it must be sent.
	[JsonIgnore(Condition = JsonIgnoreCondition.Never)]
	public Guid? TeamId { get; set; }
}
