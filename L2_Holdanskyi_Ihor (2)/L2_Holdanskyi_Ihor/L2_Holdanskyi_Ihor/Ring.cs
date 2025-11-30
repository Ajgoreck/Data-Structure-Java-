using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L2_Holdanskyi_Ihor
{
    public  class Ring : Gem, IEquatable<Gem>, IComparable<Gem>
    {
        public int Size { get; set; }

        public Ring() : base() { }
        // Constructor with parameters: inherited from base class

        public Ring(string manufacture, string name, string metal, double weight, int hallmark, double price, int size)
        {
            // Initialization of data fields, specific to Dog type
            this.Size = size;
        }

        /// <summary>
        /// Constructor with parameters (calls polymorphic method)
        /// Inherited from base class
        /// </summary>
        /// <param name="data">Line to be fragmented</param>
        public Ring(string data) : base(data)
        {
            SetData(data);
        }

        /// <summary>
        /// Extracts fragments from line and stores them to all properties of Ring class
        /// 6 properties are inherited from base class Gem
        /// </summary>
        /// <param name="line">Line to be fragmented</param>
        public override void SetData(string line)
        {
            base.SetData(line); // invoke routine from base class
            string[] values = line.Split(';');
            Size = int.Parse(values[7]);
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
            base.ToString(), Size, "", "");
        }

        /// <summary>
        /// Method for creating a CSVstring output from class properties (data fields)
        /// 6 data fields are inherited from base class
        /// </summary>
        /// <returns></returns>
        public override string ToCSVString()
        {
            return string.Format("{0};{1,-4};{2,-8};{3,-6};", 
            base.ToCSVString(), Size, "", "");
        }

        /// <summary>
        /// Overridden polymorphic method (required for checking equality of 2 rings)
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
        /// 1 if Price is less than Preice of r
        /// or Price is equal to Price of r and Hallmark is less than Hallmark of A
        /// -1 if Price is greater than aggressive of A
        /// or Price is equal to Price of A and  Hallmark is greater than Hallmark of A
        /// 0 is returned otherwise
        /// </returns>
        public override int CompareTo(Gem other)
        {
            if (other is Ring)
            {
                Ring r = other as Ring; 
                int rPrice = this.Price.CompareTo(r.Price);
                int rHallnark = this.Hallmark.CompareTo(r.Hallmark);
                if (rPrice > 0 || (rPrice == 0 && rHallnark > 0))
                    return 1;
                else if (rPrice < 0 || (rPrice == 0 && rHallnark < 0))
                    return -1;
                return 0;
            }
            else return -1; // when ring and not dog meet
        }

        /// <summary>
        ///  Ring is cheap if price of item is in range (0€; 200€]
        /// </summary>
        /// <returns>False if Ring coats more than 200</returns>
        public override bool Cheap()
        {
            int price = 200;
            if (this.Price <= price)
            {
                return true;
            }
            return false;
        }
    }
}
