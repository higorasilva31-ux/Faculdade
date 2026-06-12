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
    public partial class Excluir : Form
    {
        public Excluir()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DAOCurso dao = new DAOCurso();

            int codigo = Convert.ToInt32(textBox3.Text);

            MessageBox.Show(
                dao.Deletar(codigo)
            );

            textBox3.Clear();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
