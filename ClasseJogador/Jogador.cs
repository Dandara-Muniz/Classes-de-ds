using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjetoJogador
{
    internal class Jogador
    {
        private string nome;
        private string time;
        private string empresario;
        private int salario;

        public Jogador()
        {
            this.nome = null;
            this.time = null;
            this.empresario = null;
            this.salario = 0;
        }

        public Jogador(string nome, string time, string empresario, int salario)
        {
            this.nome = nome;
            this.time = time;
            this.empresario = empresario;
            this.salario = salario;
        }

        public string getNome()
        {
            return this.nome;
        }

        public void setNome(string nome)
        {
            this.nome = nome;
        }

        public string getTime()
        {
            return this.time;
        }

        public void setTime(string time)
        {
            this.time = time;
        }

        public string getEmpresario()
        {
            return this.time;
        }

        public void setEmpresario(string empresario)
        {
            this.empresario = empresario;
        }
        public int getSalario()
        {
            return this.salario;
        }

        public void setSalario(int salario)
        {
            this.salario = salario;
        }
    }
}
