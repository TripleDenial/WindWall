using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace InstaLib.DatabaseUpdates
{
    public abstract class DatabaseUpdate {
        public int TargetVersion { get; protected set; }
        public int CurrentVersion { get; set; }
        public string DatabaseName { get; set; }
        public SqlConnection Connection { get; set; }
        protected List<string> Steps { get; }

        private SqlTransaction transaction;

        protected DatabaseUpdate(int _targetVersion, int _currentVersion, SqlConnection _connection, string _dbName)
        {
            TargetVersion = _targetVersion;
            CurrentVersion = _currentVersion;
            Connection = _connection;
            DatabaseName = _dbName;
            Steps = new List<string>();
            transaction = null;
            InitSteps();            
        }
        protected abstract void InitSteps();
        public void Apply()
        {
            if (CurrentVersion >= TargetVersion) return;
            transaction = Connection.BeginTransaction();
            try {                
                foreach (string step in Steps) {
                    SqlCommand command = new SqlCommand(step, Connection, transaction);
                    command.ExecuteNonQuery();
                }   
                transaction.Commit();                
            }
            catch(Exception ex) {                
                transaction.Rollback();
                throw ex;
            }            
        }        
    }
}
