using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vezba05_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            label1.Text = "Cut";
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            label1.Text = "Copy";
        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            label1.Text = "Paste";
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(saveFileDialog1.ShowDialog()==
                DialogResult.OK)
            {
                label1.Text = saveFileDialog1.FileName;
                // snimanje sadrazaja textboxa u fajl
                System.IO.File.WriteAllText
                    (saveFileDialog1.FileName, 
                    textBox1.Text);

            }
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(openFileDialog1.ShowDialog() ==
                DialogResult.OK)
            {
                label1.Text = openFileDialog1.FileName;
                // ucitavanje sadrzaja fajla u textbox
                textBox1.Text = System.IO.File.ReadAllText(
                    openFileDialog1.FileName);
            }
        }
    }
}
