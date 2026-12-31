using Mc.CardVoucher.Entity.Info;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ControlSystem.Repository
{
    public class CardVoucherInfo_historyRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<CardVoucherInfo_history, long>
    {
        /// <summary>
        /// 获取指定用户需要补全的券数据集合
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public async Task<List<CardVoucherInfo_history>> GetListByUserComplement(long mallID, long userID)
        {
            var filter = Filter.Where(x => x.UserID == userID && x.MallID == mallID && x.CardNo == null);
            var projection = Projection.Include(x => x.ID).Include(x => x.MallID)
                .Include(x => x.UserID);

            return await GetListAsync(filter, projection, limit: 9999);
        }

        /// <summary>
        /// 批量变更指定券上的用户会员卡号
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="cardNo"></param>
        /// <returns></returns>
        public async Task BatchUpdateCardNo(IEnumerable<long> ids, string cardNo)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            var update = Update.Set(x => x.CardNo, cardNo).Set(x => x.UpdateTime, DateTime.Now);

            await UpdateManyAsync(filter, update);
        }
    }
}
