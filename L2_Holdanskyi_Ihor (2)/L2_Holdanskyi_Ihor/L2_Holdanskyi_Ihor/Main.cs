//-----------------------------------------------------------------------------------------------------------
//Task
//Information is available on gems in two (2) stores (presented in two text files).
//First line holds the name of store, second – address, third – telephone number.
//In the following lines, the information on the jewelries is provided.
//Gem (properties: manufacturer, name, metal, weight (in grams), hallmark (praba), price of item), which will be inherited by class
//Ring(property: size), by class Earrings(property: clasp type), and by class Chain(property: length).
//1) Create a register of gems that are found in both stores. Display: name of derived class of displayed element, all information about found gem.
//2) Find all different manufacturer and display their values on the screen.
//3) Find the heaviest ring, earring and chain. If multiple such gems exist, find the first one. Display all information about found gem.
//4) Form and sort register of cheap gems. The ring is cheap if price of item is in range (0€; 200€]. The earring is cheap if price of item is less than 100 €.
//The chain is cheap if price of item is more in range (0€; 50€]. Sort the rings according to price and hallmark, earrings – price and clasp type, chains – price and length.
//Write the results (all data and identifying name of derived class of displayed element) to the file 'CheapGems.csv'.
//--------------------------------------------------------------------------------------------------------------

using System.Drawing;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace L2_Holdanskyi_Ihor
{
    public partial class Main : Form
    {
        private string FileData; // OpenFileDialog
        private string FileResults; // SaveFileDialog
        private Register InitialRegister1; // Initial data register1 of animals
        private Register InitialRegister2; // Initial data register2 of animals
        private Register NewRegister;      // New register to srore results data
        public Main()
        {
            InitializeComponent();
            ToggleControls();
            InitialRegister1 = new Register(); // Allocate memory for register
            InitialRegister1 = new Register(); // Allocate memory for register
            NewRegister = new Register();      // Allocate memory for register
        }   

        /// <summary>
        /// Opening first .txt file
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Open initial file of animal data";
            openFileDialog1.FileName = "";
            openFileDialog1.Filter = "Text Files|*.txt|Word Documents|*.doc";
            // Data file
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                FileData = openFileDialog1.FileName;
                InitialRegister1 = IOUtils.Read(FileData);
                //InitialRegister2 = IOUtils.Read(FileData);
                //statusStrip1.Items[0].Text = "Initial data succesfully read";
                ToggleControls(true);
                DisplayRegisterToListBox("Gems (first initial data)", true, InitialRegister1);
                //DisplayRegisterToListBox("Animals (initial)", true, InitialRegister2);
            }
            else if (InitialRegister1.Count() == 0)
            {
                statusStrip1.Items[0].Text = "Could not read initial data";
            }
        }

        /// <summary>
        /// Opening second .txt file
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void openFile2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Open initial file of animal data";
            openFileDialog1.FileName = "";
            openFileDialog1.Filter = "Text Files|*.txt|Word Documents|*.doc";
            // Data file
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                FileData = openFileDialog1.FileName;
                InitialRegister2 = IOUtils.Read(FileData);
                //statusStrip1.Items[0].Text = "Initial data succesfully read";
                DisplayRegisterToListBox("Gems (second initial data)", true, InitialRegister2);
            }
            else if (InitialRegister2.Count() == 0)
            {
                statusStrip1.Items[0].Text = "Could not read initial data";
            }
        }

        /// <summary>
        /// Method for savind all data
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Title = "Save your results";
            saveFileDialog1.FileName = "";
            saveFileDialog1.Filter = "Text Files|*.txt|Word Documents|*.doc";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                FileResults = saveFileDialog1.FileName;
                using (StreamWriter writer = new StreamWriter(FileResults, false, Encoding.GetEncoding(1257)))
                {
                    // Save contents from ListBox (listLecturers) to a seperate results file
                    foreach (string item in listGems.Items)
                    {
                        writer.WriteLine(item.ToString());
                    }
                    writer.WriteLine();
                }
                statusStrip1.Items[0].Text = "Results succesfully saved to a seperate text file.";
            }
        }

        /// <summary>
        /// ToolStripMenuItem for doing first task, create a register of gems that are found in both stores
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void task1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NewRegister = NewRegister.GemsInBothStores(InitialRegister1, InitialRegister2);
            DisplayRegisterToListBox("Gems that are found in both stores.", false, NewRegister);
        }

        /// <summary>
        /// ToolStripMenuItem for doing second task, find all different manufacturer
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void task2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int count = 0;
            Register r = new Register();
            string[] manufactures = new string[InitialRegister1.Count() + InitialRegister2.Count()];
            r.DifferentManufacturer(InitialRegister1, ref count, ref manufactures);
            r.DifferentManufacturer(InitialRegister2, ref count, ref manufactures);
            listGems.Items.Add(" All different manufacturer");
            for (int i = 0;i < count; i++)
            { listGems.Items.Add(manufactures[i]); }
        }

        /// <summary>
        /// ToolStripMenuItem for doing third task, find the heaviest ring, earring and chain
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void task3ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Register register3 = new Register();
            int r = 0; double weightr = 0;
            register3.HeaviestRing(InitialRegister1, ref r, ref weightr);
            int r1 = r;
            register3.HeaviestRing(InitialRegister2, ref r, ref weightr);
            if(r1!=r)
            {
                register3.Add(InitialRegister2.Get(r));
            }
            else {register3.Add(InitialRegister1.Get(r)); }
            int c = 0; double weightc = 0;
            register3.HeaviestChain(InitialRegister1, ref c, ref weightc);
            int c1 = c;
            register3.HeaviestChain(InitialRegister2, ref c, ref weightc);
            if (c1 != c)
            {
                register3.Add(InitialRegister2.Get(c));
            }
            else { register3.Add(InitialRegister1.Get(c)); }
            int er = 0; double weighte = 0;
            register3.HeaviestEarrings(InitialRegister1, ref er, ref weighte);
            int e1 = er;
            register3.HeaviestEarrings(InitialRegister2, ref er, ref weighte);
            if (e1 != er)
            {
                register3.Add(InitialRegister2.Get(er));
            }
            else { register3.Add(InitialRegister1.Get(er)); }
            DisplayRegisterToListBox("The heaviest ring, earring and chain", false, register3);
        }

        /// <summary>
        /// ToolStripMenuItem for doing fourth task, form and sort register of cheap gems
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void task4ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Register rings = new Register();    // register to store only rings
            Register earrings = new Register(); // register to store only earrings
            Register chains = new Register();   // register to store only chains
            Register NewRegister = new Register();
            InitialRegister1.RegisterOfCheapGems(typeof(Ring), ref rings);
            InitialRegister2.RegisterOfCheapGems(typeof(Ring), ref rings);
            rings.Sort();
            InitialRegister1.RegisterOfCheapGems(typeof(Earrings), ref earrings);
            InitialRegister2.RegisterOfCheapGems(typeof(Earrings), ref earrings);
            earrings.Sort();
            InitialRegister1.RegisterOfCheapGems(typeof(Chain), ref chains);
            InitialRegister2.RegisterOfCheapGems(typeof(Chain), ref chains);
            chains.Sort();
            NewRegister.AddRange(rings);
            NewRegister.AddRange(earrings);
            NewRegister.AddRange(chains);
            //rings.InsertRegister(NewRegister);
            //earrings.InsertRegister(NewRegister);
            //chains.InsertRegister(NewRegister);
            DisplayRegisterToListBox("Register of cheap gems", false, NewRegister);
            IOUtils.WriteToCSV(IOUtils.CCSV, false, NewRegister );
        }

        /// <summary>
        /// Mrthod for closing GUI
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void closeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
