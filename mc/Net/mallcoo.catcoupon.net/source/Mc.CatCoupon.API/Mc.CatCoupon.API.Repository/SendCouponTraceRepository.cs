using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Repository.Mongo;
using Mc.CatCoupon.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.CatCoupon.API.Repository
{
    /// <summary>
    /// 用户领券时的发券追踪表（用于防止重复发券） 仓储
    /// </summary>
    [DependencyIoc(typeof(SendCouponTraceRepository))]
    public class SendCouponTraceRepository : CatCouponBaseRepositoryAsync_Mongo<SendCouponTrace, string>
    {
        /// <summary>
        /// 批量新增数据
        /// </summary>
        /// <param name="entityList"></param>
        /// <returns></returns>
        public async Task AddBatch(List<SendCouponTrace> entityList)
        {
            await InsertBatchAsync(entityList, writeConcern: WriteConcern.Acknowledged);
        }

        #region 发放结束处理
        /// <summary>
        /// 发放失败
        /// </summary>
        /// <param name="id"></param>
        /// <param name="code"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public async Task SendFail(string id, int code, string msg)
        {
            await SendFinish(id, code, msg, null);
        }

        /// <summary>
        /// 发放成功
        /// </summary>
        /// <param name="id"></param>
        /// <param name="code"></param>
        /// <param name="msg"></param>
        /// <param name="couponID"></param>
        /// <returns></returns>
        public async Task SendSuccess(string id, int code, string msg, long couponID)
        {
            await SendFinish(id, code, msg, couponID);
        }

        /// <summary>
        /// 发放结束
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="code">发券结果code</param>
        /// <param name="msg">code描述</param>
        /// <param name="couponID">发放的券ID</param>
        /// <returns></returns>
        private async Task SendFinish(string id, int code, string msg, long? couponID)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.Code, code).Set(x => x.Msg, msg).Inc(x => x.SendCount, 1);
            if (couponID.HasValue)
            {
                update = update.Set(x => x.CouponID, couponID.Value);
            }

            await UpdateOneAsync(filter, update, writeConcern: WriteConcern.Acknowledged);
        }
        #endregion

        /// <summary>
        /// 获取冻结数据对应的所有发券追踪信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="freezeID">冻结ID</param>
        /// <returns></returns>
        public async Task<List<SendCouponTrace>> GetListByFreezeID(long mallID, long freezeID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.FreezeID == freezeID);
            var sort = Sort.Ascending(x => x.ID);

            return await GetListAsync(filter, sort: sort, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 获取冻结数据对应的所有成功的发券追踪信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="freezeID"></param>
        /// <returns></returns>
        public async Task<List<SendCouponTrace>> GetListByFreezeIDAndSuccess(long mallID, long freezeID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.FreezeID == freezeID && x.CouponID > 0);

            return await GetListAsync(filter);
        }
    }
}
