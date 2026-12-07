using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Signhost.APIClient.Rest.DataObjects;
using Signhost.APIClient.Rest.ErrorHandling;

namespace Signhost.APIClient.Rest;

/// <summary>
/// Implements the <see cref="ISignhostApiClient"/> interface which provides
/// an signhost api client implementation.
/// </summary>
public class SignhostApiClient
	: ISignhostApiClient
	, IDisposable
{
	private const string ApiVersion = "v1";

	private static readonly string Version = GetVersion()
		?? throw new InvalidOperationException("Unknown assembly version.");

	private readonly ISignhostApiClientSettings settings;
	private readonly HttpClient client;

	/// <summary>
	/// Initializes a new instance of the <see cref="SignhostApiClient"/> class.
	/// Set your usertoken and APPKey by creating a <see cref="SignhostApiClientSettings"/>.
	/// </summary>
	/// <param name="settings"><see cref="SignhostApiClientSettings"/>.</param>
	public SignhostApiClient(ISignhostApiClientSettings settings)
		: this(settings, new HttpClient())
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="SignhostApiClient"/> class.
	/// Set your usertoken and APPKey by creating a <see cref="SignhostApiClientSettings"/>.
	/// </summary>
	/// <param name="settings"><see cref="SignhostApiClientSettings"/>.</param>
	/// <param name="httpClient"><see cref="HttpClient"/> to use for all http calls.</param>
	public SignhostApiClient(
		ISignhostApiClientSettings settings,
		HttpClient httpClient)
	{
		settings.ThrowIfNullOrEmpty(nameof(settings));
		httpClient.ThrowIfNullOrEmpty(nameof(httpClient));

		this.settings = settings;
		client = httpClient;
		client.BaseAddress = new Uri(
			settings.Endpoint + (settings.Endpoint.EndsWith("/") ? string.Empty : "/"));
		client.DefaultRequestHeaders.UserAgent.Add(
			new ProductInfoHeaderValue("SignhostClientLibrary", Version));
		client.DefaultRequestHeaders.Add("Application", ApplicationHeader);

		if (!string.IsNullOrWhiteSpace(settings.UserToken)) {
			client.DefaultRequestHeaders.Add("Authorization", AuthorizationHeader);
		}

		client.DefaultRequestHeaders.Accept.Add(
			MediaTypeWithQualityHeaderValue.Parse($"application/vnd.signhost.{ApiVersion}+json"));
		settings.AddHeader?.Invoke(client.DefaultRequestHeaders.Add);
	}

	private string ApplicationHeader => $"APPKey {settings.APPKey}";

	private string AuthorizationHeader => $"APIKey {settings.UserToken}";

	/// <inheritdoc />
	public async Task<Transaction> CreateTransactionAsync(
		CreateTransactionRequest request,
		CancellationToken cancellationToken = default)
	{
		request.ThrowIfNullOrEmpty(nameof(request));

		var result = await client
			.PostAsync("transaction", JsonContent.From(request), cancellationToken)
			.EnsureSignhostSuccessStatusCodeAsync()
			.ConfigureAwait(false);

		return await result.Content.FromJsonAsync<Transaction>().ConfigureAwait(false)
			?? throw new InvalidOperationException("Failed to deserialize the transaction.");
	}

	/// <inheritdoc />
	public async Task<ApiResponse<Transaction>> GetTransactionResponseAsync(
		string transactionId,
		CancellationToken cancellationToken = default)
	{
		transactionId.ThrowIfNullOrEmpty(nameof(transactionId));

		var result = await client
			.GetAsync("transaction".JoinPaths(transactionId), cancellationToken)
			.EnsureSignhostSuccessStatusCodeAsync(HttpStatusCode.Gone)
			.ConfigureAwait(false);
		var transaction = await result.Content.FromJsonAsync<Transaction>().ConfigureAwait(false);

		return new ApiResponse<Transaction>(result, transaction);
	}

	/// <inheritdoc />
	public async Task<Transaction> GetTransactionAsync(
		string transactionId,
		CancellationToken cancellationToken = default)
	{
		var response = await GetTransactionResponseAsync(transactionId, cancellationToken)
			.ConfigureAwait(false);

		await response.EnsureAvailableStatusCodeAsync(cancellationToken).ConfigureAwait(false);

		return response.Value
			?? throw new InvalidOperationException("Failed to deserialize the transaction.");
	}

	/// <inheritdoc />
	public async Task DeleteTransactionAsync(
		string transactionId,
		DeleteTransactionOptions? options = default,
		CancellationToken cancellationToken = default)
	{
		transactionId.ThrowIfNullOrEmpty(nameof(transactionId));
		options ??= new DeleteTransactionOptions();

		var request = new HttpRequestMessage(
			HttpMethod.Delete,
			"transaction".JoinPaths(transactionId)) {
			Content = JsonContent.From(options),
		};

		await client
			.SendAsync(request, cancellationToken)
			.EnsureSignhostSuccessStatusCodeAsync()
			.ConfigureAwait(false);
	}

	/// <inheritdoc />
	public async Task AddOrReplaceFileMetaToTransactionAsync(
		FileMeta fileMeta,
		string transactionId,
		string fileId,
		CancellationToken cancellationToken = default)
	{
		fileMeta.ThrowIfNullOrEmpty(nameof(fileMeta));
		transactionId.ThrowIfNullOrEmpty(nameof(transactionId));
		fileId.ThrowIfNullOrEmpty(nameof(fileId));

		await client
			.PutAsync(
				"transaction".JoinPaths(transactionId, "file", fileId),
				JsonContent.From(fileMeta),
				cancellationToken)
			.EnsureSignhostSuccessStatusCodeAsync()
			.ConfigureAwait(false);
	}

	/// <inheritdoc />
	public async Task AddOrReplaceFileToTransactionAsync(
		Stream fileStream,
		string transactionId,
		string fileId,
		FileUploadOptions? uploadOptions = default,
		CancellationToken cancellationToken = default)
	{
		fileStream.ThrowIfNullOrEmpty(nameof(fileStream));
		transactionId.ThrowIfNullOrEmpty(nameof(transactionId));
		fileId.ThrowIfNullOrEmpty(nameof(fileId));

		uploadOptions ??= new FileUploadOptions();

		var content = new StreamContent(fileStream).WithDigest(
			fileStream,
			uploadOptions.DigestOptions);
		content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");

		await client
			.PutAsync(
				"transaction".JoinPaths(transactionId, "file", fileId),
				content,
				cancellationToken)
			.EnsureSignhostSuccessStatusCodeAsync()
			.ConfigureAwait(false);
	}

	/// <inheritdoc />
	public async Task AddOrReplaceFileToTransactionAsync(
		string filePath,
		string transactionId,
		string fileId,
		FileUploadOptions? uploadOptions = default,
		CancellationToken cancellationToken = default)
	{
		filePath.ThrowIfNullOrEmpty(nameof(filePath));

		using Stream fileStream = File.Open(
			filePath,
			FileMode.Open,
			FileAccess.Read,
			FileShare.Delete | FileShare.Read);

		await AddOrReplaceFileToTransactionAsync(
				fileStream,
				transactionId,
				fileId,
				uploadOptions,
				cancellationToken)
			.ConfigureAwait(false);
	}

	/// <inheritdoc />
	public async Task StartTransactionAsync(
		string transactionId,
		CancellationToken cancellationToken = default)
	{
		transactionId.ThrowIfNullOrEmpty(nameof(transactionId));

		if (string.IsNullOrWhiteSpace(transactionId)) {
			throw new ArgumentException(
				"Cannot be empty or contain only whitespaces.",
				nameof(transactionId));
		}

		await client
			.PutAsync("transaction".JoinPaths(transactionId, "start"), null, cancellationToken)
			.EnsureSignhostSuccessStatusCodeAsync()
			.ConfigureAwait(false);
	}

	/// <inheritdoc />
	public async Task<Stream> GetReceiptAsync(
		string transactionId,
		CancellationToken cancellationToken = default)
	{
		transactionId.ThrowIfNullOrEmpty(nameof(transactionId));

		if (string.IsNullOrWhiteSpace(transactionId)) {
			throw new ArgumentException(
				"Cannot be empty or contain only whitespaces.",
				nameof(transactionId));
		}

		var response = await client
			.GetAsync(
				"file".JoinPaths("receipt", transactionId),
				cancellationToken)
			.EnsureSignhostSuccessStatusCodeAsync()
			.ConfigureAwait(false);

		return await response.Content
#if NET8_0_OR_GREATER
			.ReadAsStreamAsync(cancellationToken)
#else
			.ReadAsStreamAsync()
#endif
			.ConfigureAwait(false);
	}

	/// <inheritdoc />
	public async Task<IReadOnlyList<Team>> GetTeamsAsync(
		CancellationToken cancellationToken = default)
	{
		var result = await client
			.GetAsync("teams", cancellationToken)
			.EnsureSignhostSuccessStatusCodeAsync()
			.ConfigureAwait(false);

		return await result.Content.FromJsonAsync<List<Team>>().ConfigureAwait(false)
			?? throw new InvalidOperationException("Failed to deserialize the teams.");
	}

	/// <inheritdoc />
	public async Task SetTransactionTeamAsync(
		string transactionId,
		Guid? teamId,
		CancellationToken cancellationToken = default)
	{
		transactionId.ThrowIfNullOrEmpty(nameof(transactionId));

		await client
			.PutAsync(
				"transaction".JoinPaths(transactionId, "team"),
				JsonContent.From(new SetTransactionTeamRequest { TeamId = teamId }),
				cancellationToken)
			.EnsureSignhostSuccessStatusCodeAsync()
			.ConfigureAwait(false);
	}

	/// <inheritdoc />
	public async Task<Stream> GetDocumentAsync(
		string transactionId,
		string fileId,
		CancellationToken cancellationToken = default)
	{
		transactionId.ThrowIfNullOrEmpty(nameof(transactionId));

		if (string.IsNullOrWhiteSpace(transactionId)) {
			throw new ArgumentException(
				"Cannot be empty or contain only whitespaces.",
				nameof(transactionId));
		}

		fileId.ThrowIfNullOrEmpty(nameof(fileId));

		if (string.IsNullOrWhiteSpace(fileId)) {
			throw new ArgumentException(
				"Cannot be empty or contain only whitespaces.",
				nameof(fileId));
		}

		var response = await client
			.GetAsync(
				"transaction".JoinPaths(transactionId, "file", fileId),
				cancellationToken)
			.EnsureSignhostSuccessStatusCodeAsync()
			.ConfigureAwait(false);

		return await response.Content
#if NET8_0_OR_GREATER
			.ReadAsStreamAsync(cancellationToken)
#else
			.ReadAsStreamAsync()
#endif
			.ConfigureAwait(false);
	}

	/// <inheritdoc/>
	public void Dispose()
	{
		Dispose(true);
		GC.SuppressFinalize(this);
	}

	/// <summary>
	/// Disposes the instance.
	/// </summary>
	/// <param name="disposing">Is <see cref="Dispose"/> callled.</param>
	protected virtual void Dispose(bool disposing)
	{
		if (disposing) {
			client?.Dispose();
		}
	}

	private static string? GetVersion()
		=> typeof(SignhostApiClient)
#if TYPEINFO
			.GetTypeInfo()
#endif
			?.Assembly?.GetCustomAttribute<AssemblyFileVersionAttribute>()
			?.Version;
}
