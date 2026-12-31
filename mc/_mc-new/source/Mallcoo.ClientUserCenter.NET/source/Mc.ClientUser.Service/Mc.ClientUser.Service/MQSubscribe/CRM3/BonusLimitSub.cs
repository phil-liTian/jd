using Mc.ClientUser.Business.MQSubscribe.Model;
using Mc.ClientUser.Entity;
using Mc.ClientUser.MQ.Model.SubModel;
using Mc.ClientUser.MQ.Model.SubModel.CRM3;
using Mc.ClientUser.Repository;
using Mc.Mall.Enum;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.MQSubscribe.CRM3
{
    /// <summary>
    ///积分超上限事件订阅-云集团
    /// </summary>
    public class BonusLimitSub
    {
        #region 仓储
        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        #endregion
        public static void Sub()
        {
            Mc.ClientUser.MQ.MQClient.Instance.Subscribe<MQ_SubCRM3_BonusLimit>("crm3.bonuslimit.usercenter", "crm3.event", "crm3.bonuslimit", SendBonusLimitMQ);
        }

        /// <summary>
        /// 积分超上限事件订阅
        /// </summary>
        private static bool SendBonusLimitMQ(MQ_SubCRM3_BonusLimit sub_BonusLimit)
        {
            var request = new BonusLimitModel()
            {
                BonusLimitActionType = sub_BonusLimit.limitActionType,
                BonusLimitObjType = sub_BonusLimit.limitObjType,
                BonusLimitSceneType = sub_BonusLimit.limitSceneType,
                BonusLimitTimeType = sub_BonusLimit.limitTimeType,
                CurBonusAction = sub_BonusLimit.curBonusAction,
                Desc = sub_BonusLimit.remark,
                LimitBonusAction = sub_BonusLimit.bonusAction,
                MallID = sub_BonusLimit.projectId,
                RefID = sub_BonusLimit.userRefId,
                RuleValue = sub_BonusLimit.ruleValue,
                ShopID = sub_BonusLimit.shopId.HasValue ? sub_BonusLimit.shopId.Value : 0,
                Value = sub_BonusLimit.value
            };
            var res = Mc.ClientUser.Business.MQSubscribe.BonusLimitSub.Sub(request).Result;
            return true;
        }
    }
}
