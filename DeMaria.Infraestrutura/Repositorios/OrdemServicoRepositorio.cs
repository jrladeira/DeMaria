using DeMaria.Dominio.Entidades;
using DeMaria.Infraestrutura.Dados;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeMaria.Infraestrutura.Repositorios
{
    public class OrdemServicoRepositorio
    {
        public OrdemServico BuscarPorId(int ordemServicoId)
        {
            string sql = "SELECT o.*, c.nome AS cliente_nome, i.*, s.nome AS servico_nome " +
                         "FROM ordens_servico o " +
                         "INNER JOIN clientes c ON o.cliente_id = c.cliente_id " +
                         "INNER JOIN itens_ordens_servico i ON o.ordem_servico_id = i.ordem_servico_id " +
                         "INNER JOIN servicos s ON i.servico_id = s.servico_id " +
                         "WHERE o.ordem_servico_id = @p_ordem_servico_id;";

            using (var conexaoBd = ConexaoBd.Criar())
            {
                conexaoBd.Open();

                try
                {
                    using (var comando = new NpgsqlCommand(sql, conexaoBd))
                    {
                        comando.Parameters.AddWithValue("p_ordem_servico_id", ordemServicoId);

                        using (var reader = comando.ExecuteReader())
                        {
                            if (!reader.HasRows)
                                return null;

                            var ordemServico = new OrdemServico();

                            reader.Read();

                            ordemServico.Id = reader.GetInt32(0);
                            ordemServico.ClienteId = reader.GetInt32(1);
                            ordemServico.DataAbertura = reader.GetDateTime(2);
                            ordemServico.DataConclusao = reader.IsDBNull(3) ? DateTime.MinValue : reader.GetDateTime(3);
                            ordemServico.Status = reader.GetInt32(4);
                            ordemServico.Observacao = reader.GetString(5);
                            ordemServico.ValorTotal = reader.GetDecimal(6);
                            ordemServico.Versao = reader.GetInt32(7);
                            ordemServico.ClienteNome = reader.GetString(8);
                            ordemServico.Itens = new List<ItemOrdemServico>();

                            do
                            {
                                ordemServico.Itens.Add(new ItemOrdemServico
                                {
                                    Id = reader.GetInt32(9),
                                    OrdemServicoId = reader.GetInt32(10),
                                    ServicoId = reader.GetInt32(11),
                                    Quantidade = reader.GetInt32(12),
                                    ValorUnitario = reader.GetDecimal(13),
                                    PercentualImpostoAplicado = reader.GetDecimal(14),
                                    ValorTotalItem = reader.GetDecimal(15),
                                    ServicoNome = reader.GetString(16)
                                });
                            }
                            while (reader.Read());

                            return ordemServico;
                        }
                    }
                }
                catch
                {
                    return null;
                }
            }
        }

        public int Incluir(OrdemServico ordemServico)
        {
            string sqlOrdem = "INSERT INTO ordens_servico (" +
                              "cliente_id, " +
                              "data_abertura, " +
                              "data_conclusao, " +
                              "status, " +
                              "observacao, " +
                              "valor_total, " +
                              "versao) " +
                              "VALUES (" +
                              "@p_cliente_id, " +
                              "@p_data_abertura, " +
                              "@p_data_conclusao, " +
                              "@p_status, " +
                              "@p_observacao, " +
                              "@p_valor_total, " +
                              "@p_versao) " +
                              "RETURNING ordem_servico_id;";

            string sqlItem = "INSERT INTO itens_ordens_servico (" +
                             "ordem_servico_id, " +
                             "servico_id, " +
                             "quantidade, " +
                             "valor_unitario, " +
                             "percentual_imposto_aplicado, " +
                             "valor_total_item) " +
                             "VALUES (" +
                             "@p_ordem_servico_id, " +
                             "@p_servico_id, " +
                             "@p_quantidade, " +
                             "@p_valor_unitario, " +
                             "@p_percentual_imposto_aplicado, " +
                             "@p_valor_total_item);";

            string sqlHistorico = "INSERT INTO historicos (entidade, registro_id, operacao, data_hora, usuario_id, estado) " +
                                  "VALUES ('OrdemServico', @p_ordem_servico_id, 'INSERT', NOW(), 1, '');";

            using (var conexaoBd = ConexaoBd.Criar())
            {
                conexaoBd.Open();

                using (var transacao = conexaoBd.BeginTransaction())
                {
                    try
                    {
                        int ordemServicoId;

                        using (var comando = new NpgsqlCommand(sqlOrdem, conexaoBd))
                        {
                            comando.Parameters.AddWithValue("p_cliente_id", ordemServico.ClienteId);
                            comando.Parameters.AddWithValue("p_data_abertura", ordemServico.DataAbertura);
                            comando.Parameters.AddWithValue("p_data_conclusao", DBNull.Value);
                            comando.Parameters.AddWithValue("p_status", ordemServico.Status);
                            comando.Parameters.AddWithValue("p_observacao", ordemServico.Observacao);
                            comando.Parameters.AddWithValue("p_valor_total", ordemServico.ValorTotal);
                            comando.Parameters.AddWithValue("p_versao", ordemServico.Versao);

                            ordemServicoId = (int)comando.ExecuteScalar();
                        }

                        using (var comando = new NpgsqlCommand(sqlItem, conexaoBd))
                        {
                            comando.Parameters.AddWithValue("p_ordem_servico_id", 0);
                            comando.Parameters.AddWithValue("p_servico_id", 0);
                            comando.Parameters.AddWithValue("p_quantidade", 0);
                            comando.Parameters.AddWithValue("p_valor_unitario", 0);
                            comando.Parameters.AddWithValue("p_percentual_imposto_aplicado", 0);
                            comando.Parameters.AddWithValue("p_valor_total_item", 0);

                            foreach (var item in ordemServico.Itens)
                            {
                                item.OrdemServicoId = ordemServico.Id;

                                comando.Parameters["p_ordem_servico_id"].Value = item.OrdemServicoId;
                                comando.Parameters["p_servico_id"].Value = item.ServicoId;
                                comando.Parameters["p_quantidade"].Value = item.Quantidade;
                                comando.Parameters["p_valor_unitario"].Value = item.ValorUnitario;
                                comando.Parameters["p_percentual_imposto_aplicado"].Value = item.PercentualImpostoAplicado;
                                comando.Parameters["p_valor_total_item"].Value = item.ValorTotalItem;
                            }
                        }

                        using (var comando = new NpgsqlCommand(sqlHistorico, conexaoBd))
                        {
                            comando.Parameters.AddWithValue("p_ordem_servico_id", ordemServicoId);

                            comando.ExecuteNonQuery();
                        }

                        transacao.Commit();

                        return ordemServicoId;
                    }
                    catch
                    {
                        transacao.Rollback();

                        return 0;
                    }
                }
            }
        }

        public bool Alterar(OrdemServico ordemServico)
        {
            string sqlOrdem = "UPDATE ordens_servico SET " +
                              "cliente_id = @p_cliente_id, " +
                              "data_conclusao = @p_data_conclusao, " +
                              "status = @p_status, " +
                              "observacao = @p_observacao, " +
                              "valor_total = @p_valor_total, " +
                              "versao = versao + 1 " +
                              "WHERE ordem_servico_id = @p_ordem_servico_id " +
                              "AND versao = @p_versao;";

            string sqlItemExcluir = "DELETE FROM itens_ordens_servico " +
                                    "WHERE ordem_servico_id = @p_ordem_servico_id;";

            string sqlItemIncluir = "INSERT INTO itens_ordens_servico (" +
                                    "ordem_servico_id, " +
                                    "servico_id, quantidade, " +
                                    "valor_unitario, " +
                                    "percentual_imposto_aplicado, " +
                                    "valor_total_item) " +
                                    "VALUES (" +
                                    "@p_ordem_servico_id, " +
                                    "@p_servico_id, " +
                                    "@p_quantidade, " +
                                    "@p_valor_unitario, " +
                                    "@p_percentual_imposto_aplicado, " +
                                    "@p_valor_total_item);";

            string sqlHistorico = "INSERT INTO historicos (entidade, registro_id, operacao, data_hora, usuario_id, estado) " +
                                  "VALUES ('OrdemServico', @p_ordem_servico_id, 'UPDATE', NOW(), 1, '');";

            using (var conexaoBd = ConexaoBd.Criar())
            {
                conexaoBd.Open();

                using (var transacao = conexaoBd.BeginTransaction())
                {
                    try
                    {
                        using (var comando = new NpgsqlCommand(sqlOrdem, conexaoBd))
                        {
                            comando.Parameters.AddWithValue("p_ordem_servico_id", ordemServico.Id);
                            comando.Parameters.AddWithValue("p_cliente_id", ordemServico.ClienteId);
                            comando.Parameters.AddWithValue("p_data_conclusao", ordemServico.DataConclusao);
                            comando.Parameters.AddWithValue("p_status", ordemServico.Status);
                            comando.Parameters.AddWithValue("p_observacao", ordemServico.Observacao);
                            comando.Parameters.AddWithValue("p_valor_total", ordemServico.ValorTotal);
                            comando.Parameters.AddWithValue("p_versao", ordemServico.Versao);

                            if (ordemServico.DataConclusao == DateTime.MinValue)
                                comando.Parameters["p_data_conclusao"].Value = DBNull.Value;

                            if (comando.ExecuteNonQuery() < 1)
                            {
                                transacao.Rollback();

                                return false;
                            }

                        }

                        using (var comando = new NpgsqlCommand(sqlItemExcluir, conexaoBd))
                        {
                            comando.Parameters.AddWithValue("p_ordem_servico_id", ordemServico.Id);

                            comando.ExecuteNonQuery();
                        }

                        using (var comando = new NpgsqlCommand(sqlItemIncluir, conexaoBd))
                        {
                            comando.Parameters.AddWithValue("p_ordem_servico_id", 0);
                            comando.Parameters.AddWithValue("p_servico_id", 0);
                            comando.Parameters.AddWithValue("p_quantidade", 0);
                            comando.Parameters.AddWithValue("p_valor_unitario", 0);
                            comando.Parameters.AddWithValue("p_percentual_imposto_aplicado", 0);
                            comando.Parameters.AddWithValue("p_valor_total_item", 0);

                            foreach (var item in ordemServico.Itens)
                            {
                                comando.Parameters["p_ordem_servico_id"].Value = item.OrdemServicoId;
                                comando.Parameters["p_servico_id"].Value = item.ServicoId;
                                comando.Parameters["p_quantidade"].Value = item.Quantidade;
                                comando.Parameters["p_valor_unitario"].Value = item.ValorUnitario;
                                comando.Parameters["p_percentual_imposto_aplicado"].Value = item.PercentualImpostoAplicado;
                                comando.Parameters["p_valor_total_item"].Value = item.ValorTotalItem;

                                comando.ExecuteNonQuery();
                            }
                        }

                        using (var comando = new NpgsqlCommand(sqlHistorico, conexaoBd))
                        {
                            comando.Parameters.AddWithValue("p_ordem_servico_id", ordemServico.Id);

                            comando.ExecuteNonQuery();
                        }

                        transacao.Commit();

                        return true;
                    }
                    catch
                    {
                        transacao.Rollback();

                        return false;
                    }
                }
            }
        }

        public bool Excluir(int ordemServicoId, int versao)
        {
            string sql = "DELETE FROM itens_ordens_servico i " +
                         "USING ordens_servico o " +
                         "WHERE o.ordem_servico_id = i.ordem_servico_id " +
                         "AND o.ordem_servico_id = @p_ordem_servico_id " +
                         "AND o.versao = @p_versao; " +
                         "DELETE FROM ordens_servico " +
                         "WHERE ordem_servico_id = @p_ordem_servico_id " +
                         "AND versao = @p_versao;";

            string sqlHistorico = "INSERT INTO historicos (entidade, registro_id, operacao, data_hora, usuario_id, estado) " +
                                  "VALUES ('OrdemServico', @p_ordem_servico_id, 'DELETE', NOW(), 1, '');";

            using (var conexaoBd = ConexaoBd.Criar())
            {
                conexaoBd.Open();

                using (var transacao = conexaoBd.BeginTransaction())
                {
                    try
                    {
                        using (var comando = new NpgsqlCommand(sql, conexaoBd))
                        {
                            comando.Parameters.AddWithValue("p_ordem_servico_id", ordemServicoId);
                            comando.Parameters.AddWithValue("p_versao", versao);

                            if (comando.ExecuteNonQuery() < 1)
                            {
                                transacao.Rollback();

                                return false;
                            }
                        }

                        using (var comando = new NpgsqlCommand(sqlHistorico, conexaoBd))
                        {
                            comando.Parameters.AddWithValue("p_ordem_servico_id", ordemServicoId);

                            comando.ExecuteNonQuery();
                        }

                        transacao.Commit();

                        return true;
                    }
                    catch
                    {
                        transacao.Rollback();

                        return false;
                    }
                }
            }
        }
    }
}
