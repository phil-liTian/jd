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
    public class BonusExdeadlineChangeSub
    {
        private static UserBusinessPoolRepo userBusinessPoolRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBusinessPoolRepo>();
            }
        }
        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }

        public static void Sub()
        {
            Mc.ClientUser.MQ.MQClient.Instance.Subscribe<MQ_SubCRM3_BonusExdeadlineChange>("crm3.bonusexdeadlinechange.usercenter", "crm3.event", "crm3.bonusexdeadlinechange", BonusExdeadlineChange);
        }

        private static bool BonusExdeadlineChange(MQ_SubCRM3_BonusExdeadlineChange sub_BonusExdeadlineChange)
        {
            var userBusinessPool = userBusinessPoolRepo.GetAsync(t => t.ID == sub_BonusExdeadlineChange.bonusPoolId && t.Status == Mall.Enum.Status.Normal, includeFieldExp: t => new { t.IDList }).Result;
            if (userBusinessPool == null || userBusinessPool.IDList == null || userBusinessPool.IDList.Count == 0)
            {
                return true;
            }

            mallConfigRepo.UpdateManyAsync(t => userBusinessPool.IDList.Contains(t.MallID), MallConfigRepo.Update.Set(t => t.ConsumeDay, sub_BonusExdeadlineChange.bonusExDeadline).Set(t => t.UpdateTime, DateTime.Now)).Wait();
            return true;
        }
    }
}
