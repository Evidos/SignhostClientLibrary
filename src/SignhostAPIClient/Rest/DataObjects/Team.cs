using System;

namespace Signhost.APIClient.Rest.DataObjects;

/// <summary>
/// A team of an organization that transactions can be assigned to.
/// </summary>
public class Team
{
	/// <summary>
	/// Gets or sets the unique identifier of the team.
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// Gets or sets the name of the team.
	/// </summary>
	public string Name { get; set; } = default!;
}
