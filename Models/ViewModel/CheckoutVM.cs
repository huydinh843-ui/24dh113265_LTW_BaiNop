using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace _24dh113265_LTW.Models.ViewModel
{
    public class CheckoutVM
    {
        
        public List<CartItem> CartItems { get; set; }

        
        public int CustomerID { get; set; }
        public string Username { get; set; }

        
        [Required(ErrorMessage = "Địa chỉ giao hàng không được để trống")]
        [Display(Name = "Địa chỉ giao hàng")]
        public string ShippingAddress { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán")]
        [Display(Name = "Phương thức thanh toán")]
        public string PaymentMethod { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn phương thức giao hàng")]
        [Display(Name = "Phương thức giao hàng")]
        public string DeliveryMethod { get; set; }

        
        public decimal TotalAmount { get; set; }
        public DateTime OrderDate { get; set; }
    }
}