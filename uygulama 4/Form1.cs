using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace uygulama_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("merhaba dünya");
           //MessageBox.Show("merhaba dünya", "dünya");
            //MessageBox.Show("elif", "akar", MessageBoxButtons.YesNoCancel);
           MessageBox.Show("eymen ", "turan", MessageBoxButtons.OKCancel);
        }
    }
}
