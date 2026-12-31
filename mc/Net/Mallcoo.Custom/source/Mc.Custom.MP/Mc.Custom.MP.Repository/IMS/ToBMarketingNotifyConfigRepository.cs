using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.IMS;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.IMS
{
    public class ToBMarketingNotifyConfigRepository : MLong_CustomRepostory<IMSToBMarketingNotifyConfig>
    {
        public async Task SaveAsync(IMSToBMarketingNotifyConfig entity)
        {
            if (entity.ID > 0)
            {
                var updater = Update
                    .Set(o => o.Name, entity.Name)
                    .Set(o => o.IMSRuleID, entity.IMSRuleID)
                    .Set(o => o.NotifyUsers, entity.NotifyUsers)
                    .Set(o => o.IsSendSMS, entity.IsSendSMS)
                    .Set(o => o.IsSendWeChat, entity.IsSendWeChat)
                    .Set(o => o.IsSendEmail, entity.IsSendEmail)
                    .Set(o => o.EmailTemplate, entity.EmailTemplate)
                    .Set(o => o.UpdatorID, entity.CreatorID)
                    .Set(o => o.Updator, entity.Creator)
                    .Set(o => o.UpdateTime, DateTime.Now);
                await UpdateOneAsync(o => o.ID == entity.ID, update: updater);
            }
            else
            {
                entity.Status = Enum.BasicStatus.Disabled;
                entity.CreateTime = DateTime.Now;
                await InsertAsync(entity);
            }
        }

        public async Task ChangeStatusAsync(IMSToBMarketingNotifyConfig entity)
        {
            if (entity.ID > 0)
            {
                var updater = Update
                    .Set(o => o.Status, entity.Status)
                    .Set(o => o.UpdatorID, entity.CreatorID)
                    .Set(o => o.Updator, entity.Creator)
                    .Set(o => o.UpdateTime, DateTime.Now);
                await UpdateOneAsync(o => o.ID == entity.ID, update: updater);
            }
        }
        public async Task DeleteAsync(IMSToBMarketingNotifyConfig entity)
        {
            if (entity.ID > 0)
            {
                var updater = Update
                    .Set(o => o.IsDel, true)
                    .Set(o => o.UpdatorID, entity.CreatorID)
                    .Set(o => o.Updator, entity.Creator)
                    .Set(o => o.UpdateTime, DateTime.Now);
                await UpdateOneAsync(o => o.ID == entity.ID, update: updater);
            }
        }
    }
}
