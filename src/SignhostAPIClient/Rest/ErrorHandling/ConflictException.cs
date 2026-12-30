using System;
using System.Net.Http.Headers;

namespace Signhost.APIClient.Rest.ErrorHandling;

/// <summary>
/// Thrown when the request conflicts with the current state of the resource
/// (HTTP 409), for example when a transaction is deleted while it is still
/// being signed.
/// </summary>
[Serializable]
public class ConflictException
	: SignhostRestApiClientException
{
	public ConflictException()
		: base()
	{
	}

	public ConflictException(string message)
		: base(message)
	{
	}

	public ConflictException(string message, Exception innerException)
		: base(message, innerException)
	{
		HelpLink = "https://api.signhost.com/Help";
	}

	public ConflictException(
		string message, RetryConditionHeaderValue? retryAfter)
		: base(message)
	{
		HelpLink = "https://api.signhost.com/Help";
		RetryAfter = retryAfter.ToDateTimeOffset();
	}

#if SERIALIZABLE
	protected ConflictException(
		SerializationInfo info,
		StreamingContext context)
		: base(info, context)
	{
	}
#endif

	/// <summary>
	/// Gets the moment after which the request can be retried, or
	/// <c>null</c> when the API didn't say that retrying would help.
	/// </summary>
	public DateTimeOffset? RetryAfter { get; private set; }
}
