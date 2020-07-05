using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using Pitstop.WebApp.Mappers;
using WebApp.Commands;
using WebApp.Models;
using WebApp.RESTClients;
using WebApp.ViewModels;

namespace WebApp.Controllers
{
    public class DealManagementController : Controller
    {
        private IDealManagementAPI _DealManagementAPI;
        private readonly ILogger _logger;
        private ResiliencyHelper _resiliencyHelper;

        public DealManagementController(IDealManagementAPI DealManagementAPI,
            ILogger<DealManagementController> logger)
        {
            _DealManagementAPI = DealManagementAPI;
            _logger = logger;
            _resiliencyHelper = new ResiliencyHelper(_logger);
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return await _resiliencyHelper.ExecuteResilient(async () =>
            {
                var model = new DealManagementViewModel
                {
                    Deals = await _DealManagementAPI.GetDeals()
                };
                return View(model);
            }, View("Offline", new DealManagementOfflineViewModel()));
        }

        [HttpGet]
        public async Task<IActionResult> Details(string dealId)
        {
            return await _resiliencyHelper.ExecuteResilient(async () =>
            {
                Deal Deal = await _DealManagementAPI.GetDealById(dealId);
                Contact contact = await _DealManagementAPI.GetContactById(Deal.ContactId);
                Property property = await _DealManagementAPI.GetPropertyById(Deal.PropertyId);
                var model = new DealManagementDetailsViewModel
                {
                    Deal = Deal,
                    Contact = contact.Name,
                    Property = property.Name
                };
                return View(model);
            }, View("Details", new DealManagementDetailsViewModel()));
        }

        [HttpGet]
        public async Task<IActionResult> New()
        {
            return await _resiliencyHelper.ExecuteResilient(async () =>
            {
                // get contactlist
                var contacts = await _DealManagementAPI.GetContacts();
                var properties = await _DealManagementAPI.GetProperties();

                var model = new DealManagementNewViewModel
                {
                    Deal = new Deal(),
                    Contacts = contacts.Select(c => new SelectListItem { Value = c.ContactId, Text = c.Name }),
                    Properties = properties.Select(c => new SelectListItem { Value = c.PropertyId, Text = c.Name })
                };
                return View(model);
            }, View("New", new DealManagementNewViewModel()));
        }

        [HttpPost]
        public async Task<IActionResult> Register([FromForm] DealManagementNewViewModel inputModel)
        {
            if (ModelState.IsValid)
            {
                return await _resiliencyHelper.ExecuteResilient(async () =>
                {
                    RegisterDeal cmd = inputModel.MapToRegisterDeal();
                    await _DealManagementAPI.RegisterDeal(cmd);
                    return RedirectToAction("Index");
                }, View("Offline", new DealManagementOfflineViewModel()));
            }
            else
            {
                return View("New", inputModel);
            }
        }

        [HttpGet]
        public IActionResult Error()
        {
            return View();
        }
    }
}
