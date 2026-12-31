using Mc.ClientUser.Service.ContractModel;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity.QualificationDiscount;
using Mc.Park.Enum.QualificationDiscount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 
    /// </summary>
    public class MemberConditionHandle : IQualificationConditionHandle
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
            if ((request.UID == 0 && request.CardTypeID == 0) 
                || (advancedTerm.TermList == null || advancedTerm.TermList.Count == 0))
            {
                return canUse;
            }

            if (request.CardTypeID == -1 && request.UID > 0)
            {
                try
                {
                    var mallCardRes = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID, ISRealBonus = false });
                    if (mallCardRes.Code == 1 && mallCardRes.Data != null && mallCardRes.Data.CardTypeID.HasValue)
                    {
                        var temp = mallCardRes.Data;
                        canUse = advancedTerm.TermList.Contains(temp.CardTypeID.Value);
                    }
                }
                catch { }
            }
            else
            {
                canUse = advancedTerm.TermList.Contains(request.CardTypeID);
            }

            return canUse;
        }
    }
}
