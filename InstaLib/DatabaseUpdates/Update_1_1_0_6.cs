using System.Data.SqlClient;

namespace InstaLib.DatabaseUpdates {
    public class Update_1_1_0_6 : DatabaseUpdate {
        public Update_1_1_0_6(int _currentVersion, SqlConnection _connection, string _dbName) :
            base((1 << 24) + (1 << 16) + 6,
                _currentVersion, _connection, _dbName) {
        }

        protected override void InitSteps() {
            Steps.Add("USE [" + DatabaseName + "]");

            // Add EventHacDio message type to event_type and dictionary tables
            Steps.Add(@"INSERT INTO [skd].[event_type] ([id],[group],[name],[container],[log_to_db],[server_to_client],
							[server_to_hac],[hac_to_server],[hac_to_client],[client_to_server],[client_to_hac])
						VALUES (10240, 'HAC_Event', 'EventHacBio', 'WWMessage', 1, 0, 0, 1, 1, 0, 0);
                        INSERT INTO [skd].[dictionary] (en,ru,is_conclusion)
	                    VALUES ('EventHacBio', 'Событие идентификации', 0);");
        }
    }
}
