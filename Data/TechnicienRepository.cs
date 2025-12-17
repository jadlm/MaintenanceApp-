using MaintenanceApp.Models;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;


namespace MaintenanceApp.Data
{
    public class TechnicienRepository
    {
        private readonly Database _db = new Database();

        public List<Technicien> GetAll()
        {
            var list = new List<Technicien>();
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand("SELECT * FROM Technicien ORDER BY Nom, Prenom", conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(MapTechnicien(reader));
            }
            return list;
        }

        public Technicien? GetById(int id)
        {
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand("SELECT * FROM Technicien WHERE Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return MapTechnicien(reader);
            }
            return null;
        }

        public int Add(Technicien technicien)
        {
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand(@"
                INSERT INTO Technicien (Matricule, Nom, Prenom, Email, Telephone, Specialite, Statut)
                VALUES (@Matricule, @Nom, @Prenom, @Email, @Telephone, @Specialite, @Statut);
                SELECT CAST(SCOPE_IDENTITY() as int)", conn);
            
            cmd.Parameters.AddWithValue("@Matricule", technicien.Matricule);
            cmd.Parameters.AddWithValue("@Nom", technicien.Nom);
            cmd.Parameters.AddWithValue("@Prenom", technicien.Prenom);
            cmd.Parameters.AddWithValue("@Email", technicien.Email);
            cmd.Parameters.AddWithValue("@Telephone", technicien.Telephone);
            cmd.Parameters.AddWithValue("@Specialite", technicien.Specialite);
            cmd.Parameters.AddWithValue("@Statut", technicien.Statut);
            
            conn.Open();
            return (int)cmd.ExecuteScalar();
        }

        public bool Update(Technicien technicien)
        {
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand(@"
                UPDATE Technicien 
                SET Matricule = @Matricule, Nom = @Nom, Prenom = @Prenom, 
                    Email = @Email, Telephone = @Telephone, Specialite = @Specialite, Statut = @Statut
                WHERE Id = @Id", conn);
            
            cmd.Parameters.AddWithValue("@Id", technicien.Id);
            cmd.Parameters.AddWithValue("@Matricule", technicien.Matricule);
            cmd.Parameters.AddWithValue("@Nom", technicien.Nom);
            cmd.Parameters.AddWithValue("@Prenom", technicien.Prenom);
            cmd.Parameters.AddWithValue("@Email", technicien.Email);
            cmd.Parameters.AddWithValue("@Telephone", technicien.Telephone);
            cmd.Parameters.AddWithValue("@Specialite", technicien.Specialite);
            cmd.Parameters.AddWithValue("@Statut", technicien.Statut);
            
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand("DELETE FROM Technicien WHERE Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        private Technicien MapTechnicien(SqlDataReader reader)
        {
            return new Technicien
            {
                Id = (int)reader["Id"],
                Matricule = reader["Matricule"].ToString() ?? string.Empty,
                Nom = reader["Nom"].ToString() ?? string.Empty,
                Prenom = reader["Prenom"].ToString() ?? string.Empty,
                Email = reader["Email"].ToString() ?? string.Empty,
                Telephone = reader["Telephone"].ToString() ?? string.Empty,
                Specialite = reader["Specialite"].ToString() ?? string.Empty,
                Statut = reader["Statut"].ToString() ?? "Actif"
            };
        }
    }
}

