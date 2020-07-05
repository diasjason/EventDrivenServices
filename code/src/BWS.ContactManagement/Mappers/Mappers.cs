using BWS.ContactManagement.Commands;
using BWS.ContactManagement.Events;
using BWS.ContactManagement.Model;
namespace BWS.ContactManagement.Mappers
{
    public static class Mappers
    {
        public static ContactRegistered MapToContactRegistered(this RegisterContact command) => new ContactRegistered
        (
            System.Guid.NewGuid(),
            command.ContactId,
            command.Name,
            command.EmailAddress
        );

        public static Contact MapToContact(this RegisterContact command) => new Contact
        {
            ContactId = command.ContactId,
            Name = command.Name,
            Address = command.Address,
            PostalCode = command.PostalCode,
            City = command.City,
            TelephoneNumber = command.TelephoneNumber,
            EmailAddress = command.EmailAddress
        };
    }
}