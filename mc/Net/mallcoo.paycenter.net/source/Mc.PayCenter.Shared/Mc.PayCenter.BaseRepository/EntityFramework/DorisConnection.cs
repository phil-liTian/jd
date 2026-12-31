using Mc.PayCenter.Util;
using MySqlConnector;
using System.Data.Common;

namespace Mc.PayCenter.BaseRepository.EntityFramework
{
    public static class DorisConnection
    {
        static readonly string PayCenterConStr = GlobalConfigContainerUtil.Instance().PayCenterDorisDB;
        static readonly Log _log = new Log(nameof(DorisConnection));

        public static DbConnection CreateConnection()
        {
            MySqlConnection connection = new MySqlConnection(PayCenterConStr);
            try
            {
                //不做use database会报错：Current database is not set
                connection.Open();
                connection.ChangeDatabase(connection.Database);
            }
            catch (Exception ex)
            {
                _log.Error(PayCenterConStr);
                _log.Error(ex);
                throw;
            }

            return connection;
        }
    }
}
