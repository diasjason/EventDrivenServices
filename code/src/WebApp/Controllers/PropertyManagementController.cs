using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Pitstop.WebApp.Mappers;
using WebApp.Commands;
using WebApp.Models;
using WebApp.RESTClients;
using WebApp.ViewModels;

namespace WebApp.Controllers
{
    public class PropertyManagementController : Controller
    {
        private readonly IPropertyManagementAPI _PropertyManagementAPI;
        private readonly ILogger _logger;
        private ResiliencyHelper _resiliencyHelper;

        public PropertyManagementController(IPropertyManagementAPI PropertyManagementAPI, ILogger<PropertyManagementController> logger)
        {
            _PropertyManagementAPI = PropertyManagementAPI;
            _logger = logger;
            _resiliencyHelper = new ResiliencyHelper(_logger);
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return await _resiliencyHelper.ExecuteResilient(async () =>
            {
                var model = new PropertyManagementViewModel
                {
                    Propertys = await _PropertyManagementAPI.GetProperty()
                };
                return View(model);
            }, View("Offline", new PropertyManagementOfflineViewModel()));
        }

        [HttpGet]
        public async Task<IActionResult> Details(string id)
        {
            return await _resiliencyHelper.ExecuteResilient(async () =>
            {
                var model = new PropertyManagementDetailsViewModel
                {
                    Property = await _PropertyManagementAPI.GetPropertyById(id)
                };
                return View(model);
            }, View("Offline", new PropertyManagementOfflineViewModel()));
        }

        [HttpGet]
        public IActionResult New()
        {
            var model = new PropertyManagementNewViewModel
            {
                Property = new Property()
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Register([FromForm] PropertyManagementNewViewModel inputModel)
        {
            if (ModelState.IsValid)
            {
                return await _resiliencyHelper.ExecuteResilient(async () =>
                {
                    RegisterProperty cmd = inputModel.MapToRegisterProperty();
                    await _PropertyManagementAPI.RegisterProperty(cmd);
                    return RedirectToAction("Index");
                }, View("Offline", new PropertyManagementOfflineViewModel()));
            }
            else
            {
                return View("New", inputModel);
            }
        }
    }
}