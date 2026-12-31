using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MySQL
{
    public class SQLClient
    {
        private string connectStr;
        public SQLClient(string connectStr)
        {
            this.connectStr = connectStr;
        }

        public async Task<int> ExecuteNonQueryAsync(string sql)
        {
            using (MySqlConnection conn = new MySqlConnection(connectStr))
            {
                await conn.OpenAsync();
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                return await cmd.ExecuteNonQueryAsync();
            }
        }


        public async Task<DataTable> ExecuteQueryAsync(string sql)
        {
            using (MySqlConnection conn = new MySqlConnection(connectStr))
            {
                await conn.OpenAsync();
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                using (MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    mySqlDataAdapter.Fill(dt);
                    return dt;
                }
            }
        }

        public async Task<DataTable> ExecuteStoredProcedureAsync(string storedProcedure, List<MySqlParameter> mySqlParameters)
        {
            using (MySqlConnection conn = new MySqlConnection(connectStr))
            {
                await conn.OpenAsync();
                MySqlCommand cmd = new MySqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = storedProcedure;
                cmd.CommandType = CommandType.StoredProcedure;
                if (mySqlParameters != null)
                {
                    foreach (MySqlParameter item in mySqlParameters)
                    {
                        cmd.Parameters.Add(item);
                    }
                }
                using (MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    await mySqlDataAdapter.FillAsync(dt);
                    return dt;
                }
            }
        }





        //private static SQLClient _init;
        //public static void Init(string connectStr)
        //{
        //    _init = new SQLClient(connectStr);
        //}

        //public static SQLClient GetInstance
        //{
        //    get
        //    {
        //        if (_init == null)
        //        {
        //            throw new Exception("请先执行SQLClient.Init初始化方法");
        //        }
        //        return _init;
        //    }
        //}
    }


}
