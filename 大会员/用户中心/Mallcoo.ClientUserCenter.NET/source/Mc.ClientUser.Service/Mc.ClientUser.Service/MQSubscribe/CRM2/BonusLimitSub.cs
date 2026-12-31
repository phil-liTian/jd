using Mc.ClientUser.Business.MQSubscribe.Model;
using Mc.ClientUser.Entity;
using Mc.ClientUser.MQ.Model.SubModel;
using Mc.ClientUser.Repository;
using Mc.Mall.Enum;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.MQSubscribe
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
            Mc.ClientUser.MQ.MQClient.Instance.Subscribe<MQ_Sub_BonusLimit>("crm2.bonuslimit.usercenter", "crm2", "crm2.bonuslimit", SendBonusLimitMQ);
        }

        /// <summary>
        /// 积分超上限事件订阅
        /// </summary>
        private static bool SendBonusLimitMQ(MQ_Sub_BonusLimit sub_BonusLimit)
        {
            var request = new BonusLimitModel()
            {
                BonusLimitActionType = sub_BonusLimit.BonusLimitActionType,
                BonusLimitObjType = sub_BonusLimit.BonusLimitObjType,
                BonusLimitSceneType = sub_BonusLimit.BonusLimitSceneType,
                BonusLimitTimeType = sub_BonusLimit.BonusLimitTimeType,
                CurBonusAction = sub_BonusLimit.CurBonusAction,
                Desc = sub_BonusLimit.Desc,
                LimitBonusAction = sub_BonusLimit.BonusAction,
                MallID = sub_BonusLimit.MallID,
                RefID = sub_BonusLimit.UserID.ToString(),
                RuleValue = sub_BonusLimit.RuleValue,
                ShopID = sub_BonusLimit.ShopID.HasValue?sub_BonusLimit.ShopID.Value:0,
                Value = sub_BonusLimit.Value
            };
            var res = Mc.ClientUser.Business.MQSubscribe.BonusLimitSub.Sub(request).Result;
            return true;
        }
    }
}
