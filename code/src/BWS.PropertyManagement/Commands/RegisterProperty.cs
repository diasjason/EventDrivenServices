using System;
using Infrastructure.Messaging;

namespace BWS.PropertyManagement.Commands
{
    public class RegisterProperty : Command
    {
        public readonly string PropertyId;
        public readonly string Name;
        public readonly string Address;
        public readonly string PostalCode;
        public readonly string City;
        public readonly string BldgSize;
        public readonly string Status;
        

        public RegisterProperty(Guid messageId, string propertyId, string name, string address, string postalCode, string city, 
            string bldgSize, string status) : base(messageId)
        {
            PropertyId = propertyId;
            Name = name;
            Address = address;
            PostalCode = postalCode;
            City = city;
            BldgSize = bldgSize;
            Status = status;
        }
    }
}
