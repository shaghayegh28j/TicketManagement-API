using TicketManagement.Enums;
using TicketManagement.Exceptions;

namespace TicketManagement.Models
{
    public class Ticket
    {
        public string Title { get; private set; }
        public string Description { get; private set; }
        public TicketStatus Status { get; private set; }
        public Guid Id { get; private set; }
        public string? Resolution { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? ClosedAt { get; private set; }

        private Ticket(string title, string description)
        {
            Id = Guid.NewGuid();
            Title = title;
            Description = description;
            Status = TicketStatus.Open;
            CreatedAt = DateTime.UtcNow;
        }

        public static Ticket Creator(string? title, string? description)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ValidationException("عنوان نمی‌تواند خالی باشد.");
            }
            if (string.IsNullOrWhiteSpace(description))
            {
                throw new ValidationException("توضیحات نمی‌تواند خالی باشد.");
            }


            title = title.Trim();
            description = description.Trim();

            if (title.Length < 3 || title.Length > 100)
            {
                throw new ValidationException("طول عنوان باید بین 3 تا 100 کاراکتر باشد.");
            }
            if (description.Length < 1 || description.Length > 1000)
            {
                throw new ValidationException("طول توضیحات باید بین 1 تا 1000 کاراکتر باشد.");
            }

            return new Ticket(title, description);
        }

        public void Starting()
        {
            if (Status != TicketStatus.Open)
            {
                throw new InvalidTransitionException("فقط تیکت Open را می‌توان شروع کرد.");
            }

            Status = TicketStatus.InProgress;
        }

        public void Closing(string? resolution)
        {
            if (Status != TicketStatus.InProgress)
            {
                throw new InvalidTransitionException("فقط تیکت InProgress را می‌توان بست.");
            }
            if (string.IsNullOrWhiteSpace(resolution))
            {
                throw new ValidationException("راه‌حل نمی‌تواند خالی باشد.");
            }

            Resolution = resolution.Trim();
            ClosedAt = DateTime.UtcNow;
            Status = TicketStatus.Closed;
        }
    }
}