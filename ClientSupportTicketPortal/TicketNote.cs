using System;

namespace ClientSupportTicketPortal
{
    public class TicketNote
    { 
        public string NoteText { get; set; }

        public DateTime DateAdded { get; set; }

        // Needed for JSON
        public TicketNote()
        {
        }

        // Constructor
        public TicketNote(string noteText)
        { 
            NoteText = noteText;
            DateAdded = DateTime.Now;
        }
    }
}