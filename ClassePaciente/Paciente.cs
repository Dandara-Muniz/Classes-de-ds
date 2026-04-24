using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjetoPaciente
{
    internal class Paciente
    {
        private string nome;
        private string data_nascimento;
        private string sexo;
        private string consulta;

        public Paciente()
        {
            this.nome = null;
            this.data_nascimento = null;
            this.sexo = null;
            this.consulta = null;
        }

        public Paciente(string nome, string data_nascimento, string sexo, string consulta)
        {
            this.nome = nome;
            this.data_nascimento = data_nascimento;
            this.sexo = sexo;
            this.consulta = consulta;
        }

        public string getNome()
        {
            return this.nome;
        }

        public void setNome(string nome)
        {
            this.nome = nome;
        }

        public string getNascimento()
        {
            return this.data_nascimento;
        }

        public void setNascimento(string data_nascimento)
        {
            this.data_nascimento = data_nascimento;
        }

        public string getSexo()
        {
            return this.sexo;
        }

        public void setSexo(string sexo)
        {
            this.sexo = sexo;
        }
        public string getConsulta()
        {
            return this.consulta;
        }

        public void setConsulta(string consulta)
        {
            this.consulta = consulta;
        }
    }
}
