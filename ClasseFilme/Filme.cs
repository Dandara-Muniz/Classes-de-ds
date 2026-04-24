using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjetoFilme
{
    internal class Filme
    {
            private string nome;
            private int duracao;
            private string autor;
            private string ator;

            public Filme()
            {
                this.nome = null;
                this.autor = null;
                this.ator = null;
                this.duracao = 0;
            }
            public Filme(string nome, string autor, string ator, int duracao )
            {
                this.nome = nome;
                this.autor = autor;
                this.ator = ator;
                this.duracao = duracao;
            }
            public string getNome()
            {
                return this.nome;
            }
            public void setNome(string nome)
            {
                this.nome = nome;
            }

            public string getAutor()
            {
                return this.autor;
            }

            public void setAutor(string autor)
            {
                this.autor = autor;
            }
            public string getAtor()
            {
                return this.ator;
            }

            public void setAtor(string ator)
            {
                this.ator = ator;
            }
            public int getDuracao()
            {
                return this.duracao;
            }

            public void setDuracao(int duracao)
            {
                this.duracao = duracao;
            }


        }
    }