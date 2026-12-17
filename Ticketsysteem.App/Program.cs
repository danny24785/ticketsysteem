Ticket ticket1 = new Ticket("Ticket 1", "Description of ticket 1.", Priority.High, DateTimeOffset.UtcNow);
Ticket ticket2 = new Ticket("Ticket 2", "Description of ticket 2.", Priority.Normal, DateTimeOffset.UtcNow);
Ticket ticket3 = new Ticket("Ticket 3", "Description of ticket 3.", Priority.Low, DateTimeOffset.UtcNow);
ticket1.Start();

Ticket[] tickets = { ticket1, ticket2, ticket3 };

foreach (Ticket ticket in tickets)
{
    ticket.PrintTicket();
}