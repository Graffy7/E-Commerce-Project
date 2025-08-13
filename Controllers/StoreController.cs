using BestStoreMVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace BestStoreMVC.Controllers
{
    public class StoreController : Controller
    {
        private readonly ApplicationDBcontext context;
        public StoreController(ApplicationDBcontext context)
        {
            this.context = context;
        }

        public IActionResult Index()
        {
            var products=context.products.OrderByDescending(p=>p.Id).ToList();
            ViewBag.Products = products;
            return View();
        }

        public IActionResult Details(int id)
        {
            var product=context.products.Find(id);
            if (product == null) 
            {

                return RedirectToAction("Index", "store");
            }


            return View(product);
        }
    }
}
        
        
