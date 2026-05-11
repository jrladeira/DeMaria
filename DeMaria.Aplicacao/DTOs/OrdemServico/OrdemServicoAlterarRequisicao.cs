using DeMaria.Aplicacao.DTOs.ItemOrdemServico;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeMaria.Aplicacao.DTOs.OrdemServico
{
    public class OrdemServicoAlterarRequisicao
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public DateTime DataAbertura { get; set; }
        public int Status { get; set; }
        public string Observacao { get; set; }
        public int Versao { get; set; }
        public string ClienteNome { get; set; }
        public List<ItemOrdemServicoAlterarRequisicao> Itens { get; set; }
    }
}
