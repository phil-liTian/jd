using Mc.CatCoupon.Util;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCVR;
using MongoDB.Driver;

namespace Mc.CatCoupon.MP.Service
{
    #region 卡券规则信息服务

    /// <summary>
    /// 卡券规则信息服务
    /// </summary>
    [DependencyIoc(typeof(CardVoucherRuleService))]
    public class CardVoucherRuleService
    {

        #region 根据卡券规则ID查询

        /// <summary>
        /// 根据卡券规则ID查询
        /// </summary>
        /// <param name="idList">规则ID集合</param>
        /// <returns></returns>
        public async Task<List<GetCouponRuleList_Out>> GetListByIDList(List<long> idList)
        {
            try
            {
                var param = new GetCouponRuleListParam()
                {
                    GetCouponRuleInList = idList.Select(x => new GetCouponRuleList_In() { CVRID = x }).ToList()
                };

                var response = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleListAsync(param);
                if (response != null && response.Code == Coupon.API.ClientCode.APIClientCode.Success && response.Data != null && response.Data.GetCouponRuleOutList != null)
                {
                    return response.Data.GetCouponRuleOutList;
                }
            }
            catch (Exception ex)
            {
                Util.Log.Error("CardVoucherRuleService GetList 发生异常：" + ex.ToString());
            }
            return null;
        }



        #endregion
        public List<CVRByMallIDAndIDs> GetListByMallIDAndIDs(long mallID, List<long> idList)
        {
            try
            {
                var param = new CVRByMallIDAndIDsParam()
                {

                    CVRSearchList = idList.Select(x => new CVRSearch() { MallID = mallID, CVRID = x }).ToList()
                };

                var response = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CVRByMallIDAndIDs(param);
                if (response != null && response.Code == Coupon.API.ClientCode.APIClientCode.Success && response.Data != null && response.Data.CVRModelList != null)
                {
                    return response.Data.CVRModelList;
                }
            }
            catch (Exception ex)
            {
                Util.Log.Error("CardVoucherRuleService GetListByIDList 发生异常：" + ex.ToString());
            }
            return null;
        }

    }

    #endregion
}
