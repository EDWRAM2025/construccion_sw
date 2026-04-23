using ConstruSoftTicket.Application.DTOs;
using ConstruSoftTicket.Application.Interfaces;
using ConstruSoftTicket.Domain.Entities;

namespace ConstruSoftTicket.Application.Services;

public class TicketService : ITicketService
{
    private readonly List<Ticket> _tickets = new();
    private int _nextId = 1;

    public Ticket CreateTicket(CreateTicketDto dto)
    {
        var ticket = new Ticket
        {
            Id = _nextId++,
            Title = dto.Title,
            Description = dto.Description,
            Status = "Pendiente",
            CreatedAt = DateTime.UtcNow
        };

        _tickets.Add(ticket);
        return ticket;
    }

    public List<Ticket> GetAllTickets()
    {
        return _tickets;
    }

    public Ticket? GetTicketById(int id)
    {
        return _tickets.FirstOrDefault(t => t.Id == id);
    }
}
