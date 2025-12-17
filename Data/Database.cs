using Microsoft.Data.SqlClient;


namespace MaintenanceApp.Data
{
    public class Database
    {
        private static readonly string _serverName = "DESKTOP-FCTAV1S\\SQLEXPRESS";
        private static readonly string _databaseName = "MaintenanceDB";
        
        // Chaîne de connexion avec authentification SQL
        private static readonly string _csSqlAuth = "Server={0};Database={1};User Id=maint_app;Password=MotDePasseFort#2025;TrustServerCertificate=True;Encrypt=False;";
        
        // Chaîne de connexion avec authentification Windows (fallback)
        private static readonly string _csWindowsAuth = "Server={0};Database={1};Integrated Security=True;TrustServerCertificate=True;Encrypt=False;";
        
        // Variable statique partagée entre toutes les instances
        private static string? _workingConnectionString;
        private static readonly object _lock = new object();
        
        public SqlConnection GetConnection()
        {
            lock (_lock)
            {
                // Si on a déjà une chaîne de connexion qui fonctionne, l'utiliser
                if (_workingConnectionString != null)
                {
                    return new SqlConnection(_workingConnectionString);
                }
                
                // Sinon, essayer de trouver une connexion qui fonctionne
                TryFindWorkingConnection();
                
                // Utiliser la connexion trouvée ou celle par défaut
                if (_workingConnectionString != null)
                {
                    return new SqlConnection(_workingConnectionString);
                }
                
                // Par défaut, essayer avec authentification SQL
                return new SqlConnection(string.Format(_csSqlAuth, _serverName, _databaseName));
            }
        }
        
        /// <summary>
        /// Teste la connexion et bascule vers l'authentification Windows si nécessaire
        /// </summary>
        public bool TestConnection(out string? errorMessage)
        {
            errorMessage = null;
            lock (_lock)
            {
                return TryFindWorkingConnection(out errorMessage);
            }
        }
        
        private static bool TryFindWorkingConnection(out string? errorMessage)
        {
            errorMessage = null;
            
            // Si on a déjà une connexion qui fonctionne, la retourner
            if (_workingConnectionString != null)
            {
                try
                {
                    using var testConn = new SqlConnection(_workingConnectionString);
                    testConn.Open();
                    return true;
                }
                catch
                {
                    // La connexion ne fonctionne plus, réessayer
                    _workingConnectionString = null;
                }
            }
            
            // Essayer d'abord avec authentification SQL
            try
            {
                var sqlAuth = string.Format(_csSqlAuth, _serverName, _databaseName);
                using var conn = new SqlConnection(sqlAuth);
                conn.Open();
                _workingConnectionString = sqlAuth;
                return true;
            }
            catch
            {
                // Si échec, essayer avec authentification Windows
                try
                {
                    var windowsAuth = string.Format(_csWindowsAuth, _serverName, _databaseName);
                    using var conn = new SqlConnection(windowsAuth);
                    conn.Open();
                    _workingConnectionString = windowsAuth;
                    return true;
                }
                catch (Exception ex)
                {
                    errorMessage = ex.Message;
                    return false;
                }
            }
        }
        
        private static void TryFindWorkingConnection()
        {
            TryFindWorkingConnection(out _);
        }
    }
}
