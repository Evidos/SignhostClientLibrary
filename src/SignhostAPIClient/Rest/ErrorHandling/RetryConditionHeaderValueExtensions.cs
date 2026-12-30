using System;
using System.Net.Http.Headers;

namespace Signhost.APIClient.Rest.ErrorHandling;

internal static class RetryConditionHeaderValueExtensions
{
	internal static DateTimeOffset? ToDateTimeOffset(
		this RetryConditionHeaderValue? retryAfter)
	{
		if (retryAfter?.Delta is not null) {
			return DateTimeOffset.Now + retryAfter.Delta;
		}

		return retryAfter?.Date;
	}
}
