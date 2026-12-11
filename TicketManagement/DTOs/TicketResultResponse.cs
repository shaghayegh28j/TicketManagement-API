namespace TicketManagement.DTOs
{
    public record TicketResponse(Guid Id, string Title, string Description, string Status, string? Resolution);
}
