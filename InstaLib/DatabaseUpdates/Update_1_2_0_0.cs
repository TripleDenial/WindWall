using System.Data.SqlClient;

namespace InstaLib.DatabaseUpdates {
    class Update_1_2_0_0 : DatabaseUpdate {
        public Update_1_2_0_0(int _currentVersion, SqlConnection _connection, string _dbName) :
            base((1 << 24) + (2 << 16),
                _currentVersion, _connection, _dbName) {
        }

        protected override void InitSteps() {
            Steps.Add("USE [" + DatabaseName + "]");

            // Add use-biometrics field to cradholder table
            Steps.Add(@"ALTER TABLE [skd].[cardholder] ADD
	            use_biometrics bit NOT NULL CONSTRAINT DF_cardholder_use_biometrics DEFAULT ((0))");
        }
    }
}
