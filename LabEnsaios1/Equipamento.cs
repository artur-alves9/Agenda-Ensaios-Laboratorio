using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabEnsaios1
{
    internal class Equipamento
    {

        public string NomeEquipamento { get; set; }   
        public string Localizacao { get; set; }      
        public string Status { get; set; }            // disponível, manutenção, reservado

       

        public Equipamento(string nome, string localizacao, string status)
        {
            NomeEquipamento = nome;
            Localizacao = localizacao;
            Status = status;
        }
    }
}
