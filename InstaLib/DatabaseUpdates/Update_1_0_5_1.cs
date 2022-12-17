using System.Data.SqlClient;

namespace InstaLib.DatabaseUpdates
{
    public class Update_1_0_5_1 : DatabaseUpdate
    {
        public Update_1_0_5_1(int _currentVersion, SqlConnection _connection, string _dbName) :
            base((1 << 24) + (5 << 8) + 1,
                _currentVersion, _connection, _dbName)
        {
        }

        protected override void InitSteps()
        {
            Steps.Add("ALTER DATABASE WindWall SET SINGLE_USER WITH ROLLBACK IMMEDIATE");
            Steps.Add("ALTER DATABASE WindWall MODIFY NAME = AspectSKD; ");
            Steps.Add("ALTER DATABASE " + DatabaseName + " SET MULTI_USER");
        }
    }
}
