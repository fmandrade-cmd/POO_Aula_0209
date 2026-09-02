using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cara_Coroa
{
    public partial class Form1 : Form
    {
        int contador = 0;
        Random rnd = new Random();
        int r = 0;

        public Form1()
        {
            InitializeComponent();
        }

        void SortearResultado()
        {
            //Verifica a vitoria ou derrota
            if ((radioCara.Checked == true) && (pctCara.Visible == true))
            {
                MessageBox.Show("Parabens, vc acertou");
            }
            else if ((radioCoroa.Checked == true) && (pctCara.Visible == true))
            {
                MessageBox.Show("Nao foi dessa vez, tente novamente");
            }
            else if ((radioCara.Checked == true) && (pctCara.Visible == false))
            {
                MessageBox.Show("Nao foi dessa vez, tente novamente");
            }
            else if ((radioCoroa.Checked == true) && (pctCara.Visible = false))
            {
                MessageBox.Show("Parabens, vc acertou");
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //Animacao enquanto nao chegar no valor maximo do timer
            timer1.Interval += 15;
           
            if (contador % 2 != 0)
            {
                pctCara.Visible = false;
            }
            else
            {
                pctCara.Visible = true;
            }

            contador = contador + 1;

            if(timer1.Interval >= 350)
            {
                timer1.Stop();
                SortearResultado();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Inicializa o timer
            timer1.Start();
            r = rnd.Next(20, 100);
            timer1.Interval = r;
        }
    }
}
