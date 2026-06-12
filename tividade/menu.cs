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
    
    public partial class menu : Form
    {
        Cadastrar Cadastrar;
        Consultar Consultar;
        Atualizar Atualizar;
        Excluir Excluir;
        public menu()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Cadastrar = new Cadastrar();
            Cadastrar.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Consultar = new Consultar();
            Consultar.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Atualizar = new Atualizar();
            Atualizar.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Excluir = new Excluir();
            Excluir.ShowDialog();
        }
    }
}
