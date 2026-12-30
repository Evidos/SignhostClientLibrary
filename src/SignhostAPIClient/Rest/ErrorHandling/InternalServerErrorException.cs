using System;
using System.Net.Http.Headers;

namespace Signhost.APIClient.Rest.ErrorHandling;

[Serializable]
public class InternalServerErrorException
	: SignhostRestApiClientException
{
	public InternalServerErrorException()
		: base()
	{
	}

	public InternalServerErrorException(string message)
		: base(message)
	{
	}

	public InternalServerErrorException(
		string message, RetryConditionHeaderValue? retryAfter)
		: base(message)
	{
		HelpLink = "https://api.signhost.com/Help";
		RetryAfter = retryAfter.ToDateTimeOffset();
	}

#if SERIALIZABLE
	protected InternalServerErrorException(
		SerializationInfo info,
		StreamingContext context)
		: base(info, context)
	{
	}
#endif

	/// <summary>
	/// Gets the moment after which the request can be retried, or
	/// <c>null</c> when the API didn't send a Retry-After header.
	/// </summary>
	public DateTimeOffset? RetryAfter { get; private set; }
}
