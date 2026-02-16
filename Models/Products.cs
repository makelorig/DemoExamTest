using System;
using System.Collections.Generic;
using System.Text;

namespace ExamDemo1302.Models
{
    internal class Products
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int Price { get; set; }
        public int Quantity { get; set; }
    }
}
