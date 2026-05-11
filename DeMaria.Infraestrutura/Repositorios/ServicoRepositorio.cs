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
    public class ServicoRepositorio
    {
        public Servico BuscarPorId(int servicoId)
        {
            string sql = "SELECT * FROM servicos WHERE servico_id = @p_servico_id;";

            using (var conexaoBd = ConexaoBd.Criar())
            {
                conexaoBd.Open();

                try
                {
                    using (var comando = new NpgsqlCommand(sql, conexaoBd))
                    {
                        comando.Parameters.AddWithValue("p_servico_id", servicoId);

                        using (var reader = comando.ExecuteReader())
                        {
                            if (!reader.HasRows)
                                return null;

                            reader.Read();

                            return new Servico
                            {
                                Id = reader.GetInt32(0),
                                Nome = reader.GetString(1),
                                ValorBase = reader.GetDecimal(2),
                                PercentualImposto = reader.GetDecimal(3),
                                Ativo = reader.GetBoolean(4)
                            };
                        }
                    }
                }
                catch
                {
                    return null;
                }
            }
        }

        public int Incluir(Servico servico)
        {
            string sql = "INSERT INTO servicos (nome, valor_base, percentual_imposto, ativo) " +
                         "VALUES (@p_nome, @p_valor_base, @p_percentual_imposto, @p_ativo) " +
                         "RETURNING servico_id;";

            string sqlHistorico = "INSERT INTO historicos (entidade, registro_id, operacao, data_hora, usuario_id, estado) " +
                                  "VALUES ('Servico', @p_servico_id, 'INSERT', NOW(), 1, '');";

            using (var conexaoBd = ConexaoBd.Criar())
            {
                conexaoBd.Open();

                using (var transacao = conexaoBd.BeginTransaction())
                {
                    try
                    {
                        int servicoId;

                        using (var comando = new NpgsqlCommand(sql, conexaoBd))
                        {
                            comando.Parameters.AddWithValue("p_nome", servico.Nome);
                            comando.Parameters.AddWithValue("p_valor_base", servico.ValorBase);
                            comando.Parameters.AddWithValue("p_percentual_imposto", servico.PercentualImposto);
                            comando.Parameters.AddWithValue("p_ativo", servico.Ativo);

                            servicoId = (int)comando.ExecuteScalar();
                        }

                        using (var comando = new NpgsqlCommand(sqlHistorico, conexaoBd))
                        {
                            comando.Parameters.AddWithValue("p_servico_id", servicoId);

                            comando.ExecuteNonQuery();
                        }

                        transacao.Commit();

                        return servicoId;
                    }
                    catch
                    {
                        transacao.Rollback();

                        return 0;
                    }
                }
            }
        }

        public bool Alterar(Servico servico)
        {
            string sql = "UPDATE servicos SET " +
                         "nome = @p_nome, " +
                         "valor_base = @p_valor_base, " +
                         "percentual_imposto = @p_percentual_imposto, " +
                         "ativo = @p_ativo " +
                         "WHERE servico_id = @p_servico_id;";

            string sqlHistorico = "INSERT INTO historicos (entidade, registro_id, operacao, data_hora, usuario_id, estado) " +
                                  "VALUES ('Servico', @p_servico_id, 'UPDATE', NOW(), 1, '');";

            using (var conexaoBd = ConexaoBd.Criar())
            {
                conexaoBd.Open();

                using (var transacao = conexaoBd.BeginTransaction())
                {
                    try
                    {
                        using (var comando = new NpgsqlCommand(sql, conexaoBd))
                        {
                            comando.Parameters.AddWithValue("p_servico_id", servico.Id);
                            comando.Parameters.AddWithValue("p_nome", servico.Nome);
                            comando.Parameters.AddWithValue("p_valor_base", servico.ValorBase);
                            comando.Parameters.AddWithValue("p_percentual_imposto", servico.PercentualImposto);
                            comando.Parameters.AddWithValue("p_ativo", servico.Ativo);

                            comando.ExecuteNonQuery();
                        }

                        using (var comando = new NpgsqlCommand(sqlHistorico, conexaoBd))
                        {
                            comando.Parameters.AddWithValue("p_servico_id", servico.Id);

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

        public bool Excluir(int servicoId)
        {
            string sql = "DELETE FROM servicos WHERE servico_id = @p_servico_id;";

            string sqlHistorico = "INSERT INTO historicos (entidade, registro_id, operacao, data_hora, usuario_id, estado) " +
                                  "VALUES ('Servico', @p_servico_id, 'DELETE', NOW(), 1, '');";

            using (var conexaoBd = ConexaoBd.Criar())
            {
                conexaoBd.Open();

                using (var transacao = conexaoBd.BeginTransaction())
                {
                    try
                    {
                        using (var comando = new NpgsqlCommand(sql, conexaoBd))
                        {
                            comando.Parameters.AddWithValue("p_servico_id", servicoId);

                            comando.ExecuteNonQuery();
                        }

                        using (var comando = new NpgsqlCommand(sqlHistorico, conexaoBd))
                        {
                            comando.Parameters.AddWithValue("p_servico_id", servicoId);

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
