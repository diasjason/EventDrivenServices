using BWS.PropertyManagement.Commands;
using BWS.PropertyManagement.Events;
using BWS.PropertyManagement.Model;

namespace BWS.PropertyManagement.Mappers
{
    public static class Mappers
    {
        public static PropertyRegistered MapToPropertyRegistered(this RegisterProperty command) => new PropertyRegistered
        (
            System.Guid.NewGuid(),
            command.PropertyId,
            command.Name,
            command.Status
        );

        public static Property MapToProperty(this RegisterProperty command) => new Property
        {
            PropertyId = command.PropertyId,
            Name = command.Name,
            Address = command.Address,
            PostalCode = command.PostalCode,
            City = command.City,
            BldgSize = command.BldgSize,
            Status = command.Status
        };
    }
}