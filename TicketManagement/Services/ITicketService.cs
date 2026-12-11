using TicketManagement.DTOs;
using TicketManagement.Models;

namespace TicketManagement.Services
{
    public interface ITicketService
    {
        Ticket Create(CreateTicketRequest request);
        Ticket GetById(Guid id);
        Ticket UpdateStatus(Guid id, UpdateStatusRequest request);
    }
}