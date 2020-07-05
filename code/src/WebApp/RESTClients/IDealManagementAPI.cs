using Refit;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApp.Commands;
using WebApp.Models;

namespace WebApp.RESTClients
{
    public interface IDealManagementAPI
    {
        [Get("/Deals")]
        Task<List<Deal>> GetDeals();

        [Get("/Deals/{id}")]
        Task<Deal> GetDealById([AliasAs("id")] string id);

        [Post("/Deals")]
        Task RegisterDeal(RegisterDeal command);

        [Get("/refdata/contacts")]
        Task<List<Contact>> GetContacts();

        [Get("/refdata/contacts/{contactId}")]
        Task<Contact> GetContactById(string contactId);

        [Get("/refdata/properties")]
        Task<List<Property>> GetProperties();

        [Get("/refdata/property/{propertyId}")]
        Task<Property> GetPropertyById(string propertyId);
    }
}
