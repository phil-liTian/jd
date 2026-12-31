using Mc.Custom.MP.Repository;
using Mc.Custom.MP.Repository.WeiXin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.Custom.Entity.WeiXin;

namespace Mc.Custom.MP.Business
{
    public class WeiXinBusiness
    {
        private static WeiXinMemberCardConfigRepository weixinMemberCardConfigRepository = MongoDB.Repository.RepositoryContainer.Resolve<WeiXinMemberCardConfigRepository>();
        private static WeiXinPayGiveMemberRepository weixinPayGiveMemberRepository = MongoDB.Repository.RepositoryContainer.Resolve<WeiXinPayGiveMemberRepository>();
        private static TemplateMessageConfigRepository templateMessageConfigRepository = MongoDB.Repository.RepositoryContainer.Resolve<TemplateMessageConfigRepository>();

        private static WeiXinMemberCardActivateConfigRepository weixinMemberCardActivateConfigRepository = MongoDB.Repository.RepositoryContainer.Resolve<WeiXinMemberCardActivateConfigRepository>();

        #region 微信会员卡

        /// <summary>
        /// 获取商场微信会员卡设置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async static Task<Mc.Custom.Entity.WeiXin.WeiXinMemberCardConfig> GetMemberCardConfigAsync(long mallID)
        {
            return await weixinMemberCardConfigRepository.GetAsync(o => o.MallID == mallID);
        }

        public async static Task<List<Mc.Custom.Entity.WeiXin.WeiXinMemberCardConfig>> GetAllAsync()
        {
            return await weixinMemberCardConfigRepository.GetListAsync();
        }

        public static async Task<bool> SaveMemberCardConfigAsync(Mc.Custom.Entity.WeiXin.WeiXinMemberCardConfig weixinMemberCardConfig)
        {
            if (!string.IsNullOrEmpty(weixinMemberCardConfig.background_pic_url))
            {
                if (weixinMemberCardConfig.ID > 0)
                {
                    await weixinMemberCardConfigRepository.UpdateMemberCardConfigAsync(weixinMemberCardConfig);
                    return true;
                }
                else
                {
                    weixinMemberCardConfig.CreateTime = DateTime.Now;
                    await weixinMemberCardConfigRepository.InsertAsync(weixinMemberCardConfig);
                    return true;
                }
            }
            return false;
        }

        public static async Task ChangeMemberCardCardIDAsync(long id, long mallId, string cardId)
        {
            var config = await weixinMemberCardConfigRepository.GetAsync(o => o.ID == id && o.MallID == mallId);
            if (config != null)
            {
                if (config.card_id_olds == null)
                {
                    config.card_id_olds = new List<string>();
                }
                if (!string.IsNullOrWhiteSpace(config.card_id))
                {
                    if (!config.card_id_olds.Contains(config.card_id))
                    {
                        config.card_id_olds.Add(config.card_id);
                    }
                }
                config.card_id = cardId;
            }
            await weixinMemberCardConfigRepository.UpdateOneAsync(o => o.ID == id && o.MallID == mallId, WeiXinMemberCardConfigRepository.Update.Set(o => o.card_id, config.card_id).Set(o => o.card_id_olds, config.card_id_olds));
        }

        public static async Task<List<Mc.Custom.Entity.WeiXin.WeiXinMemberCardConfig>> GetList(long? mallID)
        {
            return await weixinMemberCardConfigRepository.GetListAsync(mallID);
        }

        public static async Task<Entity.WeiXin.WeiXinPayGiveMember> GetPayGiveMemberConfig(long mallID)
        {
            return await weixinPayGiveMemberRepository.GetAsync(o => o.MallID == mallID);
        }

        public static async Task<Entity.WeiXin.WeiXinPayGiveMember> SavePayGiveMember(Entity.WeiXin.WeiXinPayGiveMember model)
        {
            if (model.ID > 0)
            {
                await weixinPayGiveMemberRepository.UpdateOne(model);
            }
            else
            {
                await weixinPayGiveMemberRepository.InsertOne(model);
            }
            return await weixinPayGiveMemberRepository.GetAsync(o => o.MallID == model.MallID);
        }

        public static async Task RemovePayGiveMember(long ID, long MallID)
        {
            await weixinPayGiveMemberRepository.DeleteOneAsync(o => o.ID == ID && o.MallID == MallID);
        }

        public static async Task<WeiXinMemberCardActivateConfig> GetWeiXinMemberCardActivateConfig(long mallId)
        {
            return await weixinMemberCardActivateConfigRepository.GetAsync(o => o.MallID == mallId);
        }
        public static async Task SaveMemberCardActivateConfig(WeiXinMemberCardActivateConfig config)
        {
            await weixinMemberCardActivateConfigRepository.UpdateOne(config);
        }
        #endregion

        #region 模板消息
        public static async Task<TemplateMessageConfig> GetTemplateMessageConfig(long mallId, string module)
        {
            return await templateMessageConfigRepository.GetAsync(o => o.MallID == mallId && o.Module == module);
        }

        public static async Task SaveTemplateMessageConfig(TemplateMessageConfig entity)
        {
            if (entity.ContentParams == null)
            {
                entity.ContentParams = new List<Entity.WeiXin.TemplateMessageContentItemModel>();
            }
            await templateMessageConfigRepository.Save(entity);
        }


        #endregion
    }
}
