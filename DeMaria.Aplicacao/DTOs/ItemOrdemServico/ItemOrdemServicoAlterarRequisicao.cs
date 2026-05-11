using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeMaria.Aplicacao.DTOs.ItemOrdemServico
{
    public class ItemOrdemServicoAlterarRequisicao
    {
        public int OrdemServicoId { get; set; }
        public int ServicoId { get; set; }
        public int Quantidade { get; set; }
        public decimal ValorUnitario { get; set; }
        public decimal PercentualImpostoAplicado { get; set; }
        public string ServicoNome { get; set; }
    }
}
