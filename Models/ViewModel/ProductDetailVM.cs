using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using _24dh113265_LTW.Models; 
using PagedList; 

namespace _24dh113265_LTW.Models.ViewModel
{
    public class ProductDetailVM
    {
        
        public Product Product { get; set; }
        public int Quantity { get; set; } = 1; 

        
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 3; 

        
        public List<Product> RelatedProducts { get; set; }

        
        public IPagedList<Product> TopProducts { get; set; }
    }
}