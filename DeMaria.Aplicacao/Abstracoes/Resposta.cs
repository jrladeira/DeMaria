using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeMaria.Aplicacao.Abstracoes
{
    public class Resposta
    {
        public bool Sucesso { get; set; }
        public string Mensagem { get; set; }
    }

    public class Resposta<T> : Resposta
    {
        public T Valor { get; set; }
    }
}
