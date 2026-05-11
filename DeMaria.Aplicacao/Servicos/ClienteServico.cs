using DeMaria.Aplicacao.Abstracoes;
using DeMaria.Aplicacao.DTOs.Cliente;
using DeMaria.Dominio.Entidades;
using DeMaria.Infraestrutura.Repositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeMaria.Aplicacao.Servicos
{
    public class ClienteServico
    {
        private readonly ClienteRepositorio _repositorio;

        public ClienteServico()
        {
            _repositorio = new ClienteRepositorio();
        }

        public Resposta<ClienteResposta> BuscarPorId(ClienteBuscarPorIdRequisicao clienteReq)
        {
            var cliente = _repositorio.BuscarPorId(clienteReq.Id);

            if (cliente == null)
            {
                return new Resposta<ClienteResposta>
                {
                    Sucesso = false,
                    Mensagem = "Cliente não encontrado!",
                    Valor = null
                };
            }

            return new Resposta<ClienteResposta>
            {
                Sucesso = true,
                Mensagem = "",
                Valor = new ClienteResposta
                {
                    Id = cliente.Id,
                    Nome = cliente.Nome,
                    Documento = cliente.Documento,
                    Tipo = cliente.Tipo,
                    Email = cliente.Email,
                    Telefone = cliente.Telefone,
                    DataCadastro = cliente.DataCadastro,
                    Ativo = cliente.Ativo
                }
            };
        }

        public Resposta<ClienteResposta> Incluir(ClienteIncluirRequisicao clienteReq)
        {
            var cliente = new Cliente();

            cliente.Nome = clienteReq.Nome.Trim();
            cliente.Documento = clienteReq.Documento.Trim();
            cliente.Tipo = clienteReq.Tipo;
            cliente.Email = clienteReq.Email.Trim();
            cliente.Telefone = clienteReq.Telefone.Trim();
            cliente.DataCadastro = DateTime.Now;
            cliente.Ativo = true;

            var clienteId = _repositorio.Incluir(cliente);

            if (clienteId == 0)
            {
                return new Resposta<ClienteResposta>
                {
                    Sucesso = false,
                    Mensagem = "Não foi possível cadastrar o cliente!",
                    Valor = null
                };
            }

            return new Resposta<ClienteResposta>
            {
                Sucesso = true,
                Mensagem = "Cliente cadastrado com sucesso!",
                Valor = new ClienteResposta
                {
                    Id = clienteId,
                    Nome = cliente.Nome,
                    Documento = cliente.Documento,
                    Tipo = cliente.Tipo,
                    Email = cliente.Email,
                    Telefone = cliente.Telefone,
                    DataCadastro = cliente.DataCadastro,
                    Ativo = cliente.Ativo
                }
            };
        }

        public Resposta<ClienteResposta> Alterar(ClienteAlterarRequisicao clienteReq)
        {
            Cliente cliente = new Cliente();

            cliente.Id = clienteReq.Id;
            cliente.Nome = clienteReq.Nome.Trim();
            cliente.Documento = clienteReq.Documento.Trim();
            cliente.Tipo = clienteReq.Tipo;
            cliente.Email = clienteReq.Email.Trim();
            cliente.Telefone = clienteReq.Telefone.Trim();
            cliente.DataCadastro = clienteReq.DataCadastro;
            cliente.Ativo = clienteReq.Ativo;

            if (!_repositorio.Alterar(cliente))
            {
                return new Resposta<ClienteResposta>
                {
                    Sucesso = false,
                    Mensagem = "Não foi possível alterar o cliente!",
                    Valor = null
                };
            }

            return new Resposta<ClienteResposta>
            {
                Sucesso = true,
                Mensagem = "Cliente alterado com sucesso!",
                Valor = new ClienteResposta
                {
                    Id = cliente.Id,
                    Nome = cliente.Nome,
                    Documento = cliente.Documento,
                    Tipo = cliente.Tipo,
                    Email = cliente.Email,
                    Telefone = cliente.Telefone,
                    DataCadastro = cliente.DataCadastro,
                    Ativo = cliente.Ativo
                }
            };
        }

        public Resposta Excluir(ClienteExcluirRequisicao clienteReq)
        {
            if (_repositorio.Excluir(clienteReq.Id))
            {
                return new Resposta
                {
                    Sucesso = true,
                    Mensagem = "Cliente excluído com sucesso!"
                };
            }

            return new Resposta
            {
                Sucesso = false,
                Mensagem = "Não foi possível excluir o cliente!"
            };
        } 
    }
}
