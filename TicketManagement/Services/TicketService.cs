using TicketManagement.DTOs;
using TicketManagement.Enums;
using TicketManagement.Exceptions;
using TicketManagement.Models;

namespace TicketManagement.Services
{
    public class TicketService:ITicketService
    {
        private readonly Dictionary<Guid, Ticket> _tickets = new();
        public Ticket Create(CreateTicketRequest request)
        {
            var ticket = Ticket.Creator(request.Title, request.Description);

            _tickets.Add(ticket.Id, ticket);

            return ticket;
        }
        public  Ticket GetById(Guid id)
        {
            if (_tickets.TryGetValue(id,out var ticket))
            {
                return ticket;
            }

            else
            {
                throw new TicketNotFoundException(id);
            }

        }
        public Ticket UpdateStatus(Guid id, UpdateStatusRequest request)
        {
            var ticket = GetById(id);

            if (string.IsNullOrWhiteSpace(request.Status)
                || !Enum.TryParse<TicketStatus>(request.Status.Trim(), ignoreCase: true, out var newStatus)
                || !Enum.IsDefined(newStatus))
            {
                throw new ValidationException("وضعیت نامعتبر است.");
            }

            switch (newStatus)
            {
                case TicketStatus.InProgress:
                    ticket.Starting();
                    break;
                case TicketStatus.Closed:
                    ticket.Closing(request.Resolution);
                    break;
                default:
                    throw new InvalidTransitionException("این وضعیت مجاز نمیباشد.");
            }

            return ticket;
        }
    }
}
