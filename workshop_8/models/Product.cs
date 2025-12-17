using System;
using System.Collections.Generic;
using System.Text;

namespace workshop_8.models
{
    
        public class Product
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public decimal Price { get; set; }
            public int Likes { get; set; }
            public string ImageUrl { get; set; } = string.Empty;
        }
    

}
