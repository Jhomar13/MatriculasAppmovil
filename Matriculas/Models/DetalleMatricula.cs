using System;
using System.Collections.Generic;
using System.Text;

namespace Matriculas.Models
{
    public class DetalleMatricula
    {
        public int Id { get; set; }
        public int MatriculaId { get; set; }
        public string NombreMateria { get; set; }
        public int Creditos { get; set; }
        public int Nivel { get; set; }
    }
}
