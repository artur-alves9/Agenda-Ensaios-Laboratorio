using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabEnsaios1
{
    internal class Aluno
    {
            
        public string Nome { get; set; }          // nome
        public string Curso { get; set; }         // curso
        public string Matricula { get; set; }     // matricula (string)


        public Aluno() { }
        public Aluno(string nome, string curso, string matricula)
        {
         
            Nome = nome;
            Curso = curso;
            Matricula = matricula;
        }
    }
}
