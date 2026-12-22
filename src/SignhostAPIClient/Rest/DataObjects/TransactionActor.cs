using System;

namespace Signhost.APIClient.Rest.DataObjects;

/// <summary>
/// The user who performed an action on a transaction.
/// </summary>
public class TransactionActor
{
	/// <summary>
	/// Gets or sets the unique identifier of the user.
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// Gets or sets the email address of the user. Null when the user no
	/// longer exists.
	/// </summary>
	public string? Email { get; set; }

	/// <summary>
	/// Gets or sets when the action was performed.
	/// </summary>
	public DateTimeOffset Timestamp { get; set; }
}
