using System.Data.SqlClient;

namespace InstaLib.DatabaseUpdates
{
    public class Update_1_0_4_1 : DatabaseUpdate
    {
        public Update_1_0_4_1(int _currentVersion, SqlConnection _connection, string _dbName) :
            base((1 << 24) + (4 << 8) + 1,
                _currentVersion, _connection, _dbName)
        {
        }

        protected override void InitSteps()
        {
            Steps.Add("USE [" + DatabaseName + "];");
            Steps.Add("INSERT INTO [skd].[access_type] VALUES ('permanent');");
            Steps.Add("INSERT INTO [skd].[access_type] VALUES ('temporary');");
            Steps.Add("INSERT INTO [skd].[access_type] VALUES ('guest');");
            Steps.Add("INSERT INTO [skd].[dictionary] (en, ru) VALUES ('permanent','Постоянный');");
            Steps.Add("INSERT INTO [skd].[dictionary] (en, ru) VALUES ('temporary','Временный');");
            Steps.Add("INSERT INTO [skd].[dictionary] (en, ru) VALUES ('guest','Гостевой');");
            Steps.Add("ALTER TABLE skd.cardholder ADD [delete_on_expire] BIT DEFAULT(0) NOT NULL;");
            Steps.Add("ALTER TABLE skd.cardholder ADD [birthdate] DATETIME;");
            Steps.Add("UPDATE [skd].[cardholder] SET [access_type_id] = 1;");
            Steps.Add("ALTER TABLE skd.operator ADD [timeout] SMALLINT DEFAULT(0) NOT NULL;");
        }
    }
}
