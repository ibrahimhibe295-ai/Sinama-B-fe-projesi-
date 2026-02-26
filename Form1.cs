using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sinama_Büfe_Satış
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int kasatutar = 0;         
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int misir, bilet, su, cay, toplam;
            misir = Convert.ToUInt16(textMisir.Text);
            bilet = Convert.ToUInt16(textBılet.Text);
            su = Convert.ToUInt16(textSu.Text);
            cay = Convert.ToUInt16(textCay.Text);

            toplam = misir * 4 + cay * 2 + su * 1 + bilet * 8;
            lblToplam.Text = toplam.ToString() + "TL";

            kasatutar = kasatutar + toplam;
            lblKasa.Text = kasatutar.ToString() + "TL";
          
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
           

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBılet.Text = "";
            textCay.Text = "";
            textMisir.Text = "";
            textSu.Text = "";
            textMisir.Focus();
        }   
    }
}
