using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L2_Holdanskyi_Ihor
{
    public abstract class Gem : IEquatable<Gem>, IComparable<Gem>
    {
        // Auto-properties
        public string Manufacture { get; set; } // Animal identifier (int)
        public string Name { get; set; } // Name of animal (string)
        public string Metal { get; set; } // Breed of animal (string)
        public double Weight { get; set; } // Birthdate of animal (DateTime)
        public int Hallmark { get; set; } // Gender of animal (male or female)
        public double Price { get; set; } // Price of the item             
                                          // Default constructor
        public Gem() { }

        // Constructor with parameters
        public Gem(string manufacture, string name, string metal, double weight, int hallmark, double price)
        {
            this.Manufacture = manufacture;
            this.Name = name;
            this.Metal = metal;
            this.Weight = weight;
            this.Hallmark = hallmark;
            this.Price = price;
        }

        /// <summary>
        /// Constructor with parameters (calls polymorphic method)
        /// </summary>
        /// <param name="data">Line to be fragmented</param>
        public Gem(string data)
        {
            SetData(data);
        }

        /// <summary>
        /// Extracts fragments from line and stores them to all 6 class properties
        /// Polymorphic virtual method i.e. may be overriden in derived (child) classes
        /// </summary>
        /// <param name="line">Line to be fragmented</param>
        public virtual void SetData(string line)
        {
            string[] values = line.Split(';');
            Manufacture = values[1];
            Name = values[2];
            Metal = values[3];
            Weight = double.Parse(values[4]);
            Hallmark = int.Parse(values[5]);
            Price = double.Parse(values[6]);
        }

        //for task 4
        public abstract bool Cheap();
        //-------------------

        /// <summary>
        /// Method for creating a string output from class properties (data fields)
        /// Inherited from Object class
        /// </summary>
        /// <returns>Manufacture, Name, Metal, Weight, Hallmark, Price to single string</returns>
        public override string ToString()
        {
            return String.Format(" {0,11} | {1,-17} | {2,-10} | {3,-6} | {4,-8} | {5,-5}",
            Manufacture,
            Name,
            Metal,
            Weight,
            Hallmark,
            Price);
        }

        /// <summary>
        /// Equality check method for two gems
        /// Polymorphic method: can be overridden in derived (child) classes
        /// </summary>
        /// <param name="other">Other gem to be mathced with</param>
        /// <returns>True if all properties of one gem match all properties of other gem</returns>
        public virtual bool Equals(Gem other)
        {
            return this.Manufacture == other.Manufacture &&
                   this.Name == other.Name &&
                   this.Metal == other.Metal &&
                   this.Weight == other.Weight &&
                   this.Hallmark == other.Hallmark &&
                   this.Price == other.Price;
        }

        /// <summary>
        /// Default comparer: by price of gem
        /// Polymorphic virtual method i.e. may be overriden in derived (child) classes
        /// </summary>
        /// <param name="other">Another gem object to be compared</param>
        /// <returns>1 if Price is greater than other Price
        /// -1 if Price is less then other price
        /// </returns>
        public virtual int CompareTo(Gem other)
        {
            if (this.Price > other.Price)
            {
                return 1;
            }
            else { return -1; }
        }

        /// <summary>
        /// Method for creating a CSVstring output from class properties (data fields)
        /// Inherited from Object class
        /// </summary>
        /// <returns></returns>
        public virtual string ToCSVString()
        {
            return String.Format("{0,11};{1,-17};{2,-10};{3,-6};{4,-8};{5,-5}",
            Manufacture,
            Name,
            Metal,
            Weight,
            Hallmark,
            Price);
        }
    }
}
