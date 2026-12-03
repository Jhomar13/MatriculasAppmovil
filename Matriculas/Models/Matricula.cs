using System;
using System.Collections.Generic;
using System.Text;

namespace Matriculas.Models
{
    public class Matricula
    {
        public int Id { get; set; }
        public string Estudiante { get; set; }
        public string Fecha { get; set; }
        public string PeriodoAcademico { get; set; }
    }
}
