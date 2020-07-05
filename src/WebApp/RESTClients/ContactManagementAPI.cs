using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Refit;
using WebApp.Commands;
using System.Net;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System;
using WebApp.Models;

namespace WebApp.RESTClients
{
    public class ContactManagementAPI : IContactManagementAPI
    {
        private IContactManagementAPI _restClient;

        public  ContactManagementAPI(IConfiguration config, HttpClient httpClient)
        {
            string apiHostAndPort = config.GetSection("APIServiceLocations").GetValue<string>("ContactManagementAPI");
            httpClient.BaseAddress = new Uri($"http://{apiHostAndPort}/api");
            _restClient = RestService.For<IContactManagementAPI>(httpClient);
        }

        public async Task<List<Contact>> GetContacts()
        {
            return await _restClient.GetContacts();
        }

        public async Task<Contact> GetContactById([AliasAs("id")] string ContactId)
        {
            try
            {
                return await _restClient.GetContactById(ContactId);
            }
            catch (ApiException ex)
            {
                if (ex.StatusCode == HttpStatusCode.NotFound)
                {
                    return null;
                }
                else
                {
                    throw;
                }
            }
        }

        public async Task RegisterContact(RegisterContact command)
        {
            await _restClient.RegisterContact(command);
        }
    }
}
