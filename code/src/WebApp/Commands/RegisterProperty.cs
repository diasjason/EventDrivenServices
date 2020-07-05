using Pitstop.Infrastructure.Messaging;
using System;
using System.Collections.Generic;
using System.Text;

namespace WebApp.Commands
{
    public class RegisterProperty : Command
    {
        public readonly string PropertyId;
        public readonly string Name;
        public readonly string Address;
        public readonly string PostalCode;
        public readonly string Status;
        public readonly string BldgSize;


      

        public RegisterProperty(Guid messageId, string propertyId, string name, string address, string postalCode,
            string status, string bldgSize) : base(messageId)
        {
            PropertyId = propertyId;
            Name = name;
            Address = address;
            PostalCode = postalCode;
            Status = status;
            BldgSize = bldgSize;
        }
    }
}
