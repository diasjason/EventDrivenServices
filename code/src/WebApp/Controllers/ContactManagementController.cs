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
    public class ContactManagementController : Controller
    {
        private readonly IContactManagementAPI _ContactManagementAPI;
        private readonly ILogger _logger;
        private ResiliencyHelper _resiliencyHelper;

        public ContactManagementController(IContactManagementAPI ContactManagementAPI, ILogger<ContactManagementController> logger)
        {
            _ContactManagementAPI = ContactManagementAPI;
            _logger = logger;
            _resiliencyHelper = new ResiliencyHelper(_logger);
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return await _resiliencyHelper.ExecuteResilient(async () =>
            {
                var model = new ContactManagementViewModel
                {
                    Contacts = await _ContactManagementAPI.GetContacts()
                };
                return View(model);
            }, View("Offline", new ContactManagementOfflineViewModel()));
        }

        [HttpGet]
        public async Task<IActionResult> Details(string id)
        {
            return await _resiliencyHelper.ExecuteResilient(async () =>
            {
                var model = new ContactManagementDetailsViewModel
                {
                    Contact = await _ContactManagementAPI.GetContactById(id)
                };
                return View(model);
            }, View("Offline", new ContactManagementOfflineViewModel()));
        }

        [HttpGet]
        public IActionResult New()
        {
            var model = new ContactManagementNewViewModel
            {
                Contact = new Contact()
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Register([FromForm] ContactManagementNewViewModel inputModel)
        {
            if (ModelState.IsValid)
            {
                return await _resiliencyHelper.ExecuteResilient(async () =>
                {
                    RegisterContact cmd = inputModel.MapToRegisterContact();
                    await _ContactManagementAPI.RegisterContact(cmd);
                    return RedirectToAction("Index");
                }, View("Offline", new ContactManagementOfflineViewModel()));
            }
            else
            {
                return View("New", inputModel);
            }
        }
    }
}