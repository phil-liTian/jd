using Mc.Medal.Service.ContractModel;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity.QualificationDiscount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    public class MedalConditionHandle : IQualificationConditionHandle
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
                    var list = await Mc.Medal.Service.Client.ServiceClient.GetInstance.GetUserMedalListByUserIDAsync(new Medal.Service.ContractModel.GetMedalListByUserIDRequest()
                    {
                        mallID = request.MallID,
                        userID = request.UID
                    });
                    if (list.Code == 1 && list.Data?.Count > 0)
                    {
                        List<MedalListByUserID> cListX = new List<MedalListByUserID>();
                        for (int i = 0; i < list.Data.Count; i++)
                        {
                            var itemMedal = list.Data[i];
                            if (!string.IsNullOrWhiteSpace(itemMedal.expireDateTime))
                            {
                                try
                                {
                                    if (DateTime.Parse(itemMedal.expireDateTime) > DateTime.Now)
                                    {
                                        cListX.Add(itemMedal);
                                    }
                                }
                                catch { }
                            }
                            else
                            {
                                cListX.Add(itemMedal);
                            }
                        }
                        var cList = cListX.Select(x => x.medalID).ToList();
                        if (cList?.Count > 0)
                        {
                            var tempList = advancedTerm.TermList.Intersect(cList).ToList();
                            if (tempList?.Count > 0)
                            {
                                canUse = ((advancedTerm.MedalCheckType == 0) 
                                    || (advancedTerm.MedalCheckType == 2 && advancedTerm.MedalCheckNum.HasValue && tempList?.Count >= advancedTerm.MedalCheckNum.Value)
                                    || (advancedTerm.MedalCheckType == 1 && tempList?.Count == advancedTerm.TermList.Count));
                            }
                        }
                    }
                }
                catch { }
            }

            return canUse;
        }
    }
}
