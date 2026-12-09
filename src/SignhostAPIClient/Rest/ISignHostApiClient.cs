using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signhost.APIClient.Rest.DataObjects;

namespace Signhost.APIClient.Rest;

/// <summary>
/// Interface abstracting the available Signhost API calls.
/// </summary>
public interface ISignhostApiClient
{
	/// <summary>
	/// Creates a new transaction.
	/// </summary>
	/// <param name="request">A transaction creation request.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A transaction object.</returns>
	Task<Transaction> CreateTransactionAsync(
		CreateTransactionRequest request,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Adds meta data for a file to an existing transaction by providing a
	/// file location and a transaction id.
	/// </summary>
	/// <param name="fileMeta">Meta data for the file.</param>
	/// <param name="transactionId">A valid transaction Id of an existing transaction.</param>
	/// <param name="fileId">An Id for the file. Should be the same as the fileId in the <see cref="AddOrReplaceFileToTransaction"/>.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task.</returns>
	/// <remarks>Make sure to call this method before
	/// <see cref="AddOrReplaceFileToTransaction"/>.</remarks>
	Task AddOrReplaceFileMetaToTransactionAsync(
		FileMeta fileMeta,
		string transactionId,
		string fileId,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Add a file to a existing transaction by providing a file location
	/// and a transaction id.
	/// </summary>
	/// <param name="fileStream">A Stream containing the file to upload.</param>
	/// <param name="transactionId">A valid transaction Id of an existing transaction.</param>
	/// <param name="fileId">A Id for the file. Using the file name is recommended.
	/// If a file with the same fileId allready exists the file wil be replaced.</param>
	/// <param name="uploadOptions"><see cref="FileUploadOptions"/>.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A Task.</returns>
	Task AddOrReplaceFileToTransactionAsync(
		Stream fileStream,
		string transactionId,
		string fileId,
		FileUploadOptions? uploadOptions = default,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Add a file to a existing transaction by providing a file location
	/// and a transaction id.
	/// </summary>
	/// <param name="filePath">A string representation of the file path.</param>
	/// <param name="transactionId">A valid transaction Id of an existing transaction.</param>
	/// <param name="fileId">A Id for the file. Using the file name is recommended.
	/// If a file with the same fileId allready exists the file wil be replaced.</param>
	/// <param name="uploadOptions">Optional <see cref="FileUploadOptions"/>.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A Task.</returns>
	Task AddOrReplaceFileToTransactionAsync(
		string filePath,
		string transactionId,
		string fileId,
		FileUploadOptions? uploadOptions = default,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// start a existing transaction by providing transaction id.
	/// </summary>
	/// <param name="transactionId">A valid transaction Id of an existing transaction.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A Task.</returns>
	Task StartTransactionAsync(
		string transactionId,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Gets an exisiting transaction by providing a transaction id.
	/// </summary>
	/// <param name="transactionId">A valid transaction id for an existing transaction.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A <see cref="Transaction"/> object.</returns>
	Task<Transaction> GetTransactionAsync(
		string transactionId,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Gets a existing transaction by providing a transaction id.
	/// </summary>
	/// <param name="transactionId">A valid transaction Id of an existing transaction.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A <see cref="ApiResponse{Transaction}"/> object.</returns>
	Task<ApiResponse<Transaction>> GetTransactionResponseAsync(
		string transactionId,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Deletes a existing transaction by providing a transaction id.
	/// </summary>
	/// <param name="transactionId">A valid transaction Id of an existing transaction.</param>
	/// <param name="options">Optional <see cref="DeleteTransactionOptions"/>.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A Task.</returns>
	Task DeleteTransactionAsync(
		string transactionId,
		DeleteTransactionOptions? options = default,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Gets the signed document of a finished transaction by providing transaction id.
	/// </summary>
	/// <param name="transactionId">A valid transaction Id of an existing transaction.</param>
	/// <param name="fileId">A valid file Id of a signed document.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>Returns a stream containing the signed document data.</returns>
	Task<Stream> GetDocumentAsync(
		string transactionId,
		string fileId,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Gets the receipt of a finished transaction by providing transaction id.
	/// </summary>
	/// <param name="transactionId">A valid transaction Id of an finnished transaction.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>Returns a stream containing the receipt data.</returns>
	Task<Stream> GetReceiptAsync(
		string transactionId,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Gets the teams the caller is a member of.
	/// </summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The teams of the caller, empty when the caller is not in a team.</returns>
	Task<IReadOnlyList<Team>> GetTeamsAsync(
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Assigns an existing transaction to a team, or makes it personal.
	/// </summary>
	/// <remarks>
	/// Only the sender of the transaction can change its team. To assign or
	/// move it to a team the sender must be a member of that team; removing
	/// it from a team doesn't require membership of the current team.
	/// </remarks>
	/// <param name="transactionId">A valid transaction Id of an existing transaction.</param>
	/// <param name="teamId">The team to assign the transaction to,
	/// or null to make the transaction personal to the caller.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A Task.</returns>
	Task SetTransactionTeamAsync(
		string transactionId,
		Guid? teamId,
		CancellationToken cancellationToken = default);
}
