using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using _24dh113265_LTW.Models; 
using PagedList; 

namespace _24dh113265_LTW.Models.ViewModel
{
    public class HomeProductVM
    {
        
        public string SearchTerm { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 6; 

        
        public List<Product> FeaturedProducts { get; set; }
        public IPagedList<Product> NewProducts { get; set; }
    }
}