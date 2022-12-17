using System.Data.SqlClient;

namespace InstaLib.DatabaseUpdates
{
    public class Update_1_0_3_10 : DatabaseUpdate
    {
        public Update_1_0_3_10(int _currentVersion, SqlConnection _connection, string _dbName) :
            base((1 << 24) + (3 << 8) + 10,
                _currentVersion, _connection, _dbName)
        {
        }

        protected override void InitSteps()
        {
            Steps.Add("ALTER TABLE [skd].[cardholder] DROP CONSTRAINT [FK_cardholder_department];");
            Steps.Add("ALTER TABLE [skd].[department] ADD [idnew] [smallint] IDENTITY(1,1);");
            Steps.Add("ALTER TABLE [skd].[department] DROP CONSTRAINT PK_department_1;");
            Steps.Add("ALTER TABLE [skd].[department] DROP COLUMN [id];");
            Steps.Add("EXEC sp_rename 'skd.department.idnew', 'id', 'Column';");
            Steps.Add("ALTER TABLE [skd].[department] ADD CONSTRAINT PK_department_3 PRIMARY KEY([id]);");
            Steps.Add("ALTER TABLE [skd].[cardholder] WITH CHECK ADD CONSTRAINT [FK_cardholder_department] FOREIGN KEY ([department_id]) REFERENCES [skd].[department] ([id]) ON DELETE SET NULL;");
            Steps.Add("ALTER TABLE [skd].[operator] ADD CONSTRAINT DF_operator_group_id DEFAULT 3 FOR [operator_group_id];");
        }
    }
}
