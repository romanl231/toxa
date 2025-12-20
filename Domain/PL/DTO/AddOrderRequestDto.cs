namespace WebApplication1.DTO;

public sealed record AddOrderRequestDto(
    string ClientId,
    string SeatId
);

