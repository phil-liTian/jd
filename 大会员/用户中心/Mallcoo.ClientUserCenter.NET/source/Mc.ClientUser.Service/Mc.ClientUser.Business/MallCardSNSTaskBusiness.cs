using Mc.ClientUser.Entity.Task;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business
{
    public static class MallCardSNSTaskBusiness
    {
        private static MallCardSNSTaskRepo mallCardSNSTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSNSTaskRepo>();
            }
        }
        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }
        
        private static MeiTuanMemberCardConfigRepo meiTuanMemberCardConfigRepo => RepositoryContainer.Resolve<MeiTuanMemberCardConfigRepo>();
        private static DouyinUserSNSInfoRepo douyinUserSNSInfoRepo => RepositoryContainer.Resolve<DouyinUserSNSInfoRepo>();


        public static MallCardSNSTask CreateBonusUpdateTask(long mallId, long userId, double bonus,
            string refId, BonusAction bonusAction, ConsBonusOrigin origin, string tradeNo, string tradeSerialNo)
        {
            var task = new MallCardSNSTask { Act = 2, UserID = userId, MallID = mallId, Bonus = bonus, RefID = refId };
            if (bonusAction == BonusAction.Cost || bonusAction == BonusAction.CostScan
                || bonusAction == BonusAction.CostPhotograph)
            {
                task.ConsBonusOrigin = origin;
                task.TradeNo = tradeNo;
                task.TradeSerialNo = tradeSerialNo;
            }
            return task;
        }

        public static MallCardNotifyRequest CreateNotifyRequest(MallCardSNSTask task)
            => new MallCardNotifyRequest
            {
                UserID = task.UserID, Act = task.Act == 0 ? 2 : task.Act, MallID = task.MallID,
                AuthToken = task.AuthToken, Bonus = task.Bonus, OpenID = task.OpenID,
                RefID = task.RefID, SNSType = task.SNSType, MallCardSNSID = task.MallCardSNSID,
                AliPayTargetTemplateID = task.AliPayTargetTemplateID,
                AliPayMigrationTaskID = task.AliPayMigrationTaskID,
                AliPayH5OpenID = task.AliPayH5OpenID,
                AliPayDeleteTaskCreateTime = task.Act == 3 ? task.CreateTime : (DateTime?)null,
                TradeNo = task.TradeNo,
                TradeSerialNo = task.TradeSerialNo,
                ConsBonusOrigin = task.ConsBonusOrigin
            };

        public static async Task AddTask(MallCardSNSTask task)
        {
            try
            {
                var mallconfig = await mallConfigRepo.GetAsync(t => t.MallID == task.MallID);
                if (mallconfig != null 
                    && (mallconfig.CRMSNSTypeList?.Count > 0
                        || await WxMemberCardBusiness.CheckWxMemberCardConfigIsOpen(task.MallID)
                        || await meiTuanMemberCardConfigRepo.IsEnabledAsync(task.MallID))
                        || await douyinUserSNSInfoRepo.IsEnabledAsync(task.UserID))
                {
                    await mallCardSNSTaskRepo.InsertAsync(task);
                }
            }
            catch (Exception ex)
            {

                throw ex;

            }
        }
    }
}
