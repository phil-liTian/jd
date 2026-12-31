using System;
using System.Threading;
using Mc.ClientUser.Entity.Task;
using Mc.ClientUser.MQ.Model.SubModel;
using Mc.ClientUser.Repository;
using Mc.HF.Staging;
using Mc.HF.Staging.Client.Factories;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;

namespace Mc.ClientUser.Service.MQSubscribe
{
    public class BonusChangeSub
    {
        #region 仓储初始化


        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        private static BonusHistoryUserRepo bonushistoryuserrep
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }
        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }
        private static CRMEventBusTaskRepo crmEventBusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CRMEventBusTaskRepo>();
            }
        }

        #endregion

        public static void Sub()
        {
            Mc.ClientUser.MQ.MQClient.Instance.Subscribe<MQ_Sub_BonusHistoryUser>("crm2.bonuschange.usercenter", "crm2", "crm2.bonuschange", BonusChange);
        }

        private static bool BonusChange(MQ_Sub_BonusHistoryUser sub_BonusHistoryUser)
        {
            var task = new CRMEventBusTask()
            {
                MallID = sub_BonusHistoryUser.MallID,
                CrmUserID = sub_BonusHistoryUser.UserID.ToString(),
                BusData = sub_BonusHistoryUser.ToBsonDocument(),
                CRMType = 1,
                BusinessType = 3,
                IsLocked = true
            };

            crmEventBusTaskRepo.InsertAsync(task, writeConcern: WriteConcern.W1).Wait();

            var request = new StagingRequestInt64
            {
                Data = task.ID,
                Suffix = "CRMEventBusTask_BonusChange",
                MallID = task.MallID,
                RouteUrl = "/BonusChange/Dequeue"//_defaultRouteUrl
            };

            var result = StagingServiceFactory.Instance.SendAsync(request).Result;
            if (result.IsFailed())
            {
                crmEventBusTaskRepo.DeleteOneAsync(t => t.ID == task.ID);
                System.Threading.Thread.Sleep(1000);
                return false;
            }

            return true;
            //var mallcard = mallCardRepo.GetAsync(t => t.MallID == sub_BonusHistoryUser.MallID && t.IsBindUser == true && t.RefID == sub_BonusHistoryUser.UserID.ToString()).Result;
            //if (mallcard == null)
            //{
            //    return true;
            //}

            //var request = new ModifyVipBonusModel()
            //{
            //    AfterBonus = sub_BonusHistoryUser.Bonus,
            //    BonusAction = sub_BonusHistoryUser.BonusAction,
            //    BusinessSourceData = sub_BonusHistoryUser.BusinessSourceData,
            //    BusinessSourceID = sub_BonusHistoryUser.BusinessSourceID.ToString(),
            //    CardNo = sub_BonusHistoryUser.CardNO,
            //    CardRefID = sub_BonusHistoryUser.UserID.ToString(),
            //    CardTypeID = sub_BonusHistoryUser.CardTypeID.ToString(),
            //    CreateTime = sub_BonusHistoryUser.BonusTime.Value,
            //    Desc = sub_BonusHistoryUser.Desc,
            //    GetBonus = sub_BonusHistoryUser.GetBonus,
            //    MallID = sub_BonusHistoryUser.MallID,
            //    RefID = sub_BonusHistoryUser.RefID
            //};

            //var bres = ModifyVipBonusSub.Sub(request).Result;

            //#region 触发会员数据同步
            ////同步会员数据
            //var res = MallCardService.GetMallCard(new MallCardGetRequest()
            //{
            //    MallID = mallcard.MallID,
            //    Mobile = mallcard.Mobile,
            //    UserID = mallcard.UID,
            //    ISRealBonus = true
            //}).Result;
            //#endregion

            //return true;
        }
    }
}
