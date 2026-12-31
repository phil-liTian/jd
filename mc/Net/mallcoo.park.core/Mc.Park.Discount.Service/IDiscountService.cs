using Mc.Park.DiscountService.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    public interface IDiscountService
    {
        //long[] MallID { get; set; }

        long MallID { get; set; }
        /// <summary>
        /// 查优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request);
        /// <summary>
        /// 核销优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request);
        /// <summary>
        /// 回滚优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request);
    }

    public interface IDiscountService1
    {
        Task<GetStandardRightsResponse> GetDiscounts1(GetStandardRightsRequest request);
        Task<DeductStandardRightsResponse> UseDiscounts1(DeductStandardRightsRequest request);
        Task<RollbackStandardRightsResponse> RollbackDiscounts1(RollbackStandardRightsRequest request);
    }
}
