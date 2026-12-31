using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Coupon.API.Service;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.UnitTest
{
    /// <summary>
    /// 券模板测试
    /// </summary>
    [TestClass]
    public class CouponRuleTest
    {
        ///// <summary>
        ///// 查询卡券相关功能接口
        ///// </summary>
        //private QueryCouponService queryService;

        //[TestInitialize]
        //public void TestBefore()
        //{
        //    //Startup.InitForClass();

        //    queryService = new QueryCouponService();
        //}

        ///// <summary>
        ///// 获取券模板集合
        ///// </summary>
        ///// <returns></returns>
        //[TestMethod]
        //public async Task GetCouponRuleList()
        //{
        //    GetCouponRuleListParam request = GetCouponRuleList_GetRequest();

        //    APIResponse<GetCouponRuleListModel> response = await queryService.GetCouponRuleList(request);

        //    Assert.IsTrue(GetCouponRuleList_CheckResponse(response));
        //}

        ///// <summary>
        ///// 获取券模板集合 入参拼接
        ///// </summary>
        ///// <returns></returns>
        //private GetCouponRuleListParam GetCouponRuleList_GetRequest()
        //{
        //    GetCouponRuleListParam request = new GetCouponRuleListParam()
        //    {
        //        GetCouponRuleInList = new List<GetCouponRuleList_In>()
        //    };
        //    request.GetCouponRuleInList.Add(new GetCouponRuleList_In()
        //    {
        //        CVRID = 3553,
        //        PutInID = 18458
        //    });
        //    request.GetCouponRuleInList.Add(new GetCouponRuleList_In()
        //    {
        //        CVRID = 3557,
        //        PutInID = 18471
        //    });
        //    request.GetCouponRuleInList.Add(new GetCouponRuleList_In()
        //    {
        //        CVRID = 3558,
        //        PutInID = 18472
        //    });

        //    return request;
        //}

        ///// <summary>
        ///// 获取券模板集合 回参校验
        ///// </summary>
        ///// <param name="response"></param>
        ///// <returns></returns>
        //private bool GetCouponRuleList_CheckResponse(APIResponse<GetCouponRuleListModel> response)
        //{
        //    if (response.Code != ClientCode.APIClientCode.Success)
        //    {
        //        return false;
        //    }
        //    if (response.Data == null || response.Data.GetCouponRuleOutList == null)
        //    {
        //        return false;
        //    }
        //    if (response.Data.GetCouponRuleOutList.Count != 3)
        //    {
        //        return false;
        //    }
        //    foreach (var rule in response.Data.GetCouponRuleOutList)
        //    {
        //        if (rule.ID <= 0 || rule.PutInID <= 0)
        //        {
        //            return false;
        //        }
        //    }

        //    return true;
        //}
    }
}
