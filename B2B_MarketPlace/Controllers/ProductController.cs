using B2B_MarketPlace.Models;
using Microsoft.AspNetCore.Mvc;

namespace B2B_MarketPlace.Controllers
{
    
    public class ProductController : Controller
    {
        // Dependency Injection of DbContext
        private readonly B2B_MarketplaceDbContext _dbcontext;

        // Constructor: ASP.Net core injects AppDbContext here
        public ProductController(B2B_MarketplaceDbContext db)
        {
            _dbcontext = db; // Save the DbContext for use in controller actions
        }

        // Index Action: List all products
        public IActionResult Index()
        {
            // Get all products from database
            var products = _dbcontext.Products.ToList();
            return View(products);   //pass products list to the index view
        }

        public IActionResult Create()
        {
            return View(); // Simply returns the empty Create form
        }

        [HttpPost]

        public IActionResult Create(Product p)
        {
            if (ModelState.IsValid == true)
            {

                _dbcontext.Products.Add(p);
                int a = _dbcontext.SaveChanges();
                if (a > 0)
                {
                    TempData["insertMessage"] = "Inserted";
                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.insertMessage = "<script>alert('Not Inserted')";
                }

            }
            return View();
        }

        public ActionResult Delete(int id)
        {
            var row = _dbcontext.Products.Where(model => model.ProductId == id).FirstOrDefault();

            _dbcontext.Products.Remove(row);
            int a = _dbcontext.SaveChanges();
            if (a > 0)
            {
                TempData["deleteMessage"] = "Deleted";
                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.deleteMessage = "<script>alert('Not Deleted')</script>";
            }
            return View();
        }

        public ActionResult Details(int id)
        {
            var details = _dbcontext.Products.Where(model => model.ProductId == id).FirstOrDefault();
            return View(details);
        }







    }
}
