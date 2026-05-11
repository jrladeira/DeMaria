using DeMaria.Aplicacao.Abstracoes;
using DeMaria.Aplicacao.DTOs.ItemOrdemServico;
using DeMaria.Aplicacao.DTOs.OrdemServico;
using DeMaria.Dominio.Entidades;
using DeMaria.Infraestrutura.Repositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeMaria.Aplicacao.Servicos
{
    public class OrdemServicoServico
    {
        private readonly OrdemServicoRepositorio _repositorio;

        public OrdemServicoServico()
        {
            _repositorio = new OrdemServicoRepositorio();
        }

        public Resposta<OrdemServicoResposta> BuscarPorId(OrdemServicoBuscarPorIdRequisicao ordemServicoReq)
        {
            var ordemServico = _repositorio.BuscarPorId(ordemServicoReq.Id);

            if (ordemServico == null)
            {
                return new Resposta<OrdemServicoResposta>
                {
                    Sucesso = false,
                    Mensagem = "Ordem de serviço não encontrada!",
                    Valor = null
                };
            }

            var resposta = new OrdemServicoResposta
            {
                Id = ordemServico.Id,
                ClienteId = ordemServico.ClienteId,
                DataAbertura = ordemServico.DataAbertura,
                DataConclusao = ordemServico.DataConclusao,
                Status = ordemServico.Status,
                Observacao = ordemServico.Observacao,
                ValorTotal = ordemServico.ValorTotal,
                Versao = ordemServico.Versao,
                ClienteNome = ordemServico.ClienteNome,
                Itens = new List<ItemOrdemServicoResposta>()
            };

            foreach (var item in ordemServico.Itens)
            {
                resposta.Itens.Add(new ItemOrdemServicoResposta
                {
                    Id = item.Id,
                    OrdemServicoId = item.OrdemServicoId,
                    ServicoId = item.ServicoId,
                    Quantidade = item.Quantidade,
                    ValorUnitario = item.ValorUnitario,
                    PercentualImpostoAplicado = item.PercentualImpostoAplicado,
                    ValorTotalItem = item.ValorTotalItem,
                    ServicoNome = item.ServicoNome
                });
            }

            return new Resposta<OrdemServicoResposta>
            {
                Sucesso = true,
                Mensagem = "",
                Valor = resposta
            };
        }

        public Resposta<OrdemServicoResposta> Incluir(OrdemServicoIncluirRequisicao ordemServicoReq)
        {
            var ordemServico = new OrdemServico
            {
                ClienteId = ordemServicoReq.ClienteId,
                DataAbertura = DateTime.Now,
                Status = 0,
                Observacao = ordemServicoReq.Observacao.Trim(),
                Versao = 1,
                ClienteNome = ordemServicoReq.ClienteNome,
                Itens = new List<ItemOrdemServico>()
            };

            foreach (var item in ordemServicoReq.Itens)
            {
                ordemServico.Itens.Add(new ItemOrdemServico
                {
                    ServicoId = item.ServicoId,
                    Quantidade = item.Quantidade,
                    ValorUnitario = item.ValorUnitario,
                    PercentualImpostoAplicado = item.PercentualImpostoAplicado,
                    ValorTotalItem = item.Quantidade * item.ValorUnitario * (1 + item.PercentualImpostoAplicado / 100),
                    ServicoNome = item.ServicoNome
                });
            }

            ordemServico.ValorTotal = ordemServico.Itens.Sum(v => v.ValorTotalItem);

            if (ordemServico.ValorTotal == 0)
            {
                return new Resposta<OrdemServicoResposta>
                {
                    Sucesso = false,
                    Mensagem = "Não foi possível cadastrar a ordem de serviço!\nValor total igual a zero.",
                    Valor = null
                };
            }

            var ordemServicoId = _repositorio.Incluir(ordemServico);

            if (ordemServicoId == 0)
            {
                return new Resposta<OrdemServicoResposta>
                {
                    Sucesso = false,
                    Mensagem = "Não foi possível cadastrar a ordem de serviço!",
                    Valor = null
                };
            }

            var resposta = new OrdemServicoResposta
            {
                Id = ordemServicoId,
                ClienteId = ordemServico.ClienteId,
                DataAbertura = ordemServico.DataAbertura,
                DataConclusao = ordemServico.DataConclusao,
                Status = ordemServico.Status,
                Observacao = ordemServico.Observacao,
                ValorTotal = ordemServico.ValorTotal,
                Versao = ordemServico.Versao,
                ClienteNome = ordemServico.ClienteNome,
                Itens = new List<ItemOrdemServicoResposta>()
            };

            foreach (var item in ordemServico.Itens)
            {
                resposta.Itens.Add(new ItemOrdemServicoResposta
                {
                    Id = item.Id,
                    OrdemServicoId = item.OrdemServicoId,
                    ServicoId = item.ServicoId,
                    Quantidade = item.Quantidade,
                    ValorUnitario = item.ValorUnitario,
                    PercentualImpostoAplicado = item.PercentualImpostoAplicado,
                    ValorTotalItem = item.ValorTotalItem,
                    ServicoNome = item.ServicoNome
                });
            }

            return new Resposta<OrdemServicoResposta>
            {
                Sucesso = true,
                Mensagem = "Ordem de serviço incluída com sucesso!",
                Valor = resposta
            };
        }

        public Resposta<OrdemServicoResposta> Alterar(OrdemServicoAlterarRequisicao ordemServicoReq)
        {
            var ordemServico = new OrdemServico
            {
                Id = ordemServicoReq.Id,
                ClienteId = ordemServicoReq.ClienteId,
                DataAbertura = ordemServicoReq.DataAbertura,
                Status = ordemServicoReq.Status,
                Observacao = ordemServicoReq.Observacao.Trim(),
                Versao = ordemServicoReq.Versao,
                ClienteNome = ordemServicoReq.ClienteNome,
                Itens = new List<ItemOrdemServico>()
            };

            if (ordemServicoReq.Status > 0)
            {
                ordemServico.DataConclusao = DateTime.Now;
            }

            foreach (var item in ordemServicoReq.Itens)
            {
                ordemServico.Itens.Add(new ItemOrdemServico
                {
                    OrdemServicoId = item.OrdemServicoId,
                    ServicoId = item.ServicoId,
                    Quantidade = item.Quantidade,
                    ValorUnitario = item.ValorUnitario,
                    PercentualImpostoAplicado = item.PercentualImpostoAplicado,
                    ValorTotalItem = item.Quantidade * item.ValorUnitario * (1 + item.PercentualImpostoAplicado / 100),
                    ServicoNome = item.ServicoNome
                });
            }

            ordemServico.ValorTotal = ordemServico.Itens.Sum(v => v.ValorTotalItem);

            if (ordemServico.ValorTotal == 0)
            {
                return new Resposta<OrdemServicoResposta>
                {
                    Sucesso = false,
                    Mensagem = "Não foi possível alterar a ordem de serviço!\nValor total igual a zero.",
                    Valor = null
                };
            }

            if (!_repositorio.Alterar(ordemServico))
            {
                return new Resposta<OrdemServicoResposta>
                {
                    Sucesso = false,
                    Mensagem = "Não foi possível alterar a ordem de serviço!",
                    Valor = null
                };
            }

            var resposta = new OrdemServicoResposta
            {
                Id = ordemServico.Id,
                ClienteId = ordemServico.ClienteId,
                DataAbertura = ordemServico.DataAbertura,
                DataConclusao = ordemServico.DataConclusao,
                Status = ordemServico.Status,
                Observacao = ordemServico.Observacao,
                ValorTotal = ordemServico.ValorTotal,
                Versao = ordemServico.Versao++,
                ClienteNome = ordemServico.ClienteNome,
                Itens = new List<ItemOrdemServicoResposta>()
            };

            foreach (var item in ordemServico.Itens)
            {
                resposta.Itens.Add(new ItemOrdemServicoResposta
                {
                    Id = item.Id,
                    OrdemServicoId = item.OrdemServicoId,
                    ServicoId = item.ServicoId,
                    Quantidade = item.Quantidade,
                    ValorUnitario = item.ValorUnitario,
                    PercentualImpostoAplicado = item.PercentualImpostoAplicado,
                    ValorTotalItem = item.ValorTotalItem,
                    ServicoNome = item.ServicoNome
                });
            }

            return new Resposta<OrdemServicoResposta>
            {
                Sucesso = true,
                Mensagem = "Ordem de serviço alterada com sucesso!",
                Valor = resposta
            };
        }

        public Resposta Excluir(OrdemServicoExcluirRequisicao ordemServicoReq)
        {
            if (_repositorio.Excluir(ordemServicoReq.Id, ordemServicoReq.Versao))
            {
                return new Resposta
                {
                    Sucesso = true,
                    Mensagem = "Ordem de serviço excluída com sucesso!"
                };
            }

            return new Resposta
            {
                Sucesso = false,
                Mensagem = "Não foi possível excluir a ordem de serviço!"
            };
        }
    }
}
