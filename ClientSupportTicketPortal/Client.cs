namespace ClientSupportTicketPortal
{
    public class Client
    { 
        public int ClientId { get; set; }

        public string CompanyName { get; set; }

        public string ContactName { get; set; }

        public string ContactEmail { get; set; }

        public string ServicePlan { get; set; }

        // Needed for JSON
        public Client()
        { 
        }

        // Constructor
        public Client(int clientId, string companyName, string contactName, string contactEmail, string servicePlan)
        {
            ClientId = clientId;
            CompanyName = companyName;
            ContactName = contactName;
            ContactEmail = contactEmail;
            ServicePlan = servicePlan;
        }
    }
}
