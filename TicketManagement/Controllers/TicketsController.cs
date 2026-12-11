using Microsoft.AspNetCore.Mvc;
using TicketManagement.DTOs;
using TicketManagement.Models;
using TicketManagement.Services;

namespace TicketManagement.Controllers
{
    [ApiController]
    [Route("tickets")]
    public class TicketsController : ControllerBase
    {
        private readonly ITicketService _ticketService;

        public TicketsController(ITicketService ticketService)
        {
            _ticketService = ticketService;
        }

        [HttpPost]
        public IActionResult Create(CreateTicketRequest request)
        {
            var ticket = _ticketService.Create(request);
            return CreatedAtAction(nameof(GetById), new { id = ticket.Id }, ToResponse(ticket));
        }

        [HttpGet("{id:guid}")]
        public IActionResult GetById(Guid id)
        {
            var ticket = _ticketService.GetById(id);
            return Ok(ToResponse(ticket));
        }

        [HttpPatch("{id:guid}/status")]
        public IActionResult UpdateStatus(Guid id, UpdateStatusRequest request)
        {
            var ticket = _ticketService.UpdateStatus(id, request);
            return Ok(ToResponse(ticket));
        }

        private static TicketResponse ToResponse(Ticket ticket)
        {
            return new TicketResponse(
                ticket.Id,
                ticket.Title,
                ticket.Description,
                ticket.Status.ToString(),
                ticket.Resolution);
        }
    }
}