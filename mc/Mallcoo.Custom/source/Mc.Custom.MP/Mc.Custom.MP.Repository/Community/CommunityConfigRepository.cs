using Mallcoo.BzLog.AOP;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Community;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.Community
{
    public class CommunityConfigRepository : CustomBaseRepository_Mongo<CommunityConfig, long>
    {

        /// <summary>
        /// 根据mallID获取社群配置
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<CommunityConfig> GetConfigByMallID(long mallID)
        {
            return await base.GetAsync(e => e.MallID == mallID);
        }
        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        [BzLogAdviceAsync(
            BzType = 37,
            ConnName = "MongoDB_SP_Mall",
            DBName = "SP_Custom",
            EntityName = "Mc.Custom.Entity.Community.CommunityConfig")]
        public async Task UpdateComponentAsync(long id, CommunityConfig model)
        {
            await FindOneAndUpdateAsync(e => e.ID == id, Update.Set(x=>x.PublishBtnPhoto, model.PublishBtnPhoto).Set(x=>x.TopicIDList,model.TopicIDList).Set(x=>x.BannerList,model.BannerList).Set(x => x.UpdateTime, model.UpdateTime).Set(x => x.Updator, model.Updator).Set(x => x.IsRewardBonus, model.IsRewardBonus).Set(x => x.RewardBonus, model.RewardBonus).Set(x => x.UpdatorID, model.UpdatorID).Set(x=>x.RewardLimit,model.RewardLimit));
        }
        /// <summary>
        /// 根据UpdateType变更操作
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        [BzLogAdviceAsync(
         BzType = 37,
         ConnName = "MongoDB_SP_Mall",
         DBName = "SP_Custom",
         EntityName = "Mc.Custom.Entity.Community.CommunityConfig")]
        public async Task UpdateComponentField(long id, CommunityConfig model)
        {
            UpdateDefinition<CommunityConfig> update = Update.Set(x => x.UpdateTime, model.UpdateTime).Set(x => x.Updator, model.Updator).Set(x => x.UpdatorID, model.UpdatorID);
            switch (model.UpdateType)
            {
                case 1:
                    update=update.Set(x => x.PublishBtnPhoto, model.PublishBtnPhoto).Set(x => x.IsShowPublishBtn, model.IsShowPublishBtn).Set(x => x.ShareContent, model.ShareContent)
                        .Set(x=>x.IsNeedAuditComment,model.IsNeedAuditComment).Set(x => x.IsNeedAuditContent, model.IsNeedAuditContent).Set(x=>x.Introduction,model.Introduction);
                    break;
                case 2:
                    update=update.Set(x => x.BannerList, model.BannerList).Set(x => x.TopicIDList, model.TopicIDList).Set(x=>x.HotTopic,model.HotTopic).Set(x => x.IsShowHotTopic, model.IsShowHotTopic);
                    break;
                case 3:
                    update=update.Set(x => x.IsRewardBonus, model.IsRewardBonus).Set(x => x.RewardBonus, model.RewardBonus)
                        .Set(x => x.IsRewardCoupon, model.IsRewardCoupon).Set(x => x.CouponRuleList, model.CouponRuleList)
                        .Set(x => x.IsRewardGame, model.IsRewardGame).Set(x => x.RewardGameList, model.RewardGameList)
                        .Set(x => x.RewardLimit, model.RewardLimit).Set(x=>x.RewardAllBonusLimit,model.RewardAllBonusLimit).Set(x => x.RewardRule, model.RewardRule);
                    break;
                default:
                    break;
            }
            await FindOneAndUpdateAsync(e => e.ID == id, update);
        }


        /// <summary>
        /// 设置审核状态为false
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [BzLogAdviceAsync(
    BzType = 37,
    ConnName = "MongoDB_SP_Mall",
    DBName = "SP_Custom",
    EntityName = "Mc.Custom.Entity.Community.CommunityConfig")]
        public async Task UpdateNeedAudit(long id,long updatorId) {
            UpdateDefinition<CommunityConfig> update = Update.Set(x => x.IsNeedAuditComment, false).Set(x => x.IsNeedAuditContent, false).Set(x => x.Updator,"变动研发配置").Set(x => x.UpdatorID, updatorId).Set(x => x.UpdateTime, DateTime.Now);
            await FindOneAndUpdateAsync(e => e.ID == id, update);
        }
    }
}
