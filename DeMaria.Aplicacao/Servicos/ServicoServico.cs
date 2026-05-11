using DeMaria.Aplicacao.Abstracoes;
using DeMaria.Aplicacao.DTOs.Cliente;
using DeMaria.Aplicacao.DTOs.Servico;
using DeMaria.Dominio.Entidades;
using DeMaria.Infraestrutura.Repositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeMaria.Aplicacao.Servicos
{
    public class ServicoServico
    {
        private readonly ServicoRepositorio _repositorio;

        public ServicoServico()
        {
            _repositorio = new ServicoRepositorio();
        }

        public Resposta<ServicoResposta> BuscarPorId(ServicoBuscarPorIdRequisicao servicoReq)
        {
            var servico = _repositorio.BuscarPorId(servicoReq.Id);

            if (servico == null)
            {
                return new Resposta<ServicoResposta>
                {
                    Sucesso = false,
                    Mensagem = "Serviço não encontrado!",
                    Valor = null
                };
            }

            return new Resposta<ServicoResposta>
            {
                Sucesso = true,
                Mensagem = "",
                Valor = new ServicoResposta
                {
                    Id = servico.Id,
                    Nome = servico.Nome,
                    ValorBase = servico.ValorBase,
                    PercentualImposto = servico.PercentualImposto,
                    Ativo = servico.Ativo
                }
            };
        }

        public Resposta<ServicoResposta> Incluir(ServicoIncluirRequisicao servicoReq)
        {
            Servico servico = new Servico();

            servico.Nome = servicoReq.Nome.Trim();
            servico.ValorBase = servicoReq.ValorBase;
            servico.PercentualImposto = servicoReq.PercentualImposto;
            servico.Ativo = true;

            var servicoId = _repositorio.Incluir(servico);

            if (servicoId == 0)
            {
                return new Resposta<ServicoResposta>
                {
                    Sucesso = false,
                    Mensagem = "Não foi possível cadastrar o serviço!",
                    Valor = null
                };
            }

            return new Resposta<ServicoResposta>
            {
                Sucesso = true,
                Mensagem = "Serviço cadastrado com sucesso!",
                Valor = new ServicoResposta
                {
                    Id = servicoId,
                    Nome = servico.Nome,
                    ValorBase = servico.ValorBase,
                    PercentualImposto= servico.PercentualImposto,
                    Ativo = servico.Ativo
                }
            };
        }

        public Resposta<ServicoResposta> Alterar(ServicoAlterarRequisicao servicoReq)
        {
            Servico servico = new Servico();

            servico.Id = servicoReq.Id;
            servico.Nome = servicoReq.Nome.Trim();
            servico.ValorBase = servicoReq.ValorBase;
            servico.PercentualImposto = servicoReq.PercentualImposto;
            servico.Ativo = servicoReq.Ativo;

            if (!_repositorio.Alterar(servico))
            {
                return new Resposta<ServicoResposta>
                {
                    Sucesso = false,
                    Mensagem = "Não foi possível alterar o serviço!",
                    Valor = null
                };
            }

            return new Resposta<ServicoResposta>
            {
                Sucesso = true,
                Mensagem = "Serviço alterado com sucesso!",
                Valor = new ServicoResposta
                {
                    Id = servico.Id,
                    Nome = servico.Nome,
                    ValorBase = servico.ValorBase,
                    PercentualImposto = servico.PercentualImposto,
                    Ativo = servico.Ativo
                }
            };
        }

        public Resposta Excluir(ServicoExcluirRequisicao servicoReq)
        {
            if (_repositorio.Excluir(servicoReq.Id))
            {
                return new Resposta
                {
                    Sucesso = true,
                    Mensagem = "Serviço excluído com sucesso!"
                };
            }

            return new Resposta
            {
                Sucesso = false,
                Mensagem = "Não foi possível excluir o serviço!"
            };
        } 
    }
}
