using Mc.Custom.ReceiveFullGiftService.Entity.MySQL;
using MySql.Data;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.MySQL;

namespace Mc.Custom.ReceiveFullGiftService.Repository.MySQL
{
    public class IncentiveOrderDetailBIRepository
    {
        Lazy<Mc.Custom.MySQL.SQLClient> sqlClent => new Lazy<Mc.Custom.MySQL.SQLClient>(() => { return new Mc.Custom.MySQL.SQLClient(System.Configuration.ConfigurationManager.ConnectionStrings["MySQL_ConnectionString"].ConnectionString); });
        const string baseInsertSql = "INSERT INTO incentiveorderdetail_bi ( DetailID, MallID, IBRID, IARID, IARName, ShopID, ShopName, Area, Money, TradeTime ) VALUES ";
        public async Task<int> Insert(IncentiveOrderDetail_BI entity)
        {
            string sql = baseInsertSql + $"( '{entity.DetailID}', {entity.MallID}, {entity.IBRID}, {entity.IARID}, '{entity.IARName.ToSQLVarchar()}', {entity.ShopID}, '{entity.ShopName.Replace("'", "\\'")}', '{entity.Area}', {entity.Money}, '{entity.TradeTime.ToString("yyyy-MM-dd HH:mm:ss")}' )";

            return await sqlClent.Value.ExecuteNonQueryAsync(sql);
        }
        /// <summary>
        /// 插入新记录，排除数据库已存在的记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="entitys"></param>
        /// <returns></returns>
        public async Task<int> InsertList(long mallId, List<IncentiveOrderDetail_BI> entitys)
        {
            //排除已存在的数据-根据DetailID
            var existIds = await GetIDList(mallId, entitys);
            var sqls = entitys.Where(o => !existIds.Contains(o.DetailID)).Select(o => $"( '{o.DetailID}', {o.MallID}, {o.IBRID}, {o.IARID}, {o.IARName.ToSQLVarchar()}, {o.ShopID}, '{o.ShopName.Replace("'", "\\'")}', '{o.Area}', {o.Money}, '{o.TradeTime.ToString("yyyy-MM-dd HH:mm:ss")}' )");
            if (sqls == null || sqls.Count() == 0)
            {
                return 0;
            }
            string sql = baseInsertSql + string.Join(",", sqls);
            return await sqlClent.Value.ExecuteNonQueryAsync(sql);
        }

        public async Task<List<string>> GetIDList(long mallId, List<IncentiveOrderDetail_BI> entitys)
        {
            var result = new List<string>();
            if (entitys == null || entitys.Count == 0)
            {
                return result;
            }
            var sql = $"Select DetailID From incentiveorderdetail_bi Where MallID={mallId} And DetailID in ('{string.Join("','", entitys.Select(o => o.DetailID))}')";
            var res = await sqlClent.Value.ExecuteQueryAsync(sql);
            if (res != null)
            {
                foreach (System.Data.DataRow row in res.Rows)
                {
                    result.Add(row[0] + "");
                }
            }
            return result;
        }

    }
}
