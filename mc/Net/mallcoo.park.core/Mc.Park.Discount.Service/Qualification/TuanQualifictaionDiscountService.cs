using Mc.Park.DiscountService.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service.Qualification
{
    public class TuanQualifictaionDiscountService: QualificationServiceBase, IDiscountService
    {
        public TuanQualifictaionDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        /// <summary>
        /// 1.基础条件判断
        /// 2.高级条件判断
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            // 获取配置信息
            throw new NotImplementedException();
        }

        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            throw new NotImplementedException();
        }

        public async Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
