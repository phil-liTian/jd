using Mc.Park.DiscountService.ContractModel;

namespace Mc.Park.DiscountService.WebApi.StandardService
{
    /// <summary>
    /// 
    /// </summary>
    public interface IFactoryService
    {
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
}
