using Mc.Mall.Code;
using Mc.MallCardHelper;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.DiscountService.HostCore.StandardService;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using MongoDB.Driver;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.DiscountService.HostCore.ThirdService
{
    /// <summary>
    /// 龙盛国际商业广场 正式|10070
    /// </summary>
    public class LsgjDiscountFacotry : BasicParkService
    {
        /// <summary>
        /// 查询优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
            result.Data.ShowType = 0;
            result.Data.Status = true;
            result.Data.IsShow = true;
            RightsModel m = new RightsModel();
            m.OrderRecord = request.OrderRecord;
            m.RightsID = "lsgjId";//权益编号
            m.RightsType = 0;//停车计费类型
            m.Amount = 100;//免费停车金额 元
            m.Minutes = 0;//免费停车小时数
            m.RightsName = $"停车享受{ (m.Amount / (double)100.0).ToString("f2")}元优惠";//权益名称
            return result;
        }

        /// <summary>
        /// 核销优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            result.Data = new DeductRightsModel();

            return result;
        }

    }
}
/*
 GetDiscounts
UseDiscounts

 */
