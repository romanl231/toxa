using AL.Commands;

using WebApplication1.DTO;

namespace WebApplication1.Mapping;

public static class OrderApiMappers
{
    public static AddOrderCommand? ToCommand(this AddOrderRequestDto dto)
    {
        if (Guid.TryParse(dto.ClientId, out var clientId) && Guid.TryParse(dto.SeatId, out var seatId))
            return new(ClientId: clientId, CreatedAt: DateTime.UtcNow, SeatId: seatId);

        return null;
    }
}
