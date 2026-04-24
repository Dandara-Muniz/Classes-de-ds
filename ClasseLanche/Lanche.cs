using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjetoLanche
{
    internal class Lanche
    {
        private string nome;
        private string descricao;
        private int tamanho;
        private double valor;

        public Lanche()
        {
            this.nome = null;
            this.descricao = null;
            this.tamanho = 0;
            this.valor = 0;
        }
        public Lanche(string nome, string descricao, int tamanho, double valor)
        {
            this.nome = nome;
            this.descricao = descricao;
            this.tamanho = tamanho;
            this.valor = valor;
        }
        public string getNome()
        {
            return this.nome;
        }
        public void setNome(string nome)
        {
            this.nome = nome;
        }

        public string getDescricao()
        {
            return this.descricao;
        }

        public void setDescricao(string descricao)
        {
            this.descricao = descricao;
        }
        public int getTamanho()
        {
            return this.tamanho;
        }

        public void setTamanho(int tamanho)
        {
            this.tamanho = tamanho;
        }
        public double getValor()
        {
            return this.valor;
        }

        public void setValor(double valor)
        {
            this.valor = valor;
        }


    }
}
