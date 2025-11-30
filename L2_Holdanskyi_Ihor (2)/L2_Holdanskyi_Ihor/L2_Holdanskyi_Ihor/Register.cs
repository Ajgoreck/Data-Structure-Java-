using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L2_Holdanskyi_Ihor
{
    public class Register
    {
        public string Store { get; set; } // Header data
        public string Address { get; set; }
        public string Phone { get; set; }
        private List<Gem> Gems; // Animal data (dynamic array)
                                      // Default constructor
        public Register()
        {
            Store = "";
            Address = "";
            Phone = "";
            Gems = new List<Gem>();
        }

        /// <summary>
        /// Creates a copy of animal register data (copy constructor)
        /// </summary>
        /// <param name="register">Register object from which data is copied</param>
        public Register(Register register)
        {
            Gems = new List<Gem>();
            for (int i = 0; i < register.Count(); i++)
            {
                Gem a = register.Get(i);
                this.Gems.Add(a);
            }
        }

        //--------------Interface methods--------------------------------------------
        public int Count() { return this.Gems.Count(); }
        public void Add(Gem animal) { this.Gems.Add(animal); }
        public Gem Get(int i) { return this.Gems[i]; }
        public void Put(int i, Gem animal) { this.Gems[i] = animal; }
        public bool Contains(Gem animal) { return Gems.Contains(animal); }

        /// <summary>
        /// Wrapper method: uses Sort from C# List (considers comparison method CompareTo()
        /// </summary>
        public void Sort()
        {
            this.Gems.Sort();
        }

        /// <summary>
        /// Method for GemsInBothStores
        /// Creating a register of gems that are found in both stores
        /// </summary>
        /// <param name="register1">First initial register</param>
        /// <param name="register2">First initial register</param>
        /// <returns></returns>
        public Register GemsInBothStores(Register register1,  Register register2)
        {
            Register register = new Register();
            for(int i = 0; i<register1.Count(); i++)
            {
                for (int j = 0; j < register2.Count(); j++)
                {
                    if (register1.Get(i).Equals(register2.Get(j)))
                    {
                        register.Add(register2.Get(j));
                    }
                }
            }
            return register;
        }

        /// <summary>
        /// Finding all different manufacturers
        /// Firstly in the first register, then in the second register
        /// </summary>
        /// <param name="register">initial register</param>
        /// <param name="count">Number of different manufactures</param>
        /// <param name="manufactures">Array of manufactures</param>
        public void DifferentManufacturer(Register register, ref int count, ref string[] manufactures)
        {
            bool flag = true;
            for (int i = 0; i < register.Count(); i++)
            {
                for (int j = 0; j < manufactures.Length; j++)
                {
                    if (register.Get(i).Manufacture == manufactures[j])
                    {
                        flag = false;
                    }
                }
                if (flag)
                {
                    manufactures[count] = register.Get(i).Manufacture;
                    count++;
                }
                flag = true;
            }
        }

        /// <summary>
        /// Finding the heaviest ring
        /// </summary>
        /// <param name="register">Initial register</param>
        /// <param name="r">Temporary variable</param>
        /// <param name="weightr">Temporary variable</param>
        public void HeaviestRing(Register register, ref int r, ref double weightr)
        {
            for (int i = 0; i < register.Count(); i++)
            {
                if (register.Get(i) is Ring)
                {
                    if (register.Get(i).Weight > weightr)
                    {
                        weightr = register.Get(i).Weight;
                        r = i;
                    }
                }
            }
        }

        /// <summary>
        /// Finding the heaviest chain
        /// </summary>
        /// <param name="register">Initial register</param>
        /// <param name="c">Temporary variable</param>
        /// <param name="weightc">Temporary variable</param>
        public void HeaviestChain(Register register, ref int c, ref double weightc)
        {
            for (int i = 0; i < register.Count(); i++)
            {
                if (register.Get(i) is Chain)
                {
                    if (register.Get(i).Weight > weightc)
                    {
                        weightc = register.Get(i).Weight;
                        c = i;
                    }
                }
            }
        }

        /// <summary>
        /// Finding the heaviest earrings
        /// </summary>
        /// <param name="register">Initial register</param>
        /// <param name="e">Temporary variable</param>
        /// <param name="weighte">Temporary variable</param>
        public void HeaviestEarrings(Register register, ref int e, ref double weighte)
        {
            for (int i = 0; i < register.Count(); i++)
            {
                if (register.Get(i) is Earrings)
                {
                    if (register.Get(i).Weight > weighte)
                    {
                        weighte = register.Get(i).Weight;
                        e = i;
                    }
                }
            }
        }

        /// <summary>
        /// Adds a range of gems to the current register.
        /// </summary>
        /// <param name="ToBeAdded">The register containing gems to be added.</param>
        public void AddRange(Register ToBeAdded)
        {
            this.Gems.AddRange(ToBeAdded.Gems);
        }

        /// <summary>
        /// Method for inserting register
        /// </summary>
        /// <param name="register">Initial register</param>
        private void InsertRegister(Register register)
        {
            for (int i = 0; i < Gems.Count(); i++)
            {
                register.Add(Gems[i]);
            }
        }

        /// <summary>
        /// Creates a new register containing gems of a specified type which are cheap.
        /// </summary>
        /// <param name="AType">The type of members to filter</param>
        /// <param name="newRegister">New register where cheap gems are located</param>
        public void RegisterOfCheapGems(Type AType, ref Register newRegister)
        {
            for (int i = 0; i < Count(); i++)
            {
                Gem gem = Get(i);
                if (AType.IsInstanceOfType(gem))
                {
                    if (gem.Cheap())
                        newRegister.Add(gem);
                }
            }
        }
    }
}
