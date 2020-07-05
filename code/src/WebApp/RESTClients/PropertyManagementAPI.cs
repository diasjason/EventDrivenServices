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
    public class PropertyManagementAPI : IPropertyManagementAPI
    {
        private IPropertyManagementAPI _restClient;

        public  PropertyManagementAPI(IConfiguration config, HttpClient httpClient)
        {
            string apiHostAndPort = config.GetSection("APIServiceLocations").GetValue<string>("PropertyManagementAPI");
            httpClient.BaseAddress = new Uri($"http://{apiHostAndPort}/api");
            _restClient = RestService.For<IPropertyManagementAPI>(httpClient);
        }

        public async Task<List<Property>> GetProperty()
        {
            return await _restClient.GetProperty();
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

        public async Task RegisterProperty(RegisterProperty command)
        {
            await _restClient.RegisterProperty(command);
        }
    }
}
