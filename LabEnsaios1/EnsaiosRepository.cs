using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LabEnsaios1
{
    internal class EnsaiosRepository
    {
        public void CadastrarEnsaio(DateTime data,
                            TimeSpan horaInicio,
                            TimeSpan horaFim,
                            int idAluno,
                            int idEquipamento,
                            string descricao)
        {
            if (ExisteConflito(idEquipamento, data, horaInicio, horaFim))
                throw new InvalidOperationException(
                    "Já existe um ensaio agendado para esse equipamento nesse horário.");

            using var conn = DbConnectionFactory.GetOpenConnection();
            using var cmd = new NpgsqlCommand(@"
        INSERT INTO labensaios.ensaios
            (id_aluno, id_equipamento, data_ensaio, descricao, inicio_ensaio, fim_ensaio)
        VALUES ( @aluno, @equip, @data, @descricao, @inicio, @fim)
    ", (NpgsqlConnection)conn);
            cmd.Parameters.AddWithValue("aluno", idAluno);
            cmd.Parameters.AddWithValue("equip", idEquipamento);
            cmd.Parameters.AddWithValue("data", data.Date);
            cmd.Parameters.AddWithValue("descricao", descricao);
            cmd.Parameters.AddWithValue("inicio", horaInicio);
            cmd.Parameters.AddWithValue("fim", horaFim);
            
            cmd.ExecuteNonQuery();
        }
        public bool ExisteConflito(int idEquipamento, DateTime data,
                           TimeSpan inicio, TimeSpan fim,
                           int? idEnsaioIgnorar = null)
        {
            using var conn = DbConnectionFactory.GetOpenConnection();
            using var cmd = new NpgsqlCommand(@"
SELECT COUNT(*) 
FROM labensaios.ensaios
WHERE id_equipamento = @idEquipamento
  AND data_ensaio    = @data
  AND (
        (@inicio < fim_ensaio AND @fim > inicio_ensaio)
      )
  " + (idEnsaioIgnorar.HasValue ? "AND id_ensaio <> @idEnsaio" : ""),
            (NpgsqlConnection)conn);

            cmd.Parameters.AddWithValue("@idEquipamento", idEquipamento);
            cmd.Parameters.AddWithValue("@data", data.Date);
            cmd.Parameters.AddWithValue("@inicio", inicio);
            cmd.Parameters.AddWithValue("@fim", fim);

            if (idEnsaioIgnorar.HasValue)
                cmd.Parameters.AddWithValue("@idEnsaio", idEnsaioIgnorar.Value);

            var count = (long)cmd.ExecuteScalar();
            return count > 0;
        }


        public void AtualizarListView(ListView lvEnsaios)
        {
            // Limpa antes de recarregar
            lvEnsaios.Items.Clear();

            using var conn = DbConnectionFactory.GetOpenConnection();
            using var cmd = new NpgsqlCommand(@"
        SELECT e.id_ensaio,
               e.data_ensaio,
               e.inicio_ensaio,
               e.fim_ensaio,
               eq.nome_equipamento AS equipamento,
               a.nome  AS aluno
        FROM labensaios.ensaios e
        JOIN labensaios.equipamentos eq ON e.id_equipamento = eq.id_equipamento
        JOIN labensaios.alunos       a  ON e.id_aluno      = a.id_aluno
        ORDER BY e.data_ensaio, e.inicio_ensaio
    ", (NpgsqlConnection)conn);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var id = reader.GetInt32(0);
                var data = reader.GetDateTime(1).ToShortDateString();
                var inicio = reader.GetTimeSpan(2).ToString(@"hh\:mm");
                var fim = reader.GetTimeSpan(3).ToString(@"hh\:mm");
                var equipamento = reader.GetString(4);
                var aluno = reader.GetString(5);

                var item = new ListViewItem(id.ToString());     // Coluna 0: ID
                item.SubItems.Add(equipamento);                 // Coluna 1: Equipamento
                item.SubItems.Add(data);                        // Coluna 2: Data
                item.SubItems.Add(inicio);                      // Coluna 3: Início
                item.SubItems.Add(fim);                         // Coluna 4: Fim
                item.SubItems.Add(aluno);                       // Coluna 5: Aluno

                lvEnsaios.Items.Add(item);
            }
        }
        public void Excluir(int id)
        {
            using var conn = DbConnectionFactory.GetOpenConnection();
            using var cmd = new NpgsqlCommand(@"delete from labensaios.ensaios where id_ensaio=@id;", (NpgsqlConnection)conn);
            cmd.Parameters.AddWithValue("id", id);
            cmd.ExecuteNonQuery();
        }
        public void AlterarEnsaio(
    int idEnsaio,
    int idAluno,
    int idEquipamento,
    DateTime dataEnsaio,
    string descricao,
    TimeSpan inicio,
    TimeSpan fim)
        {
            if (ExisteConflito(idEquipamento, dataEnsaio, inicio, fim,idEnsaio))
                throw new InvalidOperationException(
                    "Já existe um ensaio agendado para esse equipamento nesse horário.");
            using var conn = DbConnectionFactory.GetOpenConnection();
            using var cmd = new NpgsqlCommand(@"
UPDATE labensaios.ensaios
   SET id_aluno      = @idAluno,
       id_equipamento= @idEquipamento,
       data_ensaio   = @dataEnsaio,
       descricao     = @descricao,
       inicio_ensaio = @inicio,
       fim_ensaio    = @fim
 WHERE id_ensaio     = @idEnsaio;", (NpgsqlConnection)conn);

            cmd.Parameters.AddWithValue("@idAluno", idAluno);
            cmd.Parameters.AddWithValue("@idEquipamento", idEquipamento);
            cmd.Parameters.AddWithValue("@dataEnsaio", dataEnsaio.Date);
            cmd.Parameters.AddWithValue("@descricao", descricao ?? string.Empty);
            cmd.Parameters.AddWithValue("@inicio", inicio);
            cmd.Parameters.AddWithValue("@fim", fim);
            cmd.Parameters.AddWithValue("@idEnsaio", idEnsaio);

            cmd.ExecuteNonQuery();
        }





    }
}
