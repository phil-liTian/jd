using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.MemberPro.Enum;

namespace Mc.MemberPro.Service.Repository
{
    /// <summary>
    /// 付费会员 - 异步仓储
    /// </summary>
    public class MemberPlusRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<MemberPlus, long>
    {
        #region 获取指定的某一条付费会员数据
        /// <summary>
        /// 获取当前用户在当前商场的付费会员信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户UID</param>
        /// <returns></returns>
        public async Task<MemberPlus> GetUseByUID(long mallID, long userID)
        {
            return await base.GetAsync(x => x.MallID == mallID && x.UserID == userID && !x.Del, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 获取指定的付费会员信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<MemberPlus> GetByID(long mallID, long id)
        {
            return await base.GetAsync(x => x.MallID == mallID && x.ID == id && !x.Del);
        }
        #endregion

        #region 购买/续费 付费会员
        /// <summary>
        /// 第一次购买付费会员（新增一条付费会员信息）
        /// </summary>
        /// <param name="memberPlus">付费会员实体</param>
        /// <returns></returns>
        public async Task Add(MemberPlus memberPlus)
        {
            await base.InsertAsync(memberPlus);
        }

        /// <summary>
        /// 付费会员续费
        /// </summary>
        /// <param name="memberPlus">付费会员实体</param>
        /// <returns></returns>
        public async Task Renew(MemberPlus memberPlus)
        {
            var filter = Filter.Where(x => x.ID == memberPlus.ID);
            var update = Update.Set(m => m.UpdateTime, memberPlus.UpdateTime).Set(m => m.EnableTime, memberPlus.EnableTime).Set(m => m.ExpireTime, memberPlus.ExpireTime)
                .Set(m => m.MemberPlusStatus, memberPlus.MemberPlusStatus).Set(m => m.CardLevelID, memberPlus.CardLevelID);
            if (!string.IsNullOrWhiteSpace(memberPlus.IDNumber))
            {
                update = update.Set(x => x.IDNumber, memberPlus.IDNumber).Set(x => x.RealName, memberPlus.RealName);
            }

            await UpdateOneAsync(filter, update);
        }
        #endregion

        #region 冻结/解冻 付费会员
        /// <summary>
        /// 冻结/解冻 付费会员
        /// </summary>
        /// <param name="memberPlus">付费会员实体</param>
        /// <returns></returns>
        public async Task Freeze(long memberPlusID, int status, long updateID, string updateName, DateTime updateTime)
        {
            await base.UpdateOneAsync(x => x.ID == memberPlusID, x => x.Set(m => m.Status, status).Set(m => m.UpdatorID, updateID)
            .Set(m => m.Updator, updateName).Set(m => m.UpdateTime, updateTime));
        }
        #endregion



        /// <summary>
        /// 付费会员生效
        /// </summary>
        /// <returns></returns>
        public async Task<MemberPlus> TakeEffect(long mallID, long userID, long memberPlusID)
        {
            var filter = Filter.Where(x => x.ID == memberPlusID && x.UserID == userID && x.MallID == mallID && x.MemberPlusStatus == MemberPlusStatus.Un_Effect);
            var update = Update.Set(x => x.MemberPlusStatus, MemberPlusStatus.Take_Effect).Set(x => x.UpdateTime, DateTime.Now);

            return await FindOneAndUpdateAsync(filter, update);
        }
    }
}
