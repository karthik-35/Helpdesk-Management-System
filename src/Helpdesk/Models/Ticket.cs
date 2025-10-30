using System;
using System.ComponentModel.DataAnnotations;

namespace Helpdesk.Models
{
    public enum TicketStatus { New, InProgress, Resolved, Closed }
    public enum TicketPriority { Low, Medium, High, Critical }

    public class Ticket
    {
        public int Id { get; set; }

        [Required, MaxLength(140)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(4000)]
        public string? Description { get; set; }

        public TicketStatus Status { get; set; } = TicketStatus.New;

        public TicketPriority Priority { get; set; } = TicketPriority.Medium;

        [MaxLength(80)]
        public string? AssignedTo { get; set; }

        [MaxLength(200)]
        public string? Tags { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
