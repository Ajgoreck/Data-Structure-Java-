using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L2_Holdanskyi_Ihor
{
    public class Chain : Gem, IEquatable<Gem>, IComparable<Gem>
    {
        public int Length { get; set; }

        public Chain() : base() { }
        // Constructor with parameters: inherited from base class

        public Chain(string manufacture, string name, string metal, double weight, int hallmark, double price, int length)
        {
            // Initialization of data fields, specific to Chain type
            this.Length = length;
        }

        /// <summary>
        /// Constructor with parameters (calls polymorphic method)
        /// Inherited from base class
        /// </summary>
        /// <param name="data">Line to be fragmented</param>
        public Chain(string data) : base(data)
        {
            SetData(data);
        }

        /// <summary>
        /// Extracts fragments from line and stores them to all properties of Chain class
        /// 6 properties are inherited from base class Gem
        /// </summary>
        /// <param name="line">Line to be fragmented</param>
        public override void SetData(string line)
        {
            base.SetData(line); // invoke routine from base class
            string[] values = line.Split(';');
            Length = int.Parse(values[7]);
        }

        /// <summary>
        /// Method for creating a string output from class properties (data fields)
        /// 6 data fields are inherited from base class
        /// </summary>
        /// <returns>9 data fields: Manufacture, Name, Metal, Weight, Hallmark, Price, Size, Clasp type, Length concatenated to single string
        /// </returns>
        public override string ToString()
        {
            return string.Format("|{0} | {1,-4} | {2,-8} | {3,-6} |",
            base.ToString(),"", "", Length);
        }

        /// <summary>
        /// Method for creating a CSVstring output from class properties (data fields)
        /// 6 data fields are inherited from base class
        /// </summary>
        /// <returns></returns>
        public override string ToCSVString()
        {
            return string.Format("{0};{1,-4};{2,-8};{3,-6};",
            base.ToCSVString(), "", "", Length);
        }

        // <summary>
        /// Overridden polymorphic method (required for checking equality of 2 chains)
        /// </summary>
        /// <param name="other">Other Gem to be compared with</param>
        /// <returns>Inherited behaviour from base class</returns>
        public override bool Equals(Gem other)
        {
            return base.Equals(other);
        }

        /// <summary>
        /// Overridden polymorphic method (required for built-in sort algorithm)
        /// </summary>
        /// <param name="other">Other gem to be compared to</param>
        /// <returns>
        /// 1 if Price is less than Preice of c
        /// or Price is equal to Price of r and Length is less than Length of c
        /// -1 if Price is greater than aggressive of 
        /// or Price is equal to Price of c and Lengthe is greater than Length of c
        /// 0 is returned otherwise
        /// </returns>
        public override int CompareTo(Gem other)
        {
            if (other is Chain)
            {
                Chain c = other as Chain;
                int rPrice = this.Price.CompareTo(c.Price);
                int cLength = this.Length.CompareTo(c.Length);
                if (rPrice > 0 || (rPrice == 0 && cLength > 0))
                    return 1;
                else if (rPrice < 0 || (rPrice == 0 && cLength < 0))
                    return -1;
                return 0;
            }
            else return -1; // when chain and not chain meet
        }

        /// <summary>
        ///  Chain is cheap if price of item is more in range (0€; 50€]
        /// </summary>
        /// <returns>False if Chain coats more than 50</returns>
        public override bool Cheap()
        {
            int price = 50;
            if (this.Price <= price)
            {
                return true;
            }
            return false;
        }
    }
}
