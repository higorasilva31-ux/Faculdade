using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient; // importando os comandos de conexão com o banco
using System.Windows.Forms;  // importando a estrutura de telas

namespace tividade
{
    class DAOCurso
    {
        // conexão
        public MySqlConnection conexao; // variável de conexão
        public string dados;            // guardar dados
        public string comando;          // guardar comando sql

        // vetores
        public string[] nome;
        public string[] competencia;
        public int[] codigo;

        // instância
        public int i;
        public int contar;
        public string msg;

        // construtor
        public DAOCurso()
        {
            // conexão com o banco de dados
            this.conexao = new MySqlConnection("server=localhost;DataBase=atividade;Uid=root;Password=;Convert Zero DateTime=True");
            try
            {
                this.conexao.Open(); // abrir a conexão
            }
            catch (Exception erro)
            {
                MessageBox.Show($"Algo deu errado!\n\n {erro}");
                this.conexao.Close(); // fechar a conexão com o BD
            }// fim do try_catch
        }// fim do construtor

        // inserir os dados
        public void Inserir(string nome, string competencia)
        {
            try
            {
                this.dados = $"('','{nome}','{competencia}')";
                this.comando = $"insert into curso(codigo, nome, competencia) values{this.dados}";
                MySqlCommand sql = new MySqlCommand(this.comando, this.conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                MessageBox.Show($"Inserido com sucesso!\n\n{resultado}");
            }
            catch (Exception erro)
            {
                MessageBox.Show($"Algo deu errado\n\n {erro}");
            }// fim do catch
        }// fim do método inserir

        // preencher vetor
        public void PreencherVetor()
        {
            string query = "select * from curso"; // buscar tudo da tabela

            // instanciar vetores
            this.nome = new string[100];
            this.competencia = new string[100];
            this.codigo = new int[100];

            // preencher vetores com valores padrões
            for (i = 0; i < 100; i++)
            {
                this.nome[i] = "";
                this.competencia[i] = "";
                this.codigo[i] = 0;
            }// fim do for

            // executar o comando SQL
            MySqlCommand coletar = new MySqlCommand(query, this.conexao);

            // leitura do dado do banco
            MySqlDataReader leitura = coletar.ExecuteReader();

            // zerar contador
            i = 0;
            this.contar = 0;

            // preencher vetores
            while (leitura.Read())
            {
                
                this.nome[i] = leitura["nome"] + "";
                this.competencia[i] = leitura["competencia"] + "";
                this.codigo[i] = Convert.ToInt32(leitura["codigo"]);
                i++;
                this.contar++; // informar quantos dados tem no banco
            }// fim do while

            leitura.Close(); // fechar leitura
        }// fim preencher vetor

        // consultar tudo
        public string ConsultarTudo()
        {
            PreencherVetor();
            this.msg = "";
            for (i = 0; i < this.contar; i++)
            {
                this.msg += $"\nNome:           {this.nome[i]} " +
                            $"\nCompetencia:    {this.competencia[i]} " +
                            $"\nCódigo:         {this.codigo[i]}\n\n";
            }
            return this.msg;
        }// fim do consultar tudo

        // consultar por matrícula
        public string ConsultarPorMatricula(int numeroMatricula)
        {
            PreencherVetor();
            this.msg = "";
            for (i = 0; i < this.contar; i++)
            {
                if (this.codigo[i] == numeroMatricula)
                {
                    this.msg = $"\nNome:           {this.nome[i]} " +
                               $"\nnCompetencia:   {this.competencia[i]} " +
                               $"\nCódigo:         {this.codigo[i]}\n\n";
                    return this.msg;
                }// fim do if
            }// fim do for
            return "Codigo informada não existe!";
        }// fim do consultar por matrícula

        // consultar nome
        public string ConsultarNome(int codigo)
        {
            PreencherVetor();
            for (i = 0; i < this.contar; i++)
            {
                if (this.codigo[i] == codigo)
                {
                    return this.nome[i];
                }// fim do if
            }// fim do for
            return "Codigo informado não existe!";
        }// fim consultar nome


        // consultar código curso
        public int ConsultarCodigoCurso(int codigo)
        {
            PreencherVetor();
            for (i = 0; i < this.contar; i++)
            {
                if (this.codigo[i] == codigo)
                {
                    return this.codigo[i];
                }// fim do if
            }// fim do for
            return 0;
        }// fim consultar código curso

        // atualizar
        public string Atualizar(int codigo, string campo, string novoDado)
        {
            try
            {
                string query = $"update curso set {campo} = '{novoDado}' where codigo = '{codigo}'";
                MySqlCommand sql = new MySqlCommand(query, this.conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return $"Atualizado com sucesso\n\n {resultado}";
            }
            catch (Exception erro)
            {
                return $"Algo deu errado\n\n {erro}";
            }
        }// fim atualizar

        // deletar
        public string Deletar(int codigo)
        {
            try
            {
                string query = $"delete from curso where codigo = '{codigo}'";
                MySqlCommand sql = new MySqlCommand(query, this.conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return $"Deletado com sucesso\n\n {resultado}";
            }
            catch (Exception erro)
            {
                return $"Algo deu errado\n\n {erro}";
            }
        }// fim do deletar

    }// fim da classe
}// fim do projeto