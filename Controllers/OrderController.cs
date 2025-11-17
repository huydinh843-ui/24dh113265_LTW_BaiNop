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
    [Authorize] 
    public class OrderController : Controller
    {
        private MyStoreEntities db = new MyStoreEntities();

        private CartService GetCartService()
        {
            return new CartService(this.Session);
        }

        public ActionResult Checkout()
        {
            var cart = GetCartService().GetCart();
            if (!cart.Items.Any())
            {
                return RedirectToAction("Index", "Home");
            }

            var username = User.Identity.Name;
            var customer = db.Customers.FirstOrDefault(c => c.Username == username);
            if (customer == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var model = new CheckoutVM
            {
                CartItems = cart.Items.ToList(),
                TotalAmount = cart.TotalValue(),
                CustomerID = customer.CustomerID,
                Username = customer.Username,
                ShippingAddress = customer.CustomerAddress, 
                OrderDate = DateTime.Now
            };

            return View(model);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Checkout(CheckoutVM model)
        {
            var cart = GetCartService().GetCart();

            if (!ModelState.IsValid)
            {
                
                model.CartItems = cart.Items.ToList();
                model.TotalAmount = cart.TotalValue();
                return View(model);
            }

            
            var order = new Order
            {
                CustomerID = model.CustomerID,
                OrderDate = DateTime.Now,
                TotalAmount = cart.TotalValue(),
                PaymentStatus = "Pending", 
                ShippingAddress = model.ShippingAddress,
                PaymentMethod = model.PaymentMethod,
                DeliveryMethod = model.DeliveryMethod
            };

            
            foreach (var item in cart.Items)
            {
                var detail = new OrderDetail
                {
                    ProductID = item.ProductID,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                    
                };
                order.OrderDetails.Add(detail);
            }

            
            db.Orders.Add(order);
            db.SaveChanges();

            
            GetCartService().ClearCart();

            
            return RedirectToAction("OrderSuccess", new { id = order.OrderID });
        }

        
        public ActionResult OrderSuccess(int id)
        {
            var order = db.Orders
                .Include(o => o.OrderDetails.Select(d => d.Product)) 
                .FirstOrDefault(o => o.OrderID == id);

            if (order == null || order.Customer.Username != User.Identity.Name)
            {
                
                return HttpNotFound();
            }

            return View(order);
        }

        
        public ActionResult MyOrder()
        {
            var customer = db.Customers.FirstOrDefault(c => c.Username == User.Identity.Name);
            if (customer == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var orders = db.Orders
                .Where(o => o.CustomerID == customer.CustomerID)
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            return View(orders);
        }
    }
}