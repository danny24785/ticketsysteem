public class Ticket
{
    public Ticket(string title, string description, Priority priority, DateTimeOffset createdAt)
    {
        Id = Guid.NewGuid();
        Title = title;
        Description = description;
        Priority = priority;
        CreatedAt = createdAt;
    }

    public string Title { get; }
    public string Description { get; }
    public Priority Priority { get; }
    public Guid Id { get; }
    public DateTimeOffset CreatedAt { get; }
    public TicketStatus Status { get; private set; } = TicketStatus.Open;
    public string? Assignee { get; private set; }

    public void Start() => Status = TicketStatus.InProgress;

    public void Resolve() => Status = TicketStatus.Resolved;

    public void Close() => Status = TicketStatus.Closed;

    public void PrintTicket()
    {
        Console.WriteLine($"Titel: {Title}, Status: {Status}, Priority: {Priority}");
    }
}