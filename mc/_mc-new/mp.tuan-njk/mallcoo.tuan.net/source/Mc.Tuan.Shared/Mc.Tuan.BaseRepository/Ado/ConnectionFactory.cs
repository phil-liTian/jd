using Mc.Tuan.Config;
using MySqlConnector;
using System.Data.Common;

namespace Mc.Tuan.BaseRepository.Ado
{
    public static class ConnectionFactory
    {
        public static DbConnection CreateConnection()
        {
            MySqlConnection connection = new MySqlConnection(ConfigContainer.TuanMySqlDB);
            return connection;
        }
    }
}
