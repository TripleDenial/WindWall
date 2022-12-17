using System.Data.SqlClient;

namespace InstaLib.DatabaseUpdates
{
    public class Update_1_0_4_2 : DatabaseUpdate
    {
        public Update_1_0_4_2(int _currentVersion, SqlConnection _connection, string _dbName) :
            base((1 << 24) + (4 << 8) + 2,
                _currentVersion, _connection, _dbName)
        {
        }

        protected override void InitSteps()
        {
            Steps.Add("USE " + DatabaseName + ";");
            Steps.Add(Properties.Resources.trg_cardholder_20190507);
        }
    }
}
