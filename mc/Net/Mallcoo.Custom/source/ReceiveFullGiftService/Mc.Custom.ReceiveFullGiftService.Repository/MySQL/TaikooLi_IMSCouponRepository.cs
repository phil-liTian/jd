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
    public class TaikooLi_IMSCouponRepository
    {
        Lazy<Mc.Custom.MySQL.SQLClient> sqlClent => new Lazy<Mc.Custom.MySQL.SQLClient>(() => { return new Mc.Custom.MySQL.SQLClient(System.Configuration.ConfigurationManager.ConnectionStrings["MySQL_ConnectionString"].ConnectionString); });
        const string baseInsertSql = "INSERT INTO TaikooLi_IMSCoupon ( ID, IMSID, MallID, UID, CardNo, Mobile, PlanID, CouponID, CouponName, Money, ConsumeShopID, ConsumeShopName, ConsumeShopArea, SendCoupon, UseShopID, UseShopName, UseShopArea, TradeTime, TradeID, Bonus ) VALUES ";
        public async Task<int> Insert(TaikooLi_IMSCoupon entity)
        {
            string sql = baseInsertSql + $"( '{entity.ID}', {entity.IMSID}, {entity.MallID},{entity.UID},'{entity.CardNo}','{entity.Mobile}', {entity.PlanID}, {entity.CouponID}, {entity.CouponName.ToSQLVarchar()}, {entity.Money},{entity.ConsumeShopID}, {entity.ConsumeShopName.ToSQLVarchar()}, '{entity.ConsumeShopArea}',{entity.SendCoupon}, {entity.UseShopID}, {entity.UseShopName.ToSQLVarchar()}, '{entity.UseShopArea}', '{entity.TradeTime.ToString("yyyy-MM-dd HH:mm:ss")}','{entity.TradeID}',{entity.Bonus} )";

            return await sqlClent.Value.ExecuteNonQueryAsync(sql);
        }
        /// <summary>
        /// 插入新记录，排除数据库已存在的记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="entitys"></param>
        /// <returns></returns>
        public async Task<int> InsertList(long mallId, List<TaikooLi_IMSCoupon> entitys)
        {
            //排除已存在的数据-根据ID
            var existIds = await GetIDList(mallId, entitys);
            var sqls = entitys.Where(o => !existIds.Contains(o.ID)).Select(o => $"( '{o.ID}',{o.IMSID}, {o.MallID},{o.UID},'{o.CardNo}','{o.Mobile}', {o.PlanID}, {o.CouponID}, {o.CouponName.ToSQLVarchar()}, {o.Money},{o.ConsumeShopID}, {o.ConsumeShopName.ToSQLVarchar()}, '{o.ConsumeShopArea}',{o.SendCoupon}, {o.UseShopID}, {o.UseShopName.ToSQLVarchar()}, '{o.UseShopArea}', '{o.TradeTime.ToString("yyyy-MM-dd HH:mm:ss")}','{o.TradeID}',{o.Bonus} )");
            if (sqls == null || sqls.Count() == 0)
            {
                return 0;
            }
            string sql = baseInsertSql + string.Join(",", sqls);
            return await sqlClent.Value.ExecuteNonQueryAsync(sql);
        }

        public async Task<List<string>> GetIDList(long mallId, List<TaikooLi_IMSCoupon> entitys)
        {
            var result = new List<string>();
            if (entitys == null || entitys.Count == 0)
            {
                return result;
            }
            var sql = $"Select ID From TaikooLi_IMSCoupon Where MallID={mallId} And ID in ('{string.Join("','", entitys.Select(o => o.ID))}')";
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
