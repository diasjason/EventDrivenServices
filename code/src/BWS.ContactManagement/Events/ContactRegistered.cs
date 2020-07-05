using System;
using System.Collections.Generic;
using System.Text;
using Infrastructure.Messaging;

namespace BWS.ContactManagement.Events
{
    public class ContactRegistered : Event
    {
        public readonly string ContactId;
        public readonly string Name;
        public readonly string EmailAddress;

        public ContactRegistered(Guid messageId, string contactId, string name, string emailAddress) : base(messageId)
        {
            ContactId = contactId;
            Name = name;
            EmailAddress = emailAddress;
        }
    }
}
