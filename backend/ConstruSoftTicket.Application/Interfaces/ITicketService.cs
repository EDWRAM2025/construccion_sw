using ConstruSoftTicket.Application.DTOs;
using ConstruSoftTicket.Domain.Entities;

namespace ConstruSoftTicket.Application.Interfaces;

public interface ITicketService
{
    Ticket CreateTicket(CreateTicketDto dto);
    List<Ticket> GetAllTickets();
    Ticket? GetTicketById(int id);
}
