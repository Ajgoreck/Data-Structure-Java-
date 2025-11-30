using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L2_Holdanskyi_Ihor
{
    public class Earrings : Gem, IEquatable<Gem>, IComparable<Gem>
    {
        public string Clasp { get; set; }

        public Earrings() : base() { }
        // Constructor with parameters: inherited from base class

        public Earrings(string manufacture, string name, string metal, double weight, int hallmark, double price, string clasp)
        {
            // Initialization of data fields, specific to Earrings type
            this.Clasp = clasp;
        }

        /// <summary>
        /// Constructor with parameters (calls polymorphic method)
        /// Inherited from base class
        /// </summary>
        /// <param name="data">Line to be fragmented</param>
        public Earrings(string data) : base(data)
        {
            SetData(data);
        }

        /// <summary>
        /// Extracts fragments from line and stores them to all properties of Earrings class
        /// 6 properties are inherited from base class Gem
        /// </summary>
        /// <param name="line">Line to be fragmented</param>
        public override void SetData(string line)
        {
            base.SetData(line); // invoke routine from base class
            string[] values = line.Split(';');
            Clasp = values[7];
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
            base.ToString(), "", Clasp, "");
        }

        /// <summary>
        /// Method for creating a CSVstring output from class properties (data fields)
        /// 6 data fields are inherited from base class
        /// </summary>
        /// <returns></returns>
        public override string ToCSVString()
        {
            return string.Format("{0};{1,-4};{2,-8};{3,-6};",
            base.ToCSVString(), "", Clasp, "");
        }

        /// <summary>
        /// Overridden polymorphic method (required for checking equality of 2 earrings)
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
        /// 1 if Price is less than Preice of e
        /// or Price is equal to Price of r and Clasp type is less than Clasp type of A
        /// -1 if Price is greater than aggressive of A
        /// or Price is equal to Price of A and Clasp type is greater than Clasp type of A
        /// 0 is returned otherwise
        /// </returns>
        public override int CompareTo(Gem other)
        {
            if (other is Earrings)
            {
                Earrings e = other as Earrings;
                int ePrice = this.Price.CompareTo(e.Price);
                int eClasp = String.Compare(this.Clasp, e.Clasp, StringComparison.CurrentCulture);
                if (ePrice > 0 || (ePrice == 0 && eClasp > 0))
                    return 1;
                else if (ePrice < 0 || (ePrice == 0 && eClasp < 0))
                    return -1;
                return 0;
            }
            else return -1; // when dog and not dog meet
        }

        /// <summary>
        ///  Earrnings is cheap if price of item is less than 100 €
        /// </summary>
        /// <returns>False if Earrnings coats more than 200</returns>
        public override bool Cheap()
        {
            int price = 100;
            if (this.Price < price)
            {
                return true;
            }
            return false;
        }
    }
}
