using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjetoCarro
{
    internal class Carro
    {
        private string nome;
        private string marca;
        private string cor;
        private string placa;

        public Carro()
        {
            this.nome = null;
            this.placa= null;
            this.cor = null;
            this.marca = null;
        }
        public Carro(string nome, string marca, string cor, string placa)
        {
            this.nome = nome;
            this.marca = marca;
            this.cor = cor;
            this.placa = placa;
        }
        public string getNome()
        {
            return this.nome;
        }
        public void setNome(string nome)
        {
            this.nome = nome;
        }

        public string getMarca() 
        {
            return this.marca;
        }

        public void setMarca(string marca) 
        { 
            this.marca = marca;
        }
        public string getCor()
        {
            return this.cor;
        }

        public void setCor(string cor)
        {
            this.cor = cor;
        }
        public string getPlaca()
        {
            return this.placa;
        }

        public void setPlaca(string placa)
        {
            this.placa = placa;
        }


    }
}
