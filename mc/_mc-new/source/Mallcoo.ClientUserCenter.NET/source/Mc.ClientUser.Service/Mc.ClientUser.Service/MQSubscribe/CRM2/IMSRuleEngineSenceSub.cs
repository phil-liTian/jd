using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MQ;
using Mc.ClientUser.MQ.Model.SubModel;
using Mc.ClientUser.Repository;
using Mc.Mall.Code;
using Mc.MessageCenter.Client;
using Mc.MessageCenter.Protocol;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;
using MongoDB.Driver;
using Newtonsoft.Json;

namespace Mc.ClientUser.Service.MQSubscribe
{
    /// <summary>
    /// IMS规则引擎感知(标记异常用户)
    /// </summary>
    public class IMSRuleEngineSenceSub
    {
        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        private static BonusHistoryUserRepo bonusHistoryUserRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }
        private static ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }
        private static ConsBonusHistoryRepo consBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsBonusHistoryRepo>();
            }
        }

        private static ConsumeRepo consumeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeRepo>();
            }
        }
        private static CsTicketBonusRepo csTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CsTicketBonusRepo>();
            }
        }
        private static PosTicketBonusRepo posTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PosTicketBonusRepo>();
            }
        }

        public static void Sub()
        {
            //Mc.ClientUser.MQ.MQClient.Instance.mqclient.Subscribe<MQ_Sub_IMSRuleEngineSence>("RuleEngine.Sence.usercenter", "RuleEngine", "RuleEngine.Sence", IMSRuleEngineSence);
            Mc.ClientUser.MQ.MQClient.Instance.mqclient.Subscribe("RuleEngine.Sence.usercenter", "RuleEngine", "RuleEngine.Sence", IMSRuleEngineSence);
        }

        /// <summary>
        /// 序列化设置
        /// </summary>
        private static readonly JsonSerializerSettings settings = new JsonSerializerSettings()
        {
            NullValueHandling = NullValueHandling.Ignore,
        };

        /// <summary>
        /// IMS规则引擎感知(标记异常用户)
        /// 所以返回True消费掉消息防止堆积
        /// </summary>
        /// <param name="sub_IMSRuleEngineSence"></param>
        /// <returns></returns>
        private static bool IMSRuleEngineSence(string sub_IMSRuleEngineSenceStr)
        {
            MQ_Sub_IMSRuleEngineSence sub_IMSRuleEngineSence = new MQ_Sub_IMSRuleEngineSence();
            try
            {
                sub_IMSRuleEngineSence = JsonConvert.DeserializeObject<MQ_Sub_IMSRuleEngineSence>(sub_IMSRuleEngineSenceStr, settings);
            }
            catch (Exception ex)
            {
                Mc.ClientUser.Util.Loger.GetInstance.LogError(ex, ex.Message);
                return true;
            }

            //对象参数验证
            if (sub_IMSRuleEngineSence == null
                || sub_IMSRuleEngineSence.MallID <= 0
                || sub_IMSRuleEngineSence.UserID <= 0
                || string.IsNullOrEmpty(sub_IMSRuleEngineSence.Sence)
                )
            {
                return true;
            }
            //商场信息
            var mall = mallRepo.GetAsync(t => t.ID == sub_IMSRuleEngineSence.MallID && t.Status == Status.Normal).Result;
            if (mall == null)
            {
                return true;
            }

            //会员信息
            var mallCard = mallCardRepo.GetAsync(t => t.MallID == sub_IMSRuleEngineSence.MallID && t.UID == sub_IMSRuleEngineSence.UserID && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred).Result;
            if (mallCard == null)
            {
                return true;
            }
            var userContext = ThirdPartAgent.ThirdPartContext.GetUserHelper(sub_IMSRuleEngineSence.MallID).Result;
            //判断场景是否包含标识异常用户
            if (sub_IMSRuleEngineSence.Sence.Split(',').Contains("2"))
            {
                ////EventName!=ConsumeBonus消费积分&&EventName!=PointModify积分变更
                //if (sub_IMSRuleEngineSence.EventName != "ConsumeBonus" && sub_IMSRuleEngineSence.EventName != "PointModify")
                //{
                //    return true;
                //}              


                var response = userContext.CreateRiskUserAuditHistory(mallCard, sub_IMSRuleEngineSence);
            }
            else if (sub_IMSRuleEngineSence.Sence.Split(',').Contains("6"))
            {
                bool isAudit = false;
                var user_crm = userContext.GetbyUserId(sub_IMSRuleEngineSence.MallID, mallCard.RefID).Result;
                if (user_crm != null)
                {
                    if (user_crm.BlackWhite == 2)
                    {
                        isAudit = true;
                        var response = userContext.CreateRiskUserAuditHistory(mallCard, sub_IMSRuleEngineSence);
                    }
                }
                if (!isAudit)
                {
                    var response1 = userContext.RiskuserInsert(mallCard, sub_IMSRuleEngineSence, 1);
                }
            }
            return true;
        }
    }
}
