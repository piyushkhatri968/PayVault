using PayVault.Application.Dtos.Transfers;

namespace PayVault.Application.Interfaces;

public interface ITransferService
{
    Task<TransferResultDto> TransferAsync(Guid senderUserId, TransferRequestDto request);
}