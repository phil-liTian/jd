using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Repository.Log
{
    /// <summary>
    /// 推送-异步仓储
    /// </summary>
    public class PushHisRepository : Ext_CardVoucherBaseRepositoryAsync_Mongo<PushHis, long>
    {
        #region 新增

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="ct">券推送实体</param>
        /// <returns></returns>
        public System.Threading.Tasks.Task Add(PushHis ct)
        {
            return this.InsertAsync(ct);
        }

        #endregion

        #region 查询VCode是否已经存在

        /// <summary>
        /// 查询VCode是否已经存在
        /// </summary>
        /// <returns></returns>
        public Task<List<PushHis>> GetList(long uid, long nowadays, PushType pt, long mallID)
        {
            var filter = Filter.And(Filter.Eq(nameof(PushHis.MallID), mallID));
            filter = Filter.And(filter, Filter.Eq(nameof(PushHis.UserID), uid));
            filter = Filter.And(filter, Filter.Eq(nameof(PushHis.NowaDays), nowadays));
            filter = Filter.And(filter, Filter.Eq(nameof(PushHis.PushType), pt));
            //filter = Filter.And(filter, Filter.Eq(nameof(PushHis.PushState), PushState.Pushed));
            return this.GetListAsync(filter: filter, limit: 10000000);
        }

        #endregion

        /// <summary>
        /// 修改推送状态
        /// </summary>
        /// <returns></returns>
        public async Task<bool> UpdatePushHisState(long uid, long nowadays, PushType pt, long mallID, string responseMsg)
        {
            var update = Update.Set(nameof(PushHis.PushState), PushState.Pushed)
                   .Set((nameof(PushHis.ResponseMsgStr)), responseMsg);
            var filter = Filter.And(
                 Filter.Eq(nameof(PushHis.MallID), mallID),
                 Filter.Eq(nameof(PushHis.UserID), uid),
                 Filter.Eq(nameof(PushHis.NowaDays), nowadays),
                 Filter.Eq(nameof(PushHis.PushType), pt),
                 Filter.Eq(nameof(PushHis.PushState), PushState.Waited));
            if (await this.FindOneAndUpdateAsync(filter, update) == null)
            {
                return false;
            }
            return true;
        }
    }
}
