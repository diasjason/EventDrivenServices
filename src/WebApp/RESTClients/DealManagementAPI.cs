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
    public class DealManagementAPI : IDealManagementAPI
    {
        private IDealManagementAPI _restClient;

        public  DealManagementAPI(IConfiguration config, HttpClient httpClient)
        {
            string apiHostAndPort = config.GetSection("APIServiceLocations").GetValue<string>("DealManagementAPI");
            httpClient.BaseAddress = new Uri($"http://{apiHostAndPort}/api");
            _restClient = RestService.For<IDealManagementAPI>(httpClient);
        }

        public async Task<List<Deal>> GetDeals()
        {
            return await _restClient.GetDeals();
        }
        public async Task<Deal> GetDealById([AliasAs("id")] string dealId)
        {
            try
            {
                return await _restClient.GetDealById(dealId);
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

        public async Task RegisterDeal(RegisterDeal command)
        {
            await _restClient.RegisterDeal(command);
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

        public async Task<List<Property>> GetProperties()
        {
            return await _restClient.GetProperties();
        }

        public async Task<Property> GetPropertyById([AliasAs("id")] string PropertyId)
        {
            try
            {
                return await _restClient.GetPropertyById(PropertyId);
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

    }
}
