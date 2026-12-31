using Mc.MemberPro.Code.Common;
using Mc.MemberPro.ContractModel.Service.V1.MemberPlus;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity.QualificationDiscount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    public class PaidMemberConditionHandle : IQualificationConditionHandle
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <param name="advancedTerm"></param>
        /// <returns></returns>
        public async Task<bool> ConditionHandle(GetStandardRightsRequest request, AdvancedTerm advancedTerm)
        {
            bool canUse = false;
            //基础信息检查
            if (request.UID == 0 || (advancedTerm.TermList == null || advancedTerm.TermList.Count == 0))
            {
                return canUse;
            }

            if (request.UID > 0)
            {
                try
                {
                    var paidMemberInfo = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUIDAsync(new GetInfoByUIDRequest()
                    {
                        MallID = request.MallID,
                        UserID = request.UID
                    });
                    if (paidMemberInfo.Code == 1 && paidMemberInfo.Data != null && paidMemberInfo.Data.MemberPlusStatus == MemberPlusStatusC.Take_Effect)
                    {
                        canUse = advancedTerm.TermList.Contains(paidMemberInfo.Data.CardLevelID);
                    }
                }
                catch{}
            }
            return canUse;
        }
    }
}
