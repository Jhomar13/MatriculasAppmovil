using Matriculas.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Text;
using Dapper;
namespace Matriculas.Data
{
    public class Materias
    {
        private SqliteConnection SqliteConnection;

        public Materias(string nombreBdd)
        {
            string rutaBdd = System.IO.Path
                                .Combine(Environment.GetFolderPath(
                                            Environment.SpecialFolder.LocalApplicationData),
                                            nombreBdd
                                );

            string cadenaConexion = $"Data Source={rutaBdd}";
            SqliteConnection = new SqliteConnection(cadenaConexion);
            SqliteConnection.Open();

            string sql = @"CREATE TABLE IF NOT EXISTS DetallesMatricula (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            MatriculaId INTEGER NOT NULL,
                            NombreMateria TEXT NOT NULL,
                            Creditos INTEGER NOT NULL,
                            Nivel INTEGER NOT NULL,
                            FOREIGN KEY (MatriculaId)
                            REFERENCES Matriculas(Id)
                            ON DELETE CASCADE
                        );";

            SqliteConnection.Execute(sql);
        }

        public DetalleMatricula Insertar(DetalleMatricula detalle)
        {
            string sql = @"INSERT INTO DetallesMatricula
                           (MatriculaId, NombreMateria, Creditos, Nivel)
                           VALUES (@MatriculaId, @NombreMateria, @Creditos, @Nivel);

                           SELECT last_insert_rowid();";

            int nuevoId = SqliteConnection.ExecuteScalar<int>(sql, detalle);
            detalle.Id = nuevoId;

            return detalle;
        }

        public List<DetalleMatricula> Leer()
        {
            string sql = @"SELECT * FROM DetallesMatricula;";

            return SqliteConnection.Query<DetalleMatricula>(sql).AsList();
        }

        public DetalleMatricula LeerPorId(int id)
        {
            string sql = @"SELECT * FROM DetallesMatricula
                           WHERE Id = @Id;";

            return SqliteConnection.QueryFirstOrDefault<DetalleMatricula>(
                sql, new { Id = id });
        }

        public List<DetalleMatricula> LeerPorMatricula(int matriculaId)
        {
            string sql = @"SELECT * FROM DetallesMatricula
                           WHERE MatriculaId = @MatriculaId;";

            return SqliteConnection.Query<DetalleMatricula>(
                sql, new { MatriculaId = matriculaId }).AsList();
        }

        public bool Actualizar(DetalleMatricula detalle)
        {
            string sql = @"UPDATE DetallesMatricula
                           SET NombreMateria = @NombreMateria,
                               Creditos = @Creditos,
                               Nivel = @Nivel
                           WHERE Id = @Id;";

            return SqliteConnection.Execute(sql, detalle) > 0;
        }

        public bool Eliminar(int id)
        {
            string sql = @"DELETE FROM DetallesMatricula
                           WHERE Id = @Id;";

            return SqliteConnection.Execute(sql, new { Id = id }) > 0;
        }
    }
}
