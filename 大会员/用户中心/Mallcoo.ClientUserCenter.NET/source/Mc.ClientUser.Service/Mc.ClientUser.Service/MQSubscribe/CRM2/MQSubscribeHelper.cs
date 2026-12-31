using Mc.ClientUser.Service.MQSubscribe.CRM3;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.MQSubscribe
{
    public class MQSubscribeHelper
    {
        /// <summary>
        /// 启动订阅
        /// </summary>
        public static void Start()
        {
            //crm2.0 启动订阅
            MemberCardConfigSub.Sub();
            MallCardSub.Sub();
            MallCardAddSub.Sub();
            UserInfoSub.Sub();
            UpdateMobileSub.Sub();
            BonusClearRemindSub.Sub();
            BonusChangeSub.Sub();
            BonusClearInformSub.Sub();
            BonusLimitSub.Sub();
            GradeChangeSub.Sub();
            MemberDeRemindSub.Sub();
            MemberUpRemindSub.Sub();
            BonusVerifySub.Sub();
            IMSRuleEngineSenceSub.Sub();
            ConsumeBonusSub.Sub();
            GradeRetainSub.Sub();

            //crm3 启动订阅
            CRM3.BonusChangeSub.Sub();
            CRM3.BonusVerifySub.Sub();
            CRM3.BonusLimitSub.Sub();
            CRM3.ConsumeBonusSub.Sub();
            CRM3.GradeChangeSub.Sub();
            CRM3.MallCardAddSub.Sub();
            CRM3.MallCardStatusChangeSub.Sub();
            CRM3.MemberCardConfigSub.Sub();
            CRM3.MemberDeRemindSub.Sub();
            CRM3.MemberUpRemindSub.Sub();
            CRM3.UpdateMobileSub.Sub();
            CRM3.UserInfoSub.Sub();
            CRM3.UserRiskTypeUpdateSub.Sub();
            CRM3.UserStateUpdateSub.Sub();
            CRM3.BonusInvalidSub.Sub();
            CRM3.MemberRetainSub.Sub();
            CRM3.BonusClearRemindSub.Sub();
            CRM3.BonusClearInformSub.Sub();
            CRM3.BonusExdeadlineChangeSub.Sub();
        }
    }
}
