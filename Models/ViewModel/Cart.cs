using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls; 
using PagedList; 

namespace _24dh113265_LTW.Models.ViewModel
{
    public class Cart
    {
        
        private List<CartItem> items = new List<CartItem>();
        public IEnumerable<CartItem> Items => items;

        
        public List<IGrouping<string, CartItem>> GroupedItems => items.GroupBy(i => i.Category).ToList();

        
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 6;
        public IPagedList<Product> SimilarProducts { get; set; }


        
        public void AddItem(int productId, string productName, decimal unitPrice, string productImage, string category, int quantity = 1)
        {
            var existingItem = items.FirstOrDefault(i => i.ProductID == productId);
            if (existingItem == null)
            {
                
                items.Add(new CartItem
                {
                    ProductID = productId,
                    ProductName = productName,
                    UnitPrice = unitPrice,
                    ProductImage = productImage,
                    Category = category,
                    Quantity = quantity
                });
            }
            else
            {
                
                existingItem.Quantity += quantity;
            }
        }

        
        public void RemoveItem(int productId)
        {
            items.RemoveAll(i => i.ProductID == productId);
        }

        
        public void UpdateQuantity(int productId, int quantity)
        {
            var item = items.FirstOrDefault(i => i.ProductID == productId);
            if (item != null)
            {
                if (quantity > 0)
                {
                    item.Quantity = quantity;
                }
                else
                {
                    RemoveItem(productId);
                }
            }
        }

        
        public void Clear()
        {
            items.Clear();
        }

        
        public decimal TotalValue()
        {
            return items.Sum(i => i.TotalPrice);
        }
    }
}