using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SimpleEcommerceProject.Models
{
    public class Order
    {
        public int Id { get; set; }

        public string UserId { get; set; }

        public DateTime OrderDate { get; set; }

        public decimal TotalAmount { get; set; }
    }
}