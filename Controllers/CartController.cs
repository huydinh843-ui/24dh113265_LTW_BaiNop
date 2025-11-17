using _24dh113265_LTW.Models;
using _24dh113265_LTW.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace _24dh113265_LTW.Controllers
{
    public class CartController : Controller
    {
        private MyStoreEntities db = new MyStoreEntities();

        private CartService GetCartService()
        {
            return new CartService(this.Session);
        }

        
        public ActionResult Index()
        {
            var cart = GetCartService().GetCart();
            return View(cart);
        }

        
        [HttpPost]
        public ActionResult AddToCart(int ProductID, int Quantity = 1)
        {
            var product = db.Products.Include(p => p.Category).FirstOrDefault(p => p.ProductID == ProductID);
            if (product == null)
            {
                return HttpNotFound();
            }

            var cartService = GetCartService();
            cartService.GetCart().AddItem(
                product.ProductID,
                product.ProductName,
                product.ProductPrice,
                product.ProductImage,
                product.Category.CategoryName,
                Quantity
            );

            return RedirectToAction("ProductDetail", "Home", new { id = ProductID });
        }

        
        [HttpPost]
        public ActionResult RemoveFromCart(int id)
        {
            var cartService = GetCartService();
            cartService.GetCart().RemoveItem(id);
            return RedirectToAction("Index");
        }

        
        [HttpPost]
        public ActionResult UpdateQuantity(int id, int quantity)
        {
            var cartService = GetCartService();
            cartService.GetCart().UpdateQuantity(id, quantity);
            return RedirectToAction("Index");
        }

        
        [HttpPost]
        public ActionResult ClearCart()
        {
            var cartService = GetCartService();
            cartService.ClearCart();
            return RedirectToAction("Index");
        }
    }
}