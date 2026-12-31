using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity.QualificationDiscount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    public class ConsumptionConditionHandle : IQualificationConditionHandle
    {
        static readonly int pageSize = 2000;

        public async Task<bool> ConditionHandle(GetStandardRightsRequest request, AdvancedTerm advancedTerm)
        {
            bool canUse = false;
            //基础信息检查
            if (request.UID == 0)
            {
                return canUse;
            }
            if (request.UID > 0)
            {
                // 根据消费记录进行优惠发放,当日消费满
                try
                {
                    double consumeTotalAmount = 0;
                    // 接口返回金额为元
                    var list = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetConsumeBonusListAsync(new ClientUser.Service.ContractModel.GetConsumeBonusModelRequest()
                    {
                        MallID = request.MallID,
                        UserID = request.UID,
                        ConsumeStartTime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd") + " 00:00:00"),
                        ConsumeEndTime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd") + " 23:59:59"),
                        PageSize = pageSize,
                    });
                    if (list.Code == 1 && list.Data?.Count > 0)
                    {
                        var cList = list.Data.ConsBonusDetailList;
                        if (cList?.Count > 0)
                        {
                            consumeTotalAmount = (cList.Sum(x => x.Amount));
                        }
                    }
                    canUse = consumeTotalAmount >= advancedTerm.ConsumAmount;
                }
                catch { }
            }

            return canUse;
        }
    }
}
