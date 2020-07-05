using System;
using Infrastructure.Messaging;

namespace BWS.NotificationService.Events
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
