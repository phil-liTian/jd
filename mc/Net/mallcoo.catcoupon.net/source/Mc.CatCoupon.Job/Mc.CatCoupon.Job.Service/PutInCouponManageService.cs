using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.CatCoupon.Entity;

namespace Mc.CatCoupon.Job.Service
{
    /// <summary>
    /// 投放券管理服务
    /// </summary>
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

        /// <summary>
        /// 通过券投放券规则ID集合获取券投放详情集合分多次获取
        /// </summary>
        /// <param name="catSendCouponList">投放券规则集合</param>
        /// <returns></returns>
        public async Task<List<GetCouponRuleList_Out>> GetListWithPage(List<CatSendCoupon> catSendCouponList)
        {
            var result = new List<GetCouponRuleList_Out>();
            if (catSendCouponList == null || catSendCouponList.Count == 0)
            {
                return result;
            }
            const int pageSize = 100;
            var curPageIndex = 0;
            var isGoon = true;
            while (isGoon) 
            {
                var skipCount = pageSize * curPageIndex;
                var tempCatSendCouponList = catSendCouponList.Skip(skipCount).Take(pageSize);
                if(tempCatSendCouponList != null && tempCatSendCouponList.Count() > 0)
                {
                    var tmpReslut = await GetList(tempCatSendCouponList.ToList());
                    if(tmpReslut != null && tmpReslut.Count > 0)
                    {
                        result.AddRange(tmpReslut);
                    }
                    curPageIndex++;
                }
                else
                {
                    isGoon = false;
                }
            }
            return result;
        }

        #endregion
     }
}
