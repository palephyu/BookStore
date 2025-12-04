using AJAXwithJQuery.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Diagnostics;

namespace AJAXwithJQuery.Controllers
{
    public class HomeController : Controller
    {

        public IActionResult Index()
        {
            return View();
        }
        public string TellMeNow()
        {
            return DateTime.Now.ToLongTimeString();
        }
        public JsonResult Count()
        {
            int count = 0;
            count++;
            return Json(count);
        }
        public IActionResult MakeOrder()
        {
            return View();
        }
        [HttpPost]
        public JsonResult MakeOrder(OrderViewModel order)
        {
            return Json(order);
        }

    }
}
