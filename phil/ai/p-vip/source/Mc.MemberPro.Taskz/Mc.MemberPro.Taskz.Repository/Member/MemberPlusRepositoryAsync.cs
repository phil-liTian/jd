using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.MemberPro.Taskz.Repository
{
    /// <summary>
    /// 付费会员 - 异步仓储
    /// </summary>
    public class MemberPlusRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<MemberPlus, long>
    {
        /// <summary>
        /// 获取指定用户的付费会员数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public async Task<MemberPlus> GetByUser(long mallID, long userID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.UserID == userID && !x.Del);

            return await GetAsync(filter);
        }

        /// <summary>
        /// 作废指定用户的付费会员身份
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="expireTime">过期时间</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人名称</param>
        /// <returns></returns>
        public async Task<MemberPlus> Invalid(long id, DateTime expireTime, long updateID, string updateName)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.MemberPlusStatus, MemberPlusStatus.Lost_Effect).Set(x => x.ExpireTime, expireTime)
                .Set(x => x.UpdatorID, updateID).Set(x => x.Updator, updateName).Set(x => x.UpdateTime, DateTime.Now);

            return await FindOneAndUpdateAsync(filter, update);
        }

        /// <summary>
        /// 变更指定用户的付费会员的有效期结束时间
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="expireTime">到期时间</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人名称</param>
        /// <returns></returns>
        public async Task UpdateExpireTime(long id, DateTime expireTime, long updateID, string updateName)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.ExpireTime, expireTime)
                .Set(x => x.UpdatorID, updateID).Set(x => x.Updator, updateName).Set(x => x.UpdateTime, DateTime.Now);

            await UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 获取付费会员表中所有不重复的MallID集合
        /// </summary>
        /// <returns></returns>
        public async Task<List<long>> GetAllMallID()
        {
            return await base.DistinctAsync<long>(x => x.MallID, null);
        }

        #region 付费会员自动过期
        /// <summary>
        /// 获取指定数量的待过期的付费会员实体
        /// </summary>
        /// <param name="mallIDList">商场ID集合</param>
        /// <param name="expireTime">过期时间</param>
        /// <param name="limit">获取条数</param>
        /// <returns></returns>
        public async Task<List<MemberPlus>> GetExpireByTime(List<long> mallIDList, DateTime expireTime, int limit)
        {
            var filter = Filter.Where(x => mallIDList.Contains(x.MallID) && x.MemberPlusStatus == MemberPlusStatus.Take_Effect && x.ExpireTime <= expireTime);
            var projection = Projection.Include(x => x.ID).Include(x => x.MallID).Include(x => x.UserID).Include(x => x.ExpireTime);

            return await GetListAsync(filter, projection, limit: limit, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 根据主键集合批量过期付费会员信息
        /// </summary>
        /// <param name="ids">付费会员主键ID集合</param>
        /// <param name="expireTime">过期时间</param>
        /// <returns></returns>
        public async Task ExpireByIDs(List<long> ids, DateTime expireTime)
        {
            await base.UpdateManyAsync(x => ids.Contains(x.ID), x => x.Set(m => m.MemberPlusStatus, MemberPlusStatus.Expire).Set(m => m.UpdateTime, expireTime));
        }
        #endregion

        #region 根据主键集合批量获取付费会员信息
        /// <summary>
        /// 根据主键集合批量获取付费会员信息
        /// </summary>
        /// <param name="ids">付费会员主键ID集合</param>
        /// <returns></returns>
        public async Task<List<MemberPlus>> GetListByIDs(List<long> ids)
        {
            return await base.GetListAsync(x => ids.Contains(x.ID));
        }
        #endregion

        /// <summary>
        /// 分页获取即将过期的付费会员集合
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="expireStartTime">付费会员即将过期开始时间</param>
        /// <param name="expireEndTime">付费会员即将过期结束时间</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页条数</param>
        /// <returns></returns>
        public async Task<List<MemberPlus>> GetListByBeAboutToExpire(long mallID, DateTime expireStartTime, DateTime expireEndTime, int pageIndex, int pageSize)
        {
            var skipCount = (pageIndex - 1) * pageSize;
            return await base.GetListAsync(x => x.MallID == mallID && !x.Del && x.ExpireTime > expireStartTime && x.ExpireTime < expireEndTime, limit: pageSize, skip: skipCount);
        }
    }
}
