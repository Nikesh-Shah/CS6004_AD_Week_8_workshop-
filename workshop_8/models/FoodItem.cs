using System;
using System.Collections.Generic;
using System.Text;

namespace workshop_8.models
{
    public class FoodItem
    {
        public string Name { get; set; } = string.Empty;
        public string Ingredients { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}
