using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabEnsaios1
{
    internal class AlunoRepository
    {
        public void Cadastrar(Aluno aluno)
        {
            using var conn = DbConnectionFactory.GetOpenConnection();
            using var cmd = new NpgsqlCommand(
                @"INSERT INTO labensaios.alunos (nome, curso, matricula)
                  VALUES (@nome, @curso, @matricula)", (NpgsqlConnection)conn);

            cmd.Parameters.AddWithValue("nome", aluno.Nome);
            cmd.Parameters.AddWithValue("curso", aluno.Curso ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("matricula", aluno.Matricula);
            cmd.ExecuteNonQuery();
        }
        public void ConsultarTodosEExibir(ListView lvAlunos)
        {
            // Limpa a ListView antes de preencher de novo
            lvAlunos.Items.Clear();

            using var conn = DbConnectionFactory.GetOpenConnection();
            using var cmd = new NpgsqlCommand(
                @"SELECT id_aluno, nome
          FROM labensaios.alunos
          ORDER BY nome", (NpgsqlConnection)conn);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var id = reader.GetInt32(0);
                var nome = reader.GetString(1);

                // Cria um item com ID na primeira coluna
                var item = new ListViewItem(id.ToString());
                // Adiciona o nome como sub-item
                item.SubItems.Add(nome);

                lvAlunos.Items.Add(item);
            }
        }

        public void Excluir(int id)
        {
            using var conn = DbConnectionFactory.GetOpenConnection();
            using var cmd = new NpgsqlCommand(@"delete from labensaios.alunos where id_aluno=@id;",(NpgsqlConnection)conn);
            cmd.Parameters.AddWithValue("id", id);
            cmd.ExecuteNonQuery();
        }

        public void Alterar(int id, string nome, string curso, string matricula)
        {
            using var conn = DbConnectionFactory.GetOpenConnection();
            using var cmd = new NpgsqlCommand(@"
        UPDATE labensaios.alunos
               SET nome   = COALESCE(@nome, nome),
               curso = COALESCE(@curso,curso),
               matricula = COALESCE(@matricula, curso)
         WHERE id_aluno = @id", (NpgsqlConnection)conn);
            cmd.Parameters.AddWithValue("nome", string.IsNullOrWhiteSpace(nome) ? DBNull.Value : nome);
            cmd.Parameters.AddWithValue("curso", string.IsNullOrWhiteSpace(curso) ? DBNull.Value : curso);
            cmd.Parameters.AddWithValue("matricula", string.IsNullOrWhiteSpace(matricula) ? DBNull.Value : matricula);
            cmd.Parameters.AddWithValue("id", id);
            cmd.ExecuteNonQuery();
        }

    }
}
