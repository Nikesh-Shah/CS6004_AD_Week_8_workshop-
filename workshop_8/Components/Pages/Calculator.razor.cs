using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Text;

namespace workshop_8.Components.Pages
{
        public partial class Calculator : ComponentBase
        {
            protected double Number1 { get; set; }
            protected double Number2 { get; set; }
            protected double Result { get; set; }

            protected void Add()
            {
                Result = Number1 + Number2;
            }

            protected void Subtract()
            {
                Result = Number1 - Number2;
            }

            protected void Multiply()
            {
                Result = Number1 * Number2;
            }

            protected void Divide()
            {
                Result = Number2 != 0 ? Number1 / Number2 : 0;
            }
        
    }
}
