using Matriculas.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Dapper;
using Microsoft.Data.Sqlite;

namespace Matriculas.Data
{
    internal class Matriculas
    {
        private SqliteConnection SqliteConnection;

        public Matriculas(string nombreBdd)
        {
            string rutaBdd = System.IO.Path
                                .Combine(Environment.GetFolderPath(
                                            Environment.SpecialFolder.LocalApplicationData),
                                            nombreBdd
                                );

            string cadenaConexion = $"Data Source={rutaBdd}";
            SqliteConnection = new SqliteConnection(cadenaConexion);
            SqliteConnection.Open();
            SqliteConnection.Execute("PRAGMA foreign_keys = ON;");
            string sql = @"CREATE TABLE IF NOT EXISTS Matriculas (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Estudiante TEXT NOT NULL,
                            Fecha TEXT NOT NULL,
                            PeriodoAcademico TEXT NOT NULL
                        );";

            SqliteConnection.Execute(sql);
        }

        public Matricula Insertar(Matricula matricula)
        {
            string sql = @"INSERT INTO Matriculas
                           (Estudiante, Fecha, PeriodoAcademico)
                           VALUES (@Estudiante, @Fecha, @PeriodoAcademico);

                           SELECT last_insert_rowid();";

            int nuevoId = SqliteConnection.ExecuteScalar<int>(sql, matricula);

            matricula.Id = nuevoId;

            return matricula;
        }

        public List<Matricula> Leer()
        {
            string sql = @"SELECT * FROM Matriculas;";

            return SqliteConnection.Query<Matricula>(sql).AsList();
        }

        public Matricula LeerPorId(int id)
        {
            string sql = @"SELECT * FROM Matriculas
                           WHERE Id = @Id;";

            return SqliteConnection.QueryFirstOrDefault<Matricula>(
                sql, new { Id = id });
        }

        public bool Actualizar(Matricula matricula)
        {
            string sql = @"UPDATE Matriculas
                           SET Estudiante = @Estudiante,
                               Fecha = @Fecha,
                               PeriodoAcademico = @PeriodoAcademico
                           WHERE Id = @Id;";

            return SqliteConnection.Execute(sql, matricula) > 0;
        }

        public bool Eliminar(int id)
        {
            string sql = @"DELETE FROM Matriculas
                           WHERE Id = @Id;";

            return SqliteConnection.Execute(sql, new { Id = id }) > 0;
        }

    }
}
