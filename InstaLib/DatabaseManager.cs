using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;
using InstaLib.DatabaseUpdates;

namespace InstaLib
{
    public static class DatabaseManager {
        private static List<DatabaseUpdate>  InitUpdates(int _currentVersion, SqlConnection _conn, string _dbName) {
            List<DatabaseUpdate> updates = new List<DatabaseUpdate> {
                new Update_1_0_3_10(_currentVersion, _conn, _dbName),
                new Update_1_0_4_1(_currentVersion, _conn, _dbName),
                new Update_1_0_4_2(_currentVersion, _conn, _dbName),
                new Update_1_0_5_1(_currentVersion, _conn, _dbName),
                new Update_1_1_0_2(_currentVersion, _conn, _dbName),
                new Update_1_1_0_6(_currentVersion, _conn, _dbName),
                new Update_1_2_0_0(_currentVersion, _conn, _dbName),
            };
            return updates;
        }

        public static void DropDatabase(string server, string userId, string pass, string dbname) {
            if (string.IsNullOrEmpty(server) || string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(pass) || string.IsNullOrEmpty(dbname)) return;
            string connectionString = $"Data Source=tcp:{server};user id={userId};password={pass};initial catalog=master";
            string commandText = $@"EXEC msdb.dbo.sp_delete_database_backuphistory @database_name = N'{dbname}';
                ALTER DATABASE [{dbname}] SET  SINGLE_USER WITH ROLLBACK IMMEDIATE;
                DROP DATABASE [{dbname}];";
            using (SqlConnection conn = new SqlConnection(connectionString)) {
                conn.Open();
                using (SqlCommand command = new SqlCommand(commandText, conn)) {
                    command.ExecuteNonQuery();
                }
            }
        }

        public static void CreateDatabase(string server, string userId, string pass, string dbname, string filePath) {
            if (string.IsNullOrEmpty(server) || string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(pass) || string.IsNullOrEmpty(dbname)) return;
            string connectionString = $"Data Source=tcp:{server};user id={userId};password={pass};initial catalog=master";
            string commandText = $@"USE [master];
                DECLARE @db_path AS NVARCHAR(1024);
                DECLARE @log_path AS NVARCHAR(1024);
                SELECT @db_path = Replace([filename],'master.mdf','WindWall.mdf') FROM [master].[sys].[sysfiles] WHERE [name] = 'master';
                SELECT @log_path = Replace([filename],'mastlog.ldf','WindWall_log.ldf') FROM [master].[sys].[sysfiles] WHERE [name] = 'mastlog';
                RESTORE DATABASE [{dbname}] FROM DISK = N'{filePath}' WITH FILE = 1, MOVE N'WindWall' TO @db_path, MOVE N'WindWall_log' TO @log_path, NOUNLOAD, REPLACE, STATS = 5;";
            using (SqlConnection conn = new SqlConnection(connectionString)) {
                conn.Open();
                using (SqlCommand command = new SqlCommand(commandText, conn)) {
                    command.ExecuteNonQuery();
                }
            }
        }

        public static void UpdateDatabase(string server, string userId, string pass, string dbname, int version_old) {
            if (string.IsNullOrEmpty(server) || string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(pass) || string.IsNullOrEmpty(dbname)) return;
            string connectionString = $"Data Source=tcp:{server};user id={userId};password={pass};initial catalog=master";
            using (SqlConnection conn = new SqlConnection(connectionString)) {
                conn.Open();
                foreach (DatabaseUpdate update in InitUpdates(version_old, conn, dbname))
                    update.Apply();
            }
        }
    }
}
