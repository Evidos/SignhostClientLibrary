using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Signhost.APIClient.Rest.DataObjects;

public class Transaction
{
	public string Id { get; set; } = default!;

	/// <summary>
	/// Gets the <see cref="DateTimeOffset"/> when the <see cref="Transaction"/> was created.
	/// </summary>
	public DateTimeOffset CreatedDateTime { get; set; }

	// Superseded by CancelledBy.Timestamp, but still returned by the API and
	// the only cancel time of transactions cancelled before CancelledBy was
	// recorded. Kept for compatibility, hidden from IntelliSense, not documented.
	[EditorBrowsable(EditorBrowsableState.Never)]
	public DateTimeOffset? CanceledDateTime { get; set; }

	/// <summary>
	/// Gets the cancellation reason when the <see cref="Transaction" /> was cancelled.
	/// </summary>
	public string? CancellationReason { get; set; }

	public IDictionary<string, FileEntry> Files { get; set; } = new Dictionary<string, FileEntry>();

	public TransactionStatus Status { get; set; }

	public bool Seal { get; set; }

	public IList<Signer> Signers { get; set; } = new List<Signer>();

	public IList<Receiver> Receivers { get; set; } = new List<Receiver>();

	public string? Reference { get; set; }

	public string? PostbackUrl { get; set; }

	public int SignRequestMode { get; set; }

	public int DaysToExpire { get; set; }

	public string? Language { get; set; }

	public bool SendEmailNotifications { get; set; }

	public dynamic? Context { get; set; }

	/// <summary>
	/// Gets or sets the team the <see cref="Transaction"/> belongs to.
	/// Null when the transaction is personal.
	/// </summary>
	public Team? Team { get; set; }

	/// <summary>
	/// Gets or sets the user who cancelled the <see cref="Transaction"/>.
	/// Null when it was not cancelled.
	/// </summary>
	public TransactionActor? CancelledBy { get; set; }

	/// <summary>
	/// Gets or sets the user who deleted the <see cref="Transaction"/>.
	/// Null when it was not deleted.
	/// </summary>
	public TransactionActor? DeletedBy { get; set; }
}
