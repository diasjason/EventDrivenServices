using System;
using BWS.DealManagement.Model;
using Infrastructure.Messaging;

namespace BWS.DealManagement.Commands
{
    public class RegisterDeal : Command
    {
        public readonly string DealId;
        public string CloseDate { get; set; }
        public string Name { get; set; }
        public string ContactId { get; set; }
        public string PropertyId { get; set; }
        public string Amount { get; set; }
        public string Status { get; set; }

        public RegisterDeal(Guid messageId, string dealId, string name, string closeDate,
            string contactId, string propertyId,
            string amount, string status): base(messageId)
        {
            DealId = dealId;
            Name = name;
            CloseDate = DateTime.Now.ToString();
            ContactId = contactId;
            PropertyId = propertyId;
            Amount = amount;
            Status = status;
        }
    }
}
