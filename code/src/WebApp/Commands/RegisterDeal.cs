using Pitstop.Infrastructure.Messaging;
using System;
using System.Collections.Generic;
using System.Text;

namespace WebApp.Commands
{
    public class RegisterDeal : Command
    {
        public readonly string Name;
        public readonly string CloseDate;
        public readonly string Amount;
        public readonly string ContactId;
        public readonly string PropertyId;

        public RegisterDeal(Guid messageId, string selectedPropertyId, string name, string closeDate, string amount, string selectedContactId) : 
            base(messageId)
        {
            PropertyId = selectedPropertyId;
            Name = name;
            CloseDate = closeDate;
            Amount = amount;
            ContactId = selectedContactId;
        }
    }
}
