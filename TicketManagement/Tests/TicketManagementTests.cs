using TicketManagement.DTOs;
using TicketManagement.Enums;
using TicketManagement.Exceptions;
using TicketManagement.Services;
using Xunit;
namespace TicketManagement.Tests
{
    public class TicketServiceTests
    {
        private readonly TicketService _service = new();

        [Fact]
        public void Create_ValidInput_CreatesTicketWithOpenStatus()
        {
            var ticket = _service.Create(new CreateTicketRequest("Login problem", "I cannot log in"));

            Assert.Equal(TicketStatus.Open, ticket.Status);
        }

        [Fact]
        public void UpdateStatus_OpenToClosed_IsRejectedAndStatusStaysOpen()
        {
            var ticket = _service.Create(new CreateTicketRequest("Login problem", "I cannot log in"));

            Assert.Throws<InvalidTransitionException>(() =>
                _service.UpdateStatus(ticket.Id, new UpdateStatusRequest("Closed", "Valid resolution")));

            Assert.Equal(TicketStatus.Open, _service.GetById(ticket.Id).Status);
        }

        [Fact]
        public void UpdateStatus_CloseWithEmptyResolution_IsRejectedAndStatusStaysInProgress()
        {
            var ticket = _service.Create(new CreateTicketRequest("Login problem", "I cannot log in"));
            _service.UpdateStatus(ticket.Id, new UpdateStatusRequest("InProgress", null));

            Assert.Throws<ValidationException>(() =>
                _service.UpdateStatus(ticket.Id, new UpdateStatusRequest("Closed", "   ")));

            Assert.Equal(TicketStatus.InProgress, _service.GetById(ticket.Id).Status);
        }

        [Fact]
        public void FullFlow_OpenToInProgressToClosed_SavesResolution()
        {
            var ticket = _service.Create(new CreateTicketRequest("Login problem", "I cannot log in"));

            _service.UpdateStatus(ticket.Id, new UpdateStatusRequest("InProgress", null));
            _service.UpdateStatus(ticket.Id, new UpdateStatusRequest("Closed", "  Password was reset  "));

            var saved = _service.GetById(ticket.Id);
            Assert.Equal(TicketStatus.Closed, saved.Status);
            Assert.Equal("Password was reset", saved.Resolution);
        }
    }
}