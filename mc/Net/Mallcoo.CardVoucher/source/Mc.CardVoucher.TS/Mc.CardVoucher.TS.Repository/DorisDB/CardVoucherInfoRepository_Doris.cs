using Dapper;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Ado;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Repository.DorisDB
{
    /// <summary>
    /// 券明细表查询 - doris仓储
    /// </summary>
    public class CardVoucherInfoRepository_Doris
    {
        Type type;
        public CardVoucherInfoRepository_Doris()
        {
            type = typeof(CardVoucherInfo);
        }

        /// <summary>
        /// 删除一批指定ID的券数据文档
        /// </summary>
        /// <param name="couponIds"></param>
        /// <returns></returns>
        public async Task DeleteByIDs(IEnumerable<long> couponIds)
        {
            string sql = $"DELETE FROM {AdoTypeHelper.GetTableName(type)} WHERE id IN ({string.Join(",", couponIds.Select(x => $"{x}"))})";

            using (var con = ConnectionFactory.CreateConnection())
            {
                int rowsAffected = await con.ExecuteAsync(sql);
            }
        }
    }
}
