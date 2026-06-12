using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace tividade
{
    public partial class Atualizar : Form
    {
        public Atualizar()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DAOCurso dao = new DAOCurso();

            int codigo = Convert.ToInt32(textBox3.Text);

            MessageBox.Show(
                dao.Atualizar(codigo, "nome", textBox1.Text)
            );

            MessageBox.Show(
                dao.Atualizar(codigo, "competencia", textBox2.Text)
            );

            textBox3.Clear();
            textBox1.Clear();
            textBox2.Clear();

        }// fim do botão atualizar

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            DAOCurso dao = new DAOCurso();

            int codigo = Convert.ToInt32(textBox3.Text);

            dao.PreencherVetor();

            for (int i = 0; i < dao.contar; i++)
            {
                if (dao.codigo[i] == codigo)
                {
                    textBox1.Text = dao.nome[i];
                    textBox2.Text = dao.competencia[i];
                    break;
                }
            }
        }
    }
    
}
