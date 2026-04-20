namespace EventManagementSystem.Models
{
    public class Registration
    {

        public int id { get; set; }
        public string? Name { get; set; }

        public string? Surname { get; set; }

        public string? Email { get; set; }

        public int EventId { get; set; }

        public Event? Event { get; set; }

    }
}