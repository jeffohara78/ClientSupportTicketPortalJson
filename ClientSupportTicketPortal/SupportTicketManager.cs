using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace ClientSupportTicketPortal
{
    public class SupportTicketManager
    {
        private List<Client> clients = new List<Client>();

        private List<SupportTicket> tickets = new List<SupportTicket>();

        private int nextClientId = 1001;

        private int nextTicketId = 5001;

        private string clientFilePath = "clients.json";

        private string ticketFilePath = "supportTickets.json";

        public SupportTicketManager()
        {
            LoadDataFromFiles();
        }

        public void AddClient()
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("             ADD CLIENT");
            Console.WriteLine("======================================");
            Console.WriteLine("Add a business client that receives software, IT,");
            Console.WriteLine("or cybersecurity support services.");
            Console.WriteLine();

            Console.Write("Company name, such as Desert Valley Dental: ");
            string companyName = Console.ReadLine();

            Console.Write("Primary contact name, such as Sarah Miller: ");
            string contactName = Console.ReadLine();

            Console.Write("Contact email, such as sarah@company.com: ");
            string contactEmail = Console.ReadLine();

            string servicePlan = GetServicePlanFromUser();

            Client client = new Client(nextClientId, companyName, contactName, contactEmail, servicePlan);

            clients.Add(client);

            SaveDataToFiles();

            Console.WriteLine($"\nClient added successfully. Client ID: {nextClientId}");

            nextClientId++;
        }

        public void ViewClients()
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("             CLIENT LIST");
            Console.WriteLine("======================================");

            if (clients.Count == 0)
            {
                Console.WriteLine("No clients have been added yet.");
                return;
            }

            foreach (Client client in clients)
            {
                Console.WriteLine($"\nClient ID: {client.ClientId}");
                Console.WriteLine($"Company: {client.CompanyName}");
                Console.WriteLine($"Contact: {client.ContactName}");
                Console.WriteLine($"Email: {client.ContactEmail}");
                Console.WriteLine($"Service Plan: {client.ServicePlan}");
            }
        }

        public void CreateTicket()
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("          CREATE SUPPORT TICKET");
            Console.WriteLine("======================================");

            if (clients.Count == 0)
            {
                Console.WriteLine("You must add a client before creating a support ticket.");
                return;
            }

            DisplayClientSummary();

            Console.Write("\nEnter the Client ID for this ticket: ");
            string input = Console.ReadLine().Trim();

            bool isValidNumber = int.TryParse(input, out int clientId);

            if (!isValidNumber)
            {
                Console.WriteLine("Invalid input. Please enter a numeric Client ID.");
                return;
            }

            Client selectedClient = clients.Find(client => client.ClientId == clientId);

            if (selectedClient == null)
            {
                Console.WriteLine("No client with that ID was found.");
                return;
            }

            Console.WriteLine("\nDescribe the support issue clearly enough that a technician");
            Console.WriteLine("could understand what problem needs to be investigated.");
            Console.WriteLine();
            Console.WriteLine("Examples:");
            Console.WriteLine("- User cannot access company email");
            Console.WriteLine("- Website contact form stopped working");
            Console.WriteLine("- Workstation is showing malware alerts");
            Console.WriteLine("- Database report is returning incorrect totals");
            Console.WriteLine();

            Console.Write("Issue title: ");
            string issueTitle = Console.ReadLine();

            Console.Write("Issue description: ");
            string issueDescription = Console.ReadLine();

            string category = GetCategoryFromUser();

            string priority = GetPriorityFromUser();

            SupportTicket ticket = new SupportTicket(
                nextTicketId,
                clientId,
                issueTitle,
                issueDescription,
                category,
                priority
            );

            tickets.Add(ticket);

            SaveDataToFiles();

            Console.WriteLine("\nSupport ticket created successfully.");
            Console.WriteLine($"Ticket ID: {nextTicketId}");
            Console.WriteLine($"Client: {selectedClient.CompanyName}");
            Console.WriteLine($"Priority: {priority}");

            nextTicketId++;
        }

        public void ViewAllTickets()
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("          ALL SUPPORT TICKETS");
            Console.WriteLine("======================================");

            if (tickets.Count == 0)
            {
                Console.WriteLine("No tickets have been created yet.");
                return;
            }

            foreach (SupportTicket ticket in tickets)
            {
                DisplayTicket(ticket);
            }
        }

        public void ViewOpenTickets()
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("           OPEN TICKETS");
            Console.WriteLine("======================================");

            bool found = false;

            foreach (SupportTicket ticket in tickets)
            {
                if (ticket.Status != "Closed")
                {
                    DisplayTicket(ticket);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No open tickets found.");
            }
        }

        public void UpdateTicketStatus()
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("        UPDATE TICKET STATUS");
            Console.WriteLine("======================================");

            if (tickets.Count == 0)
            {
                Console.WriteLine("No tickets are available.");
                return;
            }

            DisplayTicketSummary();

            Console.Write("\nEnter the Ticket ID to update: ");
            string input = Console.ReadLine().Trim();

            bool isValidNumber = int.TryParse(input, out int ticketId);

            if (!isValidNumber)
            {
                Console.WriteLine("Invalid input. Please enter a numeric Ticket ID.");
                return;
            }

            SupportTicket ticket = tickets.Find(item => item.TicketId == ticketId);

            if (ticket == null)
            {
                Console.WriteLine("No ticket with that ID was found.");
                return;
            }

            Console.WriteLine("\nChoose new status:");
            Console.WriteLine("1. Open");
            Console.WriteLine("2. In Progress");
            Console.WriteLine("3. Waiting on Client");
            Console.WriteLine("4. Resolved");
            Console.WriteLine("5. Closed");
            Console.Write("Choose option 1 through 5: ");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                ticket.Status = "Open";
                ticket.DateClosed = null;
            }
            else if (choice == "2")
            {
                ticket.Status = "In Progress";
                ticket.DateClosed = null;
            }
            else if (choice == "3")
            {
                ticket.Status = "Waiting on Client";
                ticket.DateClosed = null;
            }
            else if (choice == "4")
            {
                ticket.Status = "Resolved";
                ticket.DateClosed = null;
            }
            else if (choice == "5")
            {
                ticket.Status = "Closed";
                ticket.DateClosed = DateTime.Now;
            }
            else
            {
                Console.WriteLine("Invalid status option. No changes were made.");
                return;
            }

            SaveDataToFiles();

            Console.WriteLine($"Ticket {ticket.TicketId} status updated to {ticket.Status}.");
        }

        public void AddTicketNote()
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("           ADD TICKET NOTE");
            Console.WriteLine("======================================");

            if (tickets.Count == 0)
            {
                Console.WriteLine("No tickets are available.");
                return;
            }

            DisplayTicketSummary();

            Console.Write("\nEnter the Ticket ID to add a note to: ");
            string input = Console.ReadLine().Trim();

            bool isValidNumber = int.TryParse(input, out int ticketId);

            if (!isValidNumber)
            {
                Console.WriteLine("Invalid input. Please enter a numeric Ticket ID.");
                return;
            }

            SupportTicket ticket = tickets.Find(item => item.TicketId == ticketId);

            if (ticket == null)
            {
                Console.WriteLine("No ticket with that ID was found.");
                return;
            }

            if (ticket.Notes == null)
            {
                ticket.Notes = new List<TicketNote>();
            }

            Console.WriteLine("\nEnter a clear technician note.");
            Console.WriteLine("Example: Reset user password and verified email login.");
            Console.Write("Note: ");

            string noteText = Console.ReadLine();

            TicketNote note = new TicketNote(noteText);

            ticket.AddNote(note);

            SaveDataToFiles();

            Console.WriteLine("Ticket note added successfully.");
        }

        public void ViewTicketNotes()
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("           TICKET NOTES");
            Console.WriteLine("======================================");

            if (tickets.Count == 0)
            {
                Console.WriteLine("No tickets are available.");
                return;
            }

            DisplayTicketSummary();

            Console.Write("\nEnter the Ticket ID to view notes: ");
            string input = Console.ReadLine().Trim();

            bool isValidNumber = int.TryParse(input, out int ticketId);

            if (!isValidNumber)
            {
                Console.WriteLine("Invalid input. Please enter a numeric Ticket ID.");
                return;
            }

            SupportTicket ticket = tickets.Find(item => item.TicketId == ticketId);

            if (ticket == null)
            {
                Console.WriteLine("No ticket with that ID was found.");
                return;
            }

            Console.WriteLine($"\nTicket: {ticket.IssueTitle}");

            if (ticket.Notes == null || ticket.Notes.Count == 0)
            {
                Console.WriteLine("No notes have been added to this ticket yet.");
                return;
            }

            foreach (TicketNote note in ticket.Notes)
            {
                Console.WriteLine($"\n[{note.DateAdded}]");
                Console.WriteLine(note.NoteText);
            }
        }

        public void ViewSupportDashboard()
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("          SUPPORT DASHBOARD");
            Console.WriteLine("======================================");

            int openCount = 0;
            int inProgressCount = 0;
            int waitingCount = 0;
            int resolvedCount = 0;
            int closedCount = 0;

            foreach (SupportTicket ticket in tickets)
            {
                if (ticket.Status == "Open")
                {
                    openCount++;
                }
                else if (ticket.Status == "In Progress")
                {
                    inProgressCount++;
                }
                else if (ticket.Status == "Waiting on Client")
                {
                    waitingCount++;
                }
                else if (ticket.Status == "Resolved")
                {
                    resolvedCount++;
                }
                else if (ticket.Status == "Closed")
                {
                    closedCount++;
                }
            }

            Console.WriteLine($"Clients in System: {clients.Count}");
            Console.WriteLine($"Total Tickets: {tickets.Count}");
            Console.WriteLine($"Open: {openCount}");
            Console.WriteLine($"In Progress: {inProgressCount}");
            Console.WriteLine($"Waiting on Client: {waitingCount}");
            Console.WriteLine($"Resolved: {resolvedCount}");
            Console.WriteLine($"Closed: {closedCount}");
        }

        private string GetServicePlanFromUser()
        {
            while (true)
            {
                Console.WriteLine("\nChoose service plan:");
                Console.WriteLine("1. Basic Support");
                Console.WriteLine("2. Managed IT");
                Console.WriteLine("3. Software Support");
                Console.WriteLine("4. Cybersecurity Monitoring");
                Console.WriteLine("5. Custom");
                Console.Write("Choose option 1 through 5: ");

                string choice = Console.ReadLine();

                if (choice == "1") return "Basic Support";
                if (choice == "2") return "Managed IT";
                if (choice == "3") return "Software Support";
                if (choice == "4") return "Cybersecurity Monitoring";
                if (choice == "5") return "Custom";

                Console.WriteLine("Invalid option. Please choose 1 through 5.");
            }
        }

        private string GetCategoryFromUser()
        {
            while (true)
            {
                Console.WriteLine("\nChoose ticket category:");
                Console.WriteLine("1. Software Issue");
                Console.WriteLine("2. Hardware Issue");
                Console.WriteLine("3. Network Issue");
                Console.WriteLine("4. Security Issue");
                Console.WriteLine("5. Account / Access Issue");
                Console.WriteLine("6. Other");
                Console.Write("Choose option 1 through 6: ");

                string choice = Console.ReadLine();

                if (choice == "1") return "Software Issue";
                if (choice == "2") return "Hardware Issue";
                if (choice == "3") return "Network Issue";
                if (choice == "4") return "Security Issue";
                if (choice == "5") return "Account / Access Issue";
                if (choice == "6") return "Other";

                Console.WriteLine("Invalid option. Please choose 1 through 6.");
            }
        }

        private string GetPriorityFromUser()
        {
            while (true)
            {
                Console.WriteLine("\nChoose ticket priority:");
                Console.WriteLine("1. Low - Minor issue, no major work interruption");
                Console.WriteLine("2. Medium - Noticeable issue, but workaround exists");
                Console.WriteLine("3. High - Major issue affecting important work");
                Console.WriteLine("4. Critical - Severe outage, security risk, or business stoppage");
                Console.Write("Choose option 1 through 4: ");

                string choice = Console.ReadLine();

                if (choice == "1") return "Low";
                if (choice == "2") return "Medium";
                if (choice == "3") return "High";
                if (choice == "4") return "Critical";

                Console.WriteLine("Invalid option. Please choose 1 through 4.");
            }
        }

        private void DisplayClientSummary()
        {
            Console.WriteLine("\n--- Current Clients ---");

            foreach (Client client in clients)
            {
                Console.WriteLine($"ID: {client.ClientId} | {client.CompanyName} | Plan: {client.ServicePlan}");
            }
        }

        private void DisplayTicketSummary()
        {
            Console.WriteLine("\n--- Current Tickets ---");

            foreach (SupportTicket ticket in tickets)
            {
                Console.WriteLine($"Ticket ID: {ticket.TicketId} | {ticket.IssueTitle} | Priority: {ticket.Priority} | Status: {ticket.Status}");
            }
        }

        private void DisplayTicket(SupportTicket ticket)
        {
            Client client = clients.Find(c => c.ClientId == ticket.ClientId);

            string clientName = client == null ? "Unknown Client" : client.CompanyName;

            int noteCount = ticket.Notes == null ? 0 : ticket.Notes.Count;

            Console.WriteLine("\n------------------------------");
            Console.WriteLine($"Ticket ID: {ticket.TicketId}");
            Console.WriteLine($"Client: {clientName}");
            Console.WriteLine($"Issue: {ticket.IssueTitle}");
            Console.WriteLine($"Description: {ticket.IssueDescription}");
            Console.WriteLine($"Category: {ticket.Category}");
            Console.WriteLine($"Priority: {ticket.Priority}");
            Console.WriteLine($"Status: {ticket.Status}");
            Console.WriteLine($"Date Created: {ticket.DateCreated}");
            Console.WriteLine($"Notes: {noteCount}");

            if (ticket.DateClosed.HasValue)
            {
                Console.WriteLine($"Date Closed: {ticket.DateClosed.Value}");
            }
        }

        private void SaveDataToFiles()
        {
            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string clientJson = JsonSerializer.Serialize(clients, options);

            string ticketJson = JsonSerializer.Serialize(tickets, options);

            File.WriteAllText(clientFilePath, clientJson);

            File.WriteAllText(ticketFilePath, ticketJson);
        }

        private void LoadDataFromFiles()
        {
            if (File.Exists(clientFilePath))
            {
                string clientJson = File.ReadAllText(clientFilePath);

                if (!string.IsNullOrWhiteSpace(clientJson))
                {
                    clients = JsonSerializer.Deserialize<List<Client>>(clientJson);

                    if (clients == null)
                    {
                        clients = new List<Client>();
                    }
                }
            }

            if (File.Exists(ticketFilePath))
            {
                string ticketJson = File.ReadAllText(ticketFilePath);

                if (!string.IsNullOrWhiteSpace(ticketJson))
                {
                    tickets = JsonSerializer.Deserialize<List<SupportTicket>>(ticketJson);

                    if (tickets == null)
                    {
                        tickets = new List<SupportTicket>();
                    }
                }
            }

            foreach (Client client in clients)
            {
                if (client.ClientId >= nextClientId)
                {
                    nextClientId = client.ClientId + 1;
                }
            }

            foreach (SupportTicket ticket in tickets)
            {
                if (ticket.TicketId >= nextTicketId)
                {
                    nextTicketId = ticket.TicketId + 1;
                }

                if (ticket.Notes == null)
                {
                    ticket.Notes = new List<TicketNote>();
                }
            }
        }
    }
}