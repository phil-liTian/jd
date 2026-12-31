using MySqlConnector;
using System.Configuration;
using System.Data.Common;

namespace Mc.CardVoucher.Repository.Ado
{
    public static class ConnectionFactory
    {
        private static bool isChangedDataBase;

        public static DbConnection CreateConnection()
        {
            MySqlConnection connection = new MySqlConnection(ConfigurationManager.AppSettings["Coupon_DorisDB"]);


            //不做use database会报错：Current database is not set
            connection.Open();
            connection.ChangeDatabase(connection.Database);

            //if (!isChangedDataBase)
            //{
            //    connection.Open();
            //    connection.ChangeDatabase(connection.Database);
            //    isChangedDataBase = true;
            //}

            return connection;
        }
    }
}
