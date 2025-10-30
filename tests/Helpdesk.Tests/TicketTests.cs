using Helpdesk.Models;
using Xunit;

namespace Helpdesk.Tests
{
    public class TicketTests
    {
        [Fact]
        public void NewTicket_Defaults()
        {
            var t = new Ticket { Title = "Example" };
            Assert.Equal(TicketStatus.New, t.Status);
            Assert.Equal(TicketPriority.Medium, t.Priority);
            Assert.True(t.CreatedAt <= System.DateTime.UtcNow);
        }
    }
}
