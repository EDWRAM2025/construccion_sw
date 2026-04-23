using ConstruSoftTicket.Application.DTOs;
using ConstruSoftTicket.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ConstruSoftTicket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public TicketController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    [HttpPost]
    public IActionResult Create([FromBody] CreateTicketDto dto)
    {
        var ticket = _ticketService.CreateTicket(dto);
        return CreatedAtAction(nameof(GetById), new { id = ticket.Id }, ticket);
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var tickets = _ticketService.GetAllTickets();
        return Ok(tickets);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var ticket = _ticketService.GetTicketById(id);
        if (ticket == null) return NotFound();
        return Ok(ticket);
    }
}
