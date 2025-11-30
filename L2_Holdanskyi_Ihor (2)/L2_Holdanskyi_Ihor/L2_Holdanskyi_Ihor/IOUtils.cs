using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace L2_Holdanskyi_Ihor
{
    /// <summary>
    /// Static class for handling I/O file operations (reading, writing)
    /// </summary>
    internal class IOUtils
    {
        /// <summary>
        /// Method to read initial data of gems stores
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static Register Read(string fileName)
        {
            Register register = new Register();
            using (StreamReader reader = new StreamReader(fileName,
            Encoding.GetEncoding(1257)))
            {
                // Get header data and store it to register
                string Storename = reader.ReadLine().Trim();
                register.Store = Storename;
                string Address = reader.ReadLine().Trim();
                register.Address = Address;
                string Phone = reader.ReadLine().Trim();
                register.Phone = Phone;
                string line = null;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] values = line.Split(';');
                    string type = values[0];
                    switch (type)
                    {
                        // Ring
                        case "R":
                            Ring ring = new Ring(line);
                            // Filter out duplicate data entries for rings (calls Equals method)
                            if (!register.Contains(ring))
                                register.Add(ring);
                            break;
                        // Chain
                        case "C":
                            Chain chain = new Chain(line);
                            // Filter out duplicate data entries for chains (calls Equals method)
                            if (!register.Contains(chain))
                                register.Add(chain);
                            break;
                        //Earrings
                        case "E":
                            Earrings earrings = new Earrings(line);
                            // Filter out duplicate data entries for earrings (calls Equals method)
                            if (!register.Contains(earrings))
                                register.Add(earrings);
                            break;
                        //unknown type
                        default:
                            break;
                    }
                }
            }
            return register;
        }

        public const string CCSV = @"SpecialCare.csv";

        /// <summary>
        /// Method for printing results to .CSV file
        /// </summary>
        /// <param name="file"></param>
        /// <param name="supplyHeaders"></param>
        /// <param name="register">Printed register</param>
        public static void WriteToCSV(string file, bool supplyHeaders, Register register)
        {
            using (StreamWriter writer = new StreamWriter(file, false, Encoding.GetEncoding(1257)))
            {
                if (supplyHeaders)
                {
                    string headerFormat = string.Format("Store name: {0,-12}",
                    register.Store);
                    writer.WriteLine(headerFormat);
                    string headerFormat1 = string.Format("Address: {0,-12}",
                    register.Address);
                    writer.WriteLine(headerFormat1);
                    string headerFormat2 = string.Format("Phone number: {0,-12}",
                    register.Phone);
                    writer.WriteLine(headerFormat2);
                }
                string tableHeader = string.Format
                ("{0,9};{1,-17};{2,-10};{3,-2};{4,-4};{5,-5};{6,-2};{7,-8};{8,-6};",
                "Manufacture", 
                "Name", 
                "Metal", 
                "Weight", 
                "Hallmark",
                "Price", 
                "Size", 
                "Clasp", 
                "Length");
                writer.WriteLine(tableHeader);
                for (int i = 0; i < register.Count(); i++)
                {
                    Gem g = register.Get(i);
                    // usage of override method ToCSVString
                    writer.WriteLine(g.ToCSVString());
                }
            }
        }
    }
}
