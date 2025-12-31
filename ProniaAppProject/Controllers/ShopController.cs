using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProniaAppFTB.DAL;
using ProniaAppFTB.Models;
using ProniaAppFTB.ViewModels;

namespace ProniaAppFTB.Controllers
{
    public class ShopController : Controller
    {


        private readonly AppDbContext _context;

        public ShopController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Detail(int id)
        {

            if(id == null || id < 1)
            {
                return BadRequest();
            }

            Product product = _context.Products.Include(x => x.ProductImages).Include(x => x.Category).FirstOrDefault(x => x.Id == id);
            
            if(product == null)
            {
                return NotFound();
            }
            
            List<Product> relatedProducts = _context.Products.Include(x => x.ProductImages).Include(x => x.Category).Where(x => x.CategoryId == product.CategoryId && x.Id != id).ToList();

            ShopVM shopVM = new ShopVM
            {
                Product = product,
                RelatedProducts = relatedProducts
            };

            return View();
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult SingleDetail()
        {
            return View();
        }

        public IActionResult WishList()
        {
            return View();
        }
    }
}
