using Microsoft.Data.SqlClient;
using System.Data;

namespace MaintenanceApp.Data
{
    public class StoredProcedureRepository
    {
        private readonly Database _db = new Database();

        public DataTable GetMaintenanceStatistics(DateTime? startDate = null, DateTime? endDate = null)
        {
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand("sp_GetMaintenanceStatistics", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@StartDate", startDate ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@EndDate", endDate ?? (object)DBNull.Value);

            conn.Open();
            using var adapter = new SqlDataAdapter(cmd);
            var dataTable = new DataTable();
            adapter.Fill(dataTable);
            return dataTable;
        }

        public DataTable GetMaintenancesByEquipement(int equipementId)
        {
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand("sp_GetMaintenancesByEquipement", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@EquipementId", equipementId);

            conn.Open();
            using var adapter = new SqlDataAdapter(cmd);
            var dataTable = new DataTable();
            adapter.Fill(dataTable);
            return dataTable;
        }

        public DataTable GetMaintenancesByTechnicien(int technicienId, DateTime? startDate = null, DateTime? endDate = null)
        {
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand("sp_GetMaintenancesByTechnicien", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@TechnicienId", technicienId);
            cmd.Parameters.AddWithValue("@StartDate", startDate ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@EndDate", endDate ?? (object)DBNull.Value);

            conn.Open();
            using var adapter = new SqlDataAdapter(cmd);
            var dataTable = new DataTable();
            adapter.Fill(dataTable);
            return dataTable;
        }

        public DataTable GetEquipementsNeedingMaintenance(int daysSinceLastMaintenance = 90)
        {
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand("sp_GetEquipementsNeedingMaintenance", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@DaysSinceLastMaintenance", daysSinceLastMaintenance);

            conn.Open();
            using var adapter = new SqlDataAdapter(cmd);
            var dataTable = new DataTable();
            adapter.Fill(dataTable);
            return dataTable;
        }

        public DataTable GetMaintenanceCostByPeriod(DateTime startDate, DateTime endDate, string groupBy = "MONTH")
        {
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand("sp_GetMaintenanceCostByPeriod", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@StartDate", startDate);
            cmd.Parameters.AddWithValue("@EndDate", endDate);
            cmd.Parameters.AddWithValue("@GroupBy", groupBy);

            conn.Open();
            using var adapter = new SqlDataAdapter(cmd);
            var dataTable = new DataTable();
            adapter.Fill(dataTable);
            return dataTable;
        }
    }
}
