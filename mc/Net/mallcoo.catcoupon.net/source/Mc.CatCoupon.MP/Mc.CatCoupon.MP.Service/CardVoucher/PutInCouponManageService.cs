using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Util;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;

namespace Mc.CatCoupon.MP.Service
{
    /// <summary>
    /// 投放券管理服务
    /// </summary>
    [DependencyIoc(typeof(PutInCouponManageService))]
    public class PutInCouponManageService
    {


        #region 通过券投放券规则ID集合获取券投放详情集合

        /// <summary>
        /// 通过券投放券规则ID集合获取券投放详情集合
        /// </summary>
        /// <param name="catSendCouponList">投放券规则集合</param>
        /// <returns></returns>
        public async Task<List<GetCouponRuleList_Out>> GetList(List<CatSendCoupon> catSendCouponList)
        {
            if (catSendCouponList == null || catSendCouponList.Count == 0)
            {
                return null;
            }
            try
            {
                var param = new GetCouponRuleListParam()
                {
                    GetCouponRuleInList = catSendCouponList.Select(x => new GetCouponRuleList_In() { CVRID = x.CardVoucherRuleID, PutInID = x.PICMID }).ToList()
                };

                var response = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleListAsync(param);
                if (response != null && response.Code == Coupon.API.ClientCode.APIClientCode.Success && response.Data != null && response.Data.GetCouponRuleOutList != null)
                {
                    return response.Data.GetCouponRuleOutList;
                }
            }
            catch(Exception ex)
            {
                Util.Log.Error("PutInCouponManageService GetList 发生异常：" + ex.ToString());
            }
            return null;
        }

        #endregion
    }
}
