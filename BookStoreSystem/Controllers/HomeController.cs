using BookStoreSystem.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace BookStoreSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public ViewResult List() 
        {
            ViewBag.Friends = new string[] { "Ma Ma", "Mg Mg" };
            return View(); 
        }
        //http://http://localhost:5220/Home/Add?n1=10&n2=10
        public string Add(int n1, int n2)
        {
            return $"Calculate Result:{(n1+n2).ToString()}"; //dynamic return no need view http getနဲ့ အလုပ်လုပ်
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public IActionResult CurrencyConvertorV1(string selectedCurrency, decimal amount) 
        {
            string amOrpm = null;
            int hour = DateTime.Now.Hour;
            if (hour < 12)
            {
                amOrpm = "Good Morning";
            }
            else
            {
                amOrpm = "Good Afternoon";
            }
            ViewBag.AmOrpm = amOrpm;

            decimal convertedAmount = 0;
            switch (selectedCurrency)
            {
                case "USD": convertedAmount = amount * 3000; break;
                case "SDG": convertedAmount = amount * 1200; break;
                case "TBH": convertedAmount = amount * 100; break;
            }
            ViewBag.Amount = convertedAmount;
            return View(); 
        }

        public IActionResult CurrencyConvertorV2(string selectedCurrency, decimal amount)
        {
           
          
            string amOrpm = null;
            int hour = DateTime.Now.Hour;
            if (hour < 12)
            {
                amOrpm = "Good Morning";
            }
            else
            {
                amOrpm = "Good Afternoon";
            }
            ViewBag.AmOrpm = amOrpm;


            //List<string>errors= new List<string>();
            List<string> errors = new();
            if (string.IsNullOrEmpty(selectedCurrency) || selectedCurrency == "x")
            {
                errors.Add("Please select a currency");
            }
            if (amount<=0)
            {
                errors.Add("invaild amount");
            }
            if (errors.Count > 0)
            {
                ViewBag.Errors = errors;
                return View();
            }
            decimal convertedAmount = 0;
            switch (selectedCurrency)
            {
                case "USD": convertedAmount = amount * 3000; break;
                case "SDG": convertedAmount = amount * 1200; break;
                case "TBH": convertedAmount = amount * 100; break;
            }

            ViewBag.SelectedCurrency=selectedCurrency;          
            ViewBag.InputAmount = amount;
            ViewBag.convertmount = convertedAmount;
            return View();
        }

    }
}
