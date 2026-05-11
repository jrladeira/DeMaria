using DeMaria.Aplicacao.DTOs.ItemOrdemServico;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeMaria.Aplicacao.DTOs.OrdemServico
{
    public class OrdemServicoResposta
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public DateTime DataAbertura { get; set; }
        public DateTime DataConclusao { get; set; }
        public int Status { get; set; }
        public string Observacao { get; set; }
        public decimal ValorTotal { get; set; }
        public int Versao { get; set; }
        public string ClienteNome { get; set; }
        public List<ItemOrdemServicoResposta> Itens { get; set; }
    }
}
