/**
The class below calculates the area of a rectangle. 
Convert both properties and methods into expression-bodied members.  
Also add a method to calculate its perimeter.
 **/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week6WorkShop6
{
    internal class Rectangle
    {

        private double length;
        private double breadth;

        //Create lambda expression 
        public double Length
        {
            get => length; 
            set => length = value;
        }
        public double Breadth
        {
            get => breadth;
            set => breadth = value;
        }
        //method to calculate area
        public double getArea() => Length * breadth;

        //method to show area details 
        public string showinfo()=> $"Length: {Length}, Breadth: {Breadth}, area: {getArea()}";

        //method to calculate perameter
        public double getperimeter() => 2 * (Length + Breadth);

        //method to show perimeter details 
        public string showperimeter() => $"Length: {Length}, Breadth: {Breadth}, area: {getperimeter()}";

    }
}
