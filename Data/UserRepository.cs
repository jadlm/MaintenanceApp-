using MaintenanceApp.Models;
using Microsoft.Data.SqlClient;

namespace MaintenanceApp.Data
{
    public class UserRepository
    {
        private readonly Database _db = new Database();

        public User? GetByUsername(string username)
        {
            // Nettoyer le username
            var cleanUsername = username?.Trim() ?? string.Empty;
            
            if (string.IsNullOrEmpty(cleanUsername))
                return null;
            
            using var conn = _db.GetConnection();
            // Comparaison exacte (la colonne Username est UNIQUE donc pas besoin de LOWER)
            using var cmd = new SqlCommand("SELECT * FROM [User] WHERE Username = @Username", conn);
            cmd.Parameters.AddWithValue("@Username", cleanUsername);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return MapUser(reader);
            }
            return null;
        }

        public User? GetById(int id)
        {
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand("SELECT * FROM [User] WHERE Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return MapUser(reader);
            }
            return null;
        }

        public List<User> GetAll()
        {
            var list = new List<User>();
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand("SELECT * FROM [User] ORDER BY Username", conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(MapUser(reader));
            }
            return list;
        }

        public int Add(User user)
        {
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand(@"
                INSERT INTO [User] (Username, PasswordHash, Email, Role, IsActive, CreatedAt)
                VALUES (@Username, @PasswordHash, @Email, @Role, @IsActive, @CreatedAt);
                SELECT CAST(SCOPE_IDENTITY() as int)", conn);
            
            cmd.Parameters.AddWithValue("@Username", user.Username);
            cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@Role", user.Role);
            cmd.Parameters.AddWithValue("@IsActive", user.IsActive);
            cmd.Parameters.AddWithValue("@CreatedAt", user.CreatedAt);
            
            conn.Open();
            return (int)cmd.ExecuteScalar();
        }

        public bool Update(User user)
        {
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand(@"
                UPDATE [User] 
                SET Username = @Username, PasswordHash = @PasswordHash, Email = @Email, 
                    Role = @Role, IsActive = @IsActive, LastLogin = @LastLogin
                WHERE Id = @Id", conn);
            
            cmd.Parameters.AddWithValue("@Id", user.Id);
            cmd.Parameters.AddWithValue("@Username", user.Username);
            cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@Role", user.Role);
            cmd.Parameters.AddWithValue("@IsActive", user.IsActive);
            cmd.Parameters.AddWithValue("@LastLogin", user.LastLogin ?? (object)DBNull.Value);
            
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateLastLogin(int userId)
        {
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand("UPDATE [User] SET LastLogin = @LastLogin WHERE Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", userId);
            cmd.Parameters.AddWithValue("@LastLogin", DateTime.Now);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        private User MapUser(SqlDataReader reader)
        {
            return new User
            {
                Id = (int)reader["Id"],
                Username = reader["Username"].ToString() ?? string.Empty,
                PasswordHash = reader["PasswordHash"].ToString() ?? string.Empty,
                Email = reader["Email"].ToString() ?? string.Empty,
                Role = reader["Role"].ToString() ?? "User",
                IsActive = (bool)reader["IsActive"],
                CreatedAt = (DateTime)reader["CreatedAt"],
                LastLogin = reader["LastLogin"] as DateTime?
            };
        }
    }
}
