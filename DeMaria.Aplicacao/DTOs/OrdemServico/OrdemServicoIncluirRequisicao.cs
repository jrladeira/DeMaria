using DeMaria.Aplicacao.DTOs.ItemOrdemServico;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeMaria.Aplicacao.DTOs.OrdemServico
{
    public class OrdemServicoIncluirRequisicao
    {
        public int ClienteId { get; set; }
        public string Observacao { get; set; }
        public string ClienteNome { get; set; }
        public List<ItemOrdemServicoIncluirRequisicao> Itens { get; set; }
    }
}
