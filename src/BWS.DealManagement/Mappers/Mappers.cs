using System;
using BWS.DealManagement.Commands;
using BWS.DealManagement.DTO;
using BWS.DealManagement.Event;
using BWS.DealManagement.Model;

namespace BWS.DealManagement.Mappers
{
    public static class Mappers
    {
        //public static RegisterDeal MapToDealRegistered(this Deal command) => new RegisterDeal
        //(
        //    System.Guid.NewGuid(),
        //    command.DealId,
        //    command.Name,
        //    command.CloseDate,
        //    command.Contact,
        //    command.Property,
        //    command.Amount,
        //    command.Status
        //);

        public static Deal MapToDeal(this RegisterDeal command) => new Deal
        {
            DealId = Guid.NewGuid().ToString(),
            Name = command.Name,
            CloseDate = DateTime.Now,
            Amount = command.Amount,
            Status = command.Status,
            ContactId = command.ContactId,
            PropertyId = command.PropertyId
        };

        public static DealCreated MapToDealCreated(this RegisterDeal command) => new DealCreated
        (
            command.ContactId
        );

        public static PropertyDTO MapToDTO(this Property source) =>
            new PropertyDTO
            {
                PropertyId = source.PropertyId,
                Name = source.Name,
                BldgSize = source.BldgSize
            };

        public static ContactDTO MapToDTO(this Contact source) =>
            new ContactDTO
            {
                ContactId = source.ContactId,
                Name = source.Name,
                Email = source.Email
            };
    }
}