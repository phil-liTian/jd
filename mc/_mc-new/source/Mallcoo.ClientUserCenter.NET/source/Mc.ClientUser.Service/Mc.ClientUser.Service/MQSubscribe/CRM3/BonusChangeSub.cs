using Mc.ClientUser.Business.MQPublish;
using Mc.ClientUser.Business.MQSubscribe;
using Mc.ClientUser.Business.MQSubscribe.Model;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Task;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MQ;
using Mc.ClientUser.MQ.Model.SubModel;
using Mc.ClientUser.MQ.Model.SubModel.CRM3;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.HF.Staging;
using Mc.HF.Staging.Client.Factories;
using Mc.Mall.Code;
using Mc.MessageCenter.Client;
using Mc.MessageCenter.Protocol;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.MQSubscribe.CRM3
{
    public class BonusChangeSub
    {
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

        private static MallCardUpdateTaskRepo mallCardUpdateTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardUpdateTaskRepo>();
            }
        }
        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }

        private static ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }
        private static CRMEventBusTaskRepo crmEventBusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CRMEventBusTaskRepo>();
            }
        }

        public static void Sub()
        {
            Mc.ClientUser.MQ.MQClient.Instance.Subscribe<MQ_SubCRM3_BonusChange>("crm3.bonuschange.usercenter", "crm3.event", "crm3.bonuschange", BonusChange);
        }

        private static bool BonusChange(MQ_SubCRM3_BonusChange sub_BonusChange)
        {
            var task = new CRMEventBusTask()
            {
                MallID = sub_BonusChange.projectId,
                CrmUserID = sub_BonusChange.userRefId,
                BusData = sub_BonusChange.ToBsonDocument(),
                CRMType = 2,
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
            //var mallcard = mallCardRepo.GetAsync(t => t.MallID == sub_BonusChange.projectId && t.IsBindUser == true && t.RefID == sub_BonusChange.userId.ToString()).Result;

            //if (mallcard == null)
            //{
            //    return true;
            //}
            //var request = new ModifyVipBonusModel()
            //{
            //    AfterBonus = sub_BonusChange.usableBonus,
            //    BonusAction = sub_BonusChange.bonusAction,
            //    BusinessSourceData = sub_BonusChange.businessSourceData,
            //    BusinessSourceID = sub_BonusChange.businessSourceId,
            //    CardNo = mallcard.CardNo,
            //    CardRefID = sub_BonusChange.userId.ToString(),
            //    CardTypeID = sub_BonusChange.cardTypeId.ToString(),
            //    CreateTime = sub_BonusChange.changeTime.Value,
            //    Desc = sub_BonusChange.remark,
            //    GetBonus = sub_BonusChange.updatedBonus,
            //    MallID = sub_BonusChange.projectId,
            //    RefID = sub_BonusChange.refId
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
