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
    public class ClienteRepositorio
    {
        public Cliente BuscarPorId(int clienteId)
        {
            string sql = "SELECT * FROM clientes WHERE cliente_id = @p_cliente_id;";

            using (var conexaoBd = ConexaoBd.Criar())
            {
                conexaoBd.Open();

                try
                {
                    using (var comando = new NpgsqlCommand(sql, conexaoBd))
                    {
                        comando.Parameters.AddWithValue("p_cliente_id", clienteId);

                        using (var reader = comando.ExecuteReader())
                        {
                            if (!reader.HasRows)
                                return null;

                            reader.Read();

                            return new Cliente
                            {
                                Id = reader.GetInt32(0),
                                Nome = reader.GetString(1),
                                Documento = reader.GetString(2),
                                Tipo = reader.GetChar(3),
                                Email = reader.GetString(4),
                                Telefone = reader.GetString(5),
                                DataCadastro = reader.GetDateTime(6),
                                Ativo = reader.GetBoolean(7)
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

        public int Incluir(Cliente cliente)
        {
            string sql = "INSERT INTO clientes (nome, documento, tipo, email, telefone, data_cadastro, ativo) " +
                         "VALUES (@p_nome, @p_documento, @p_tipo, @p_email, @p_telefone, @p_data_cadastro, @p_ativo) " +
                         "RETURNING cliente_id;";

            string sqlHistorico = "INSERT INTO historicos (entidade, registro_id, operacao, data_hora, usuario_id, estado) " +
                                  "VALUES ('Cliente', @p_cliente_id, 'INSERT', NOW(), 1, '');";

            using (var conexaoBd = ConexaoBd.Criar())
            {
                conexaoBd.Open();

                using (var transacao = conexaoBd.BeginTransaction())
                {
                    try
                    {
                        int clienteId;

                        using (var comando = new NpgsqlCommand(sql, conexaoBd))
                        {
                            comando.Parameters.AddWithValue("p_nome", cliente.Nome);
                            comando.Parameters.AddWithValue("p_documento", cliente.Documento);
                            comando.Parameters.AddWithValue("p_tipo", cliente.Tipo);
                            comando.Parameters.AddWithValue("p_email", cliente.Email);
                            comando.Parameters.AddWithValue("p_telefone", cliente.Telefone);
                            comando.Parameters.AddWithValue("p_data_cadastro", cliente.DataCadastro);
                            comando.Parameters.AddWithValue("p_ativo", cliente.Ativo);

                            clienteId = (int)comando.ExecuteScalar();
                        }

                        using (var comando = new NpgsqlCommand(sqlHistorico, conexaoBd))
                        {
                            comando.Parameters.AddWithValue("p_cliente_id", clienteId);

                            comando.ExecuteNonQuery();
                        }

                        transacao.Commit();

                        return clienteId;
                    }
                    catch
                    {
                        transacao.Rollback();

                        return 0;
                    }
                }
            }
        }

        public bool Alterar(Cliente cliente)
        {
            string sql = "UPDATE clientes SET " +
                         "nome = @p_nome, " +
                         "documento = @p_documento, " +
                         "tipo = @p_tipo, " +
                         "email = @p_email, " +
                         "telefone = @p_telefone, " +
                         "ativo = @p_ativo " +
                         "WHERE cliente_id = @p_cliente_id;";

            string sqlHistorico = "INSERT INTO historicos (entidade, registro_id, operacao, data_hora, usuario_id, estado) " +
                                  "VALUES ('Cliente', @p_cliente_id, 'UPDATE', NOW(), 1, '');";

            using (var conexaoBd = ConexaoBd.Criar())
            {
                conexaoBd.Open();

                using (var transacao = conexaoBd.BeginTransaction())
                {
                    try
                    {
                        using (var comando = new NpgsqlCommand(sql, conexaoBd))
                        {
                            comando.Parameters.AddWithValue("p_cliente_id", cliente.Id);
                            comando.Parameters.AddWithValue("p_nome", cliente.Nome);
                            comando.Parameters.AddWithValue("p_documento", cliente.Documento);
                            comando.Parameters.AddWithValue("p_tipo", cliente.Tipo);
                            comando.Parameters.AddWithValue("p_email", cliente.Email);
                            comando.Parameters.AddWithValue("p_telefone", cliente.Telefone);
                            comando.Parameters.AddWithValue("p_ativo", cliente.Ativo);

                            comando.ExecuteNonQuery();
                        }

                        using (var comando = new NpgsqlCommand(sqlHistorico, conexaoBd))
                        {
                            comando.Parameters.AddWithValue("p_cliente_id", cliente.Id);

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

        public bool Excluir(int clienteId)
        {
            string sql = "DELETE FROM clientes WHERE cliente_id = @p_cliente_id;";

            string sqlHistorico = "INSERT INTO historicos (entidade, registro_id, operacao, data_hora, usuario_id, estado) " +
                                  "VALUES ('Cliente', @p_cliente_id, 'DELETE', NOW(), 1, '');";

            using (var conexaoBd = ConexaoBd.Criar())
            {
                conexaoBd.Open();

                using (var transacao = conexaoBd.BeginTransaction())
                {
                    try
                    {
                        using (var comando = new NpgsqlCommand(sql, conexaoBd))
                        {
                            comando.Parameters.AddWithValue("p_cliente_id", clienteId);

                            comando.ExecuteNonQuery();
                        }

                        using (var comando = new NpgsqlCommand(sqlHistorico, conexaoBd))
                        {
                            comando.Parameters.AddWithValue("p_cliente_id", clienteId);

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
