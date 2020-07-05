using Refit;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApp.Commands;
using WebApp.Models;

namespace WebApp.RESTClients
{
    public interface IPropertyManagementAPI
    {
        [Get("/Property")]
        Task<List<Property>> GetProperty();

        [Get("/Property/{id}")]
        Task<Property> GetPropertyById([AliasAs("id")] string PropertyId);

        [Post("/Property")]
        Task RegisterProperty(RegisterProperty command);
    }
}
