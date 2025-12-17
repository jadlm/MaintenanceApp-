using MaintenanceApp.Models;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;


namespace MaintenanceApp.Data
{
    public class MaintenanceRepository
    {
        private readonly Database _db = new Database();

        public List<Maintenance> GetAll()
        {
            var list = new List<Maintenance>();
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand(@"
                SELECT m.*, e.Nom as EquipementNom, t.Nom + ' ' + t.Prenom as TechnicienNom
                FROM Maintenance m
                LEFT JOIN Equipement e ON m.EquipementId = e.Id
                LEFT JOIN Technicien t ON m.TechnicienId = t.Id
                ORDER BY m.DateMaintenance DESC", conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(MapMaintenance(reader));
            }
            return list;
        }

        public Maintenance? GetById(int id)
        {
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand(@"
                SELECT m.*, e.Nom as EquipementNom, t.Nom + ' ' + t.Prenom as TechnicienNom
                FROM Maintenance m
                LEFT JOIN Equipement e ON m.EquipementId = e.Id
                LEFT JOIN Technicien t ON m.TechnicienId = t.Id
                WHERE m.Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return MapMaintenance(reader);
            }
            return null;
        }

        public List<Maintenance> GetByEquipementId(int equipementId)
        {
            var list = new List<Maintenance>();
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand(@"
                SELECT m.*, e.Nom as EquipementNom, t.Nom + ' ' + t.Prenom as TechnicienNom
                FROM Maintenance m
                LEFT JOIN Equipement e ON m.EquipementId = e.Id
                LEFT JOIN Technicien t ON m.TechnicienId = t.Id
                WHERE m.EquipementId = @EquipementId
                ORDER BY m.DateMaintenance DESC", conn);
            cmd.Parameters.AddWithValue("@EquipementId", equipementId);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(MapMaintenance(reader));
            }
            return list;
        }

        public int Add(Maintenance maintenance)
        {
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand(@"
                INSERT INTO Maintenance (EquipementId, TechnicienId, TypeMaintenance, DateMaintenance, 
                                        Description, Cout, Statut, DateFin, Notes)
                VALUES (@EquipementId, @TechnicienId, @TypeMaintenance, @DateMaintenance, 
                        @Description, @Cout, @Statut, @DateFin, @Notes);
                SELECT CAST(SCOPE_IDENTITY() as int)", conn);
            
            cmd.Parameters.AddWithValue("@EquipementId", maintenance.EquipementId);
            cmd.Parameters.AddWithValue("@TechnicienId", maintenance.TechnicienId ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@TypeMaintenance", maintenance.TypeMaintenance);
            cmd.Parameters.AddWithValue("@DateMaintenance", maintenance.DateMaintenance);
            cmd.Parameters.AddWithValue("@Description", maintenance.Description);
            cmd.Parameters.AddWithValue("@Cout", maintenance.Cout ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Statut", maintenance.Statut);
            cmd.Parameters.AddWithValue("@DateFin", maintenance.DateFin ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Notes", maintenance.Notes ?? (object)DBNull.Value);
            
            conn.Open();
            return (int)cmd.ExecuteScalar();
        }

        public bool Update(Maintenance maintenance)
        {
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand(@"
                UPDATE Maintenance 
                SET EquipementId = @EquipementId, TechnicienId = @TechnicienId, 
                    TypeMaintenance = @TypeMaintenance, DateMaintenance = @DateMaintenance,
                    Description = @Description, Cout = @Cout, Statut = @Statut, 
                    DateFin = @DateFin, Notes = @Notes
                WHERE Id = @Id", conn);
            
            cmd.Parameters.AddWithValue("@Id", maintenance.Id);
            cmd.Parameters.AddWithValue("@EquipementId", maintenance.EquipementId);
            cmd.Parameters.AddWithValue("@TechnicienId", maintenance.TechnicienId ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@TypeMaintenance", maintenance.TypeMaintenance);
            cmd.Parameters.AddWithValue("@DateMaintenance", maintenance.DateMaintenance);
            cmd.Parameters.AddWithValue("@Description", maintenance.Description);
            cmd.Parameters.AddWithValue("@Cout", maintenance.Cout ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Statut", maintenance.Statut);
            cmd.Parameters.AddWithValue("@DateFin", maintenance.DateFin ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Notes", maintenance.Notes ?? (object)DBNull.Value);
            
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand("DELETE FROM Maintenance WHERE Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        private Maintenance MapMaintenance(SqlDataReader reader)
        {
            return new Maintenance
            {
                Id = (int)reader["Id"],
                EquipementId = (int)reader["EquipementId"],
                TechnicienId = reader["TechnicienId"] as int?,
                TypeMaintenance = reader["TypeMaintenance"].ToString() ?? string.Empty,
                DateMaintenance = (DateTime)reader["DateMaintenance"],
                Description = reader["Description"].ToString() ?? string.Empty,
                Cout = reader["Cout"] as decimal?,
                Statut = reader["Statut"].ToString() ?? "Planifiée",
                DateFin = reader["DateFin"] as DateTime?,
                Notes = reader["Notes"]?.ToString(),
                EquipementNom = reader["EquipementNom"]?.ToString(),
                TechnicienNom = reader["TechnicienNom"]?.ToString()
            };
        }
    }
}

