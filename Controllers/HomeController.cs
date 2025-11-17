using _24dh113265_LTW.Models;
using _24dh113265_LTW.Models.ViewModel; 
using PagedList; 
using System;
using System.Collections.Generic;
using System.Data.Entity; 
using System.Linq;
using System.Net; 
using System.Web;
using System.Web.Mvc;

namespace _24dh113265_LTW.Controllers
{
    public class HomeController : Controller
    {
        
        private MyStoreEntities db = new MyStoreEntities();

        
        public ActionResult Index(string searchTerm, int? page)
        {
            var model = new HomeProductVM();

            var products = db.Products.Include(p => p.Category).AsQueryable();

            
            if (!string.IsNullOrEmpty(searchTerm))
            {
                products = products.Where(p =>
                    p.ProductName.Contains(searchTerm) ||
                    p.ProductDescription.Contains(searchTerm) ||
                    p.Category.CategoryName.Contains(searchTerm)
                );
                model.SearchTerm = searchTerm;
            }

            
            model.FeaturedProducts = products
                .OrderByDescending(p => p.OrderDetails.Count()) 
                .Take(10)
                .ToList();

            
            int pageNumber = (page ?? 1);
            model.PageNumber = pageNumber;

            var newProductsQuery = products
                .OrderBy(p => p.OrderDetails.Count()) 
                .Take(20);

            model.NewProducts = newProductsQuery.ToPagedList(model.PageNumber, model.PageSize);

            return View(model);
        } 


        
        
        public ActionResult ProductDetail(int? id, int? page)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            
            Product product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }

            var model = new ProductDetailVM();
            model.Product = product;

            
            var allProducts = db.Products.AsQueryable();

            
            model.RelatedProducts = allProducts
                .Where(p => p.CategoryID == product.CategoryID && p.ProductID != product.ProductID)
                .OrderBy(p => Guid.NewGuid()) 
                .Take(8) 
                .ToList();

            
            int pageNumberTop = (page ?? 1); 
            model.PageNumber = pageNumberTop;

            var topProductsQuery = allProducts
                .Where(p => p.CategoryID == product.CategoryID) 
                .OrderByDescending(p => p.OrderDetails.Count()) 
                .Take(8); 

            model.TopProducts = topProductsQuery.ToPagedList(model.PageNumber, model.PageSize); 

            return View(model);
        } 

    } 
}