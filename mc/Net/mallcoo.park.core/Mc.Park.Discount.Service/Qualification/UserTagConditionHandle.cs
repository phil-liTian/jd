using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity.QualificationDiscount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 用户标签
    /// </summary>
    public class UserTagConditionHandle : IQualificationConditionHandle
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
            if (request.UID == 0 || (advancedTerm.TermNameList == null || advancedTerm.TermNameList.Count == 0))
            {
                return canUse;
            }
            if (request.UID > 0)
            {
                try
                {
                    var list = await Mc.BIPark.Service.Client.ServiceClient.GetInstance.GetUserTagListAsync(new  BIPark.Service.ContractModel.GetUserTagListRequest()
                    {
                        mallID = request.MallID,
                        uid = request.UID,
                        isGroup = false
                    });
                    if (list.status == 1 && list.tags?.Count > 0)
                    {
                        List<string> useTags = new List<string>();
                        list.tags.ForEach(item =>
                        {
                            useTags.Add($"{item.tag_group}:{item.tag_name}");
                        });
                        // 取交集
                        var tempList = advancedTerm.TermNameList.Intersect(useTags).ToList();
                        if (tempList?.Count > 0)
                        {
                            canUse = ((advancedTerm.MedalCheckType == 0)
                                || (advancedTerm.MedalCheckType == 2 && advancedTerm.MedalCheckNum.HasValue && tempList?.Count >= advancedTerm.MedalCheckNum.Value)
                                || (advancedTerm.MedalCheckType == 1 && tempList?.Count == advancedTerm.TermNameList.Count));
                        }
                    }
                }
                catch { }
            }

            return canUse;
        }
    }
}
