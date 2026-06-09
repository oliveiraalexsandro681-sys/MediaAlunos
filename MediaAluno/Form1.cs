using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MediaAluno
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
            string nome = txtNome.Text;
            int serie = Convert.ToInt16(txtSerie.Text);
            float nota1 = float.Parse(txtN1.Text);
            float nota2 = float.Parse(txtN2.Text);
            double resultado = (nota1 + nota2) / 2;

            if (resultado >= 7)
            {
                MessageBox.Show($"o aluno {nome}, da série {serie}, tirou as notas : {nota1} e {nota2} e a sua média final foi : {resultado} e foi aprovado na máteria"); 
            }
            else if (resultado >=5)
            {
                MessageBox.Show($"o aluno {nome}, da série {serie}, tirou as notas : {nota1} e {nota2} e a sua média final foi : {resultado} e ficou de recuperação na máteria");
            }
            else
            {
                MessageBox.Show($"o aluno {nome}, da série {serie}, tirou as notas : {nota1} e {nota2} e a sua média final foi : {resultado} e foi reprovado na máteria");
            }
        }
    }
}
