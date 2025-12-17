using Microsoft.Data.SqlClient;

namespace MaintenanceApp.Data
{
    public class TransactionManager : IDisposable
    {
        private readonly SqlConnection _connection;
        private readonly SqlTransaction _transaction;
        private bool _disposed = false;

        public TransactionManager(Database database)
        {
            _connection = database.GetConnection();
            _connection.Open();
            _transaction = _connection.BeginTransaction();
        }

        public SqlConnection Connection => _connection;
        public SqlTransaction Transaction => _transaction;

        public void Commit()
        {
            if (!_disposed)
            {
                _transaction.Commit();
            }
        }

        public void Rollback()
        {
            if (!_disposed)
            {
                _transaction.Rollback();
            }
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _transaction?.Dispose();
                _connection?.Dispose();
                _disposed = true;
            }
        }
    }
}
