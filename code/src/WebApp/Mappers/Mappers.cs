using System;
using WebApp.Commands;
using WebApp.ViewModels;

namespace Pitstop.WebApp.Mappers
{
    public static class Mappers
    {
        public static RegisterContact MapToRegisterContact(this ContactManagementNewViewModel source) => new RegisterContact
        (
            Guid.NewGuid(),
            Guid.NewGuid().ToString("N"),
            source.Contact.Name,
            source.Contact.Address,
            source.Contact.PostalCode,
            source.Contact.City,
            source.Contact.TelephoneNumber,
            source.Contact.EmailAddress
        );  
        public static RegisterProperty MapToRegisterProperty(this PropertyManagementNewViewModel source) => new RegisterProperty
        (
            Guid.NewGuid(),
            Guid.NewGuid().ToString("N"),
            source.Property.Name,
            source.Property.Address,
            source.Property.PostalCode,
            source.Property.Status,
            source.Property.BldgSize
        );

        public static RegisterDeal MapToRegisterDeal (this DealManagementNewViewModel source) => new RegisterDeal(
            Guid.NewGuid(),
            source.SelectedPropertyId,
            source.Deal.Name,
            source.Deal.CloseDate,
            source.Deal.Amount,
            source.SelectedContactId
        );
    }
}