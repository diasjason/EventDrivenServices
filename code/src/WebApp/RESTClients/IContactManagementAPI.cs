using Refit;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApp.Commands;
using WebApp.Models;

namespace WebApp.RESTClients
{
    public interface IContactManagementAPI
    {
        [Get("/Contacts")]
        Task<List<Contact>> GetContacts();

        [Get("/Contacts/{id}")]
        Task<Contact> GetContactById([AliasAs("id")] string ContactId);

        [Post("/Contacts")]
        Task RegisterContact(RegisterContact command);
    }
}
