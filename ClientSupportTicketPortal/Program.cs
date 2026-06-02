/* Jeff O'Hara
 * 6/2/2026
 * 
 * The Client Support Ticket Portal allows a technology services company to manage clients, create and track support tickets, document technician notes, 
 * and monitor ticket progress through the support lifecycle. It supports software, hardware, network, security, and account-related issues, 
 * includes dashboard reporting and status tracking, and uses JSON persistence so client and ticket records are saved between program sessions.
 */

using System;

namespace ClientSupportTicketPortal
{
    class Program
    {
        static void Main(string[] args)
        {
            SupportTicketManager manager = new SupportTicketManager();

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n==========================================");
                Console.WriteLine("       CLIENT SUPPORT TICKET PORTAL");
                Console.WriteLine("==========================================");
                Console.WriteLine("Manage client support requests for software,");
                Console.WriteLine("IT, cybersecurity, and account access issues.");
                Console.WriteLine();
                Console.WriteLine("1. Add client");
                Console.WriteLine("2. View clients");
                Console.WriteLine("3. Create support ticket");
                Console.WriteLine("4. View all tickets");
                Console.WriteLine("5. View open tickets");
                Console.WriteLine("6. Update ticket status");
                Console.WriteLine("7. Add ticket note");
                Console.WriteLine("8. View ticket notes");
                Console.WriteLine("9. View support dashboard");
                Console.WriteLine("10. Exit");
                Console.Write("\nChoose an option 1 through 10: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    manager.AddClient();
                }
                else if (choice == "2")
                {
                    manager.ViewClients();
                }
                else if (choice == "3")
                {
                    manager.CreateTicket();
                }
                else if (choice == "4")
                {
                    manager.ViewAllTickets();
                }
                else if (choice == "5")
                {
                    manager.ViewOpenTickets();
                }
                else if (choice == "6")
                {
                    manager.UpdateTicketStatus();
                }
                else if (choice == "7")
                {
                    manager.AddTicketNote();
                }
                else if (choice == "8")
                {
                    manager.ViewTicketNotes();
                }
                else if (choice == "9")
                {
                    manager.ViewSupportDashboard();
                }
                else if (choice == "10")
                {
                    running = false;
                    Console.WriteLine("Exiting Client Support Ticket Portal.");
                }
                else
                {
                    Console.WriteLine("Invalid option. Please choose 1 through 10.");
                }
            }
        }
    }
}