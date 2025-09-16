using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabEnsaios1
{
    internal class Ensaios
    {

        public int IdAluno { get; set; }             // FK para Aluno
        public int IdEquipamento { get; set; }       // FK para Equipamento
        public DateTime DataEnsaio { get; set; }     // data_ensaio
        public string Descricao { get; set; }        // descrição opcional
        public DateTime InicioEnsaio { get; set; }   // inicio_ensaio
        public DateTime FimEnsaio { get; set; }      // fim_ensaio

        public Ensaios() { }

        public Ensaios(int idAluno, int idEquipamento,
                      DateTime data, string descricao,
                      DateTime inicio, DateTime fim)
        {
            IdAluno = idAluno;
            IdEquipamento = idEquipamento;
            DataEnsaio = data;
            Descricao = descricao;
            InicioEnsaio = inicio;
            FimEnsaio = fim;
        }

    }
}
