using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace L2_Holdanskyi_Ihor
{
    public partial class Main : Form
    {

        /// <summary>
        /// Disable (enable) text input, Save menu and menu items for task execution
        /// </summary>
        public void ToggleControls(bool enabled = false)
        {
            task1ToolStripMenuItem.Enabled = enabled;
            task2ToolStripMenuItem.Enabled = enabled;
            task3ToolStripMenuItem.Enabled = enabled;
            task4ToolStripMenuItem.Enabled = enabled;
            listGems.Items.Clear();
        }

        /// <summary>
        /// Method for displaying Gems data to screen using table format
        /// </summary>
        /// <param name="header">Header</param>
        /// <param name="supplyHeaders"></param>
        /// <param name="register">Displayed register</param>
        public void DisplayRegisterToListBox(string header, bool supplyHeaders, Register register)
        {
            listGems.Items.Add(header);
            if (supplyHeaders)
            {
                string headerFormat = string.Format("Store name: {0,-12}",
                register.Store);
                listGems.Items.Add(headerFormat);
                string headerFormat1 = string.Format("Address: {0,-12}",
                register.Address);
                listGems.Items.Add(headerFormat1);
                string headerFormat2 = string.Format("Phone number: {0,-12}",
                register.Phone);
                listGems.Items.Add(headerFormat2);
            }
            // Table header
            listGems.Items.Add(new string('-', 102));
            string tableHeader = string.Format
            ("| {0,9} | {1,-17} | {2,-10} | {3,-2} | {4,-4} | {5,-5} | {6,-2} | {7,-8} | {8,-6} |",
            "Manufacture", "Name", "Metal", "Weight", "Hallmark", "Price", "Size", "Clasp", "Length");
            listGems.Items.Add(tableHeader);
            listGems.Items.Add(new string('-', 102));

            for (int i = 0; i < register.Count(); i++)
            {
                Gem r = register.Get(i);
                // usage of overriden method ToString
                listGems.Items.Add(r.ToString());
            }
            listGems.Items.Add(new string('-', 102));
        }
    }
}
