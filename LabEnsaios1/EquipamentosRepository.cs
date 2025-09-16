using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;

namespace LabEnsaios1
{
    internal class EquipamentosRepository
    {
        public void Cadastrar(Equipamento equipamento)
        {
            using var conn = DbConnectionFactory.GetOpenConnection();
            using var cmd = new NpgsqlCommand(
                @"INSERT INTO labensaios.equipamentos (nome_equipamento, localizacao, status)
                  VALUES (@nome_equipamento, @localizacao, @status)", (NpgsqlConnection)conn);

            cmd.Parameters.AddWithValue("nome_equipamento", equipamento.NomeEquipamento);
            cmd.Parameters.AddWithValue("localizacao", equipamento.Localizacao ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("status", equipamento.Status);
            cmd.ExecuteNonQuery();
        }
        public void ConsultarTodosEExibir(ListView lvEquipamentos)
        {
            // Limpa a ListView antes de preencher de novo
            lvEquipamentos.Items.Clear();

            using var conn = DbConnectionFactory.GetOpenConnection();
            using var cmd = new NpgsqlCommand(
                @"SELECT id_equipamento, nome_equipamento, status
          FROM labensaios.equipamentos
          ORDER BY nome_equipamento", (NpgsqlConnection)conn);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var id = reader.GetInt32(0);
                var nome = reader.GetString(1);
                var status = reader.GetString(2);

                // Cria o item com ID na primeira coluna
                var item = new ListViewItem(id.ToString());
                // Nome como sub-item
                item.SubItems.Add(nome);
                // Status como sub-item
                item.SubItems.Add(status);

                lvEquipamentos.Items.Add(item);
            }
        }

        public void AlterarEquipamento(int id, string novoNome, string novoStatus, string local)
        {
            using var conn = DbConnectionFactory.GetOpenConnection();
            using var cmd = new NpgsqlCommand(@"
        UPDATE labensaios.equipamentos
               SET nome_equipamento   = COALESCE(@nome, nome_equipamento),
               localizacao = COALESCE(@local,localizacao),
               status = COALESCE(@status, status)
         WHERE id_equipamento = @id", (NpgsqlConnection)conn);

            cmd.Parameters.AddWithValue("nome", string.IsNullOrWhiteSpace(novoNome) ? DBNull.Value : novoNome);
            cmd.Parameters.AddWithValue("local", string.IsNullOrWhiteSpace(local) ? DBNull.Value : local);
            cmd.Parameters.AddWithValue("status", string.IsNullOrWhiteSpace(novoStatus) ? DBNull.Value : novoStatus);
            cmd.Parameters.AddWithValue("id", id);
            

            int rows = cmd.ExecuteNonQuery();

            if (rows == 0)
                throw new InvalidOperationException(
                    $"Nenhum equipamento com ID {id} foi encontrado.");
        }
        public void Excluir(int id)
        {
            using var conn = DbConnectionFactory.GetOpenConnection();
            using var cmd = new NpgsqlCommand(@"delete from labensaios.equipamentos where id_equipamento=@id;", (NpgsqlConnection)conn);
            cmd.Parameters.AddWithValue("id", id);
            cmd.ExecuteNonQuery();
        }



    }
}
