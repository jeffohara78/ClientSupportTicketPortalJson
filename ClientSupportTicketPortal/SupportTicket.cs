using System;
using System.Collections.Generic;

namespace ClientSupportTicketPortal
{
    public class SupportTicket
    {
        public int TicketId { get; set; }

        public int ClientId { get; set; }

        public string IssueTitle { get; set; }

        public string IssueDescription { get; set; }

        public string Category { get; set; }

        public string Priority { get; set; }

        public string Status { get; set; }

        public DateTime DateCreated { get; set; }

        public DateTime? DateClosed { get; set; }

        public List<TicketNote> Notes { get; set; }

        // Needed for JSON.
        public SupportTicket()
        {
            Notes = new List<TicketNote>();
        }

        public SupportTicket(int ticketId, int clientId, string issueTitle, string issueDescription, string category, string priority)
        {
            TicketId = ticketId;
            ClientId = clientId;
            IssueTitle = issueTitle;
            IssueDescription = issueDescription;
            Category = category;
            Priority = priority;
            Status = "Open";
            DateCreated = DateTime.Now;
            DateClosed = null;
            Notes = new List<TicketNote>();
        }

        public void AddNote(TicketNote note)
        {
            Notes.Add(note);
        }
    }
}