using MaintenanceApp.Models;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;


namespace MaintenanceApp.Data
{
    public class EquipementRepository
    {
        private readonly Database _db = new Database();

        public List<Equipement> GetAll()
        {
            var list = new List<Equipement>();
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand("SELECT * FROM Equipement ORDER BY Nom", conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(MapEquipement(reader));
            }
            return list;
        }

        public Equipement? GetById(int id)
        {
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand("SELECT * FROM Equipement WHERE Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return MapEquipement(reader);
            }
            return null;
        }

        public int Add(Equipement equipement)
        {
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand(@"
                INSERT INTO Equipement (Code, Nom, Marque, Modele, DateAchat, Statut)
                VALUES (@Code, @Nom, @Marque, @Modele, @DateAchat, @Statut);
                SELECT CAST(SCOPE_IDENTITY() as int)", conn);
            
            cmd.Parameters.AddWithValue("@Code", equipement.Code);
            cmd.Parameters.AddWithValue("@Nom", equipement.Nom);
            cmd.Parameters.AddWithValue("@Marque", equipement.Marque);
            cmd.Parameters.AddWithValue("@Modele", equipement.Modele);
            cmd.Parameters.AddWithValue("@DateAchat", equipement.DateAchat ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Statut", equipement.Statut);
            
            conn.Open();
            return (int)cmd.ExecuteScalar();
        }

        public bool Update(Equipement equipement)
        {
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand(@"
                UPDATE Equipement 
                SET Code = @Code, Nom = @Nom, Marque = @Marque, Modele = @Modele, 
                    DateAchat = @DateAchat, Statut = @Statut
                WHERE Id = @Id", conn);
            
            cmd.Parameters.AddWithValue("@Id", equipement.Id);
            cmd.Parameters.AddWithValue("@Code", equipement.Code);
            cmd.Parameters.AddWithValue("@Nom", equipement.Nom);
            cmd.Parameters.AddWithValue("@Marque", equipement.Marque);
            cmd.Parameters.AddWithValue("@Modele", equipement.Modele);
            cmd.Parameters.AddWithValue("@DateAchat", equipement.DateAchat ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Statut", equipement.Statut);
            
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand("DELETE FROM Equipement WHERE Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        private Equipement MapEquipement(SqlDataReader reader)
        {
            return new Equipement
            {
                Id = (int)reader["Id"],
                Code = reader["Code"].ToString() ?? string.Empty,
                Nom = reader["Nom"].ToString() ?? string.Empty,
                Marque = reader["Marque"].ToString() ?? string.Empty,
                Modele = reader["Modele"].ToString() ?? string.Empty,
                DateAchat = reader["DateAchat"] as DateTime?,
                Statut = reader["Statut"].ToString() ?? "Actif"
            };
        }
    }
}
