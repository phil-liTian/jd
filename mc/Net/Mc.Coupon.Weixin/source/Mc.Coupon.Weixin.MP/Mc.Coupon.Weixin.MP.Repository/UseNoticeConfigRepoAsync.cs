using Mc.Coupon.Weixin.Entity.Config;
using Mc.Coupon.Weixin.Enum.WxCoupon;
using Mc.Coupon.Weixin.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.Coupon.Weixin.MP.Repository
{
    /// <summary>
    /// 券核销结果通知三方配置仓储
    /// </summary>
    public class UseNoticeConfigRepoAsync : WxCouponBaseRepository_MongoAsync<UseNoticeConfig, long>
    {
        /// <summary>
        /// 获取指定类别的配置信息
        /// </summary>
        /// <param name="noticeType"></param>
        /// <returns></returns>
        public async Task<UseNoticeConfig> GetByNoticeType(NoticeType noticeType)
        {
            var filter = Filter.Where(x => x.NoticeType == noticeType && !x.Del);
            return await GetAsync(filter);
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Add(UseNoticeConfig entity)
        {
            await InsertAsync(entity);
        }

        /// <summary>
        /// 变更一条指定的数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task UpdateByID(UseNoticeConfig entity)
        {
            var filter = Filter.Where(x => x.ID == entity.ID && x.NoticeType == entity.NoticeType && !x.Del);

            var update = Update.Set(x => x.RuleIDs, entity.RuleIDs)
                .Set(x => x.PubKey, entity.PubKey)
                .Set(x => x.IdentityID, entity.IdentityID)
                .Set(x => x.Url, entity.Url);

            await UpdateOneAsync(filter, update);
        }

    }
}
