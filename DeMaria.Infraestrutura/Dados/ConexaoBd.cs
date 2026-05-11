using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeMaria.Infraestrutura.Dados
{
    public static class ConexaoBd
    {
        private static readonly string connectionString = "Host=localhost;Username=postgres;Password=q1w2e3r4t5;Database=demaria";

        public static NpgsqlConnection Criar()
        {
            return new NpgsqlConnection(connectionString);
        }
    }
}
