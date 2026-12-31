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
    ///// <summary>
    ///// 我的券测试类
    ///// </summary>
    //[TestClass]
    //public class MyCouponTest
    //{
    //    private QueryCouponService queryService;

    //    [TestInitialize]
    //    public void TestBefore()
    //    {
    //        //Startup.InitForClass();

    //        queryService = new QueryCouponService();
    //    }

    //    #region 我的券包列表 测试

    //    #region 我的券包列表 标准流程
    //    /// <summary>
    //    /// 我的券包列表 标准流程
    //    /// </summary>
    //    /// <returns></returns>
    //    [TestMethod]
    //    public async Task MyCouponList_Standard()
    //    {
    //        GetMyCouponListParam request = new GetMyCouponListParam()
    //        {
    //            MallID = TestConfig.MALL_ID,
    //            UserID = 2243816,
    //            SearchType = 1,
    //            CouponTypeList = new List<CardVoucher.Enum.CardVoucherType>() { CardVoucher.Enum.CardVoucherType.Vouchers },
    //            PageSize = 10
    //        };

    //        APIResponse<List<GetMyCouponListModel>> response = await CouponInfoService.GetInstance.GetMyCouponList(request);

    //        Assert.IsTrue(MyCouponList_CheckResponse(response));
    //    }
    //    #endregion

    //    #region 我的券包列表 当前可用券
    //    /// <summary>
    //    /// 我的券包列表 当前可用券
    //    /// </summary>
    //    /// <returns></returns>
    //    [TestMethod]
    //    public async Task MyCouponList_CurrentNormal()
    //    {
    //        GetMyCouponListParam request = new GetMyCouponListParam()
    //        {
    //            MallID = TestConfig.MALL_ID,
    //            UserID = 2243816,
    //            SearchType = 2,
    //            PageSize = 10
    //        };

    //        APIResponse<List<GetMyCouponListModel>> response = await CouponInfoService.GetInstance.GetMyCouponList(request);

    //        Assert.IsTrue(MyCouponList_CheckResponse(response));
    //    }
    //    #endregion

    //    #region 我的券包列表 历史券
    //    /// <summary>
    //    /// 我的券包列表 历史券
    //    /// </summary>
    //    /// <returns></returns>
    //    [TestMethod]
    //    public async Task MyCouponList_History()
    //    {
    //        GetMyCouponListParam request = new GetMyCouponListParam()
    //        {
    //            MallID = TestConfig.MALL_ID,
    //            UserID = 2243816,
    //            SearchType = 3,
    //            PageSize = 10
    //        };

    //        APIResponse<List<GetMyCouponListModel>> response = await CouponInfoService.GetInstance.GetMyCouponList(request);

    //        Assert.IsTrue(MyCouponList_CheckResponse(response));
    //    }
    //    #endregion

    //    #region 我的券包列表返回值校验
    //    /// <summary>
    //    /// 我的券包列表返回值校验
    //    /// </summary>
    //    /// <param name="response"></param>
    //    /// <returns></returns>
    //    private bool MyCouponList_CheckResponse(APIResponse<List<GetMyCouponListModel>> response)
    //    {
    //        if (response.Code != ClientCode.APIClientCode.Success)
    //        {
    //            return false;
    //        }

    //        if (response.Data == null || response.Data.Count == 0)
    //        {
    //            return false;
    //        }

    //        return true;
    //    }
    //    #endregion

    //    #endregion

    //    #region 获取指定券详情 测试
    //    /// <summary>
    //    /// 获取指定券详情 测试
    //    /// </summary>
    //    /// <returns></returns>
    //    [TestMethod]
    //    public async Task CouponByIDOrVCode()
    //    {
    //        CouponByIDOrVCodeParam request = CouponByIDOrVCode_GetRequest();

    //        APIResponse<CouponByIDOrVCodeModel> response = await queryService.CouponByIDOrVCode(request);

    //        Assert.IsTrue(CouponByIDOrVCode_CheckResponse(response));
    //    }

    //    /// <summary>
    //    /// 获取指定券详情 入参拼接
    //    /// </summary>
    //    /// <returns></returns>
    //    private CouponByIDOrVCodeParam CouponByIDOrVCode_GetRequest()
    //    {
    //        CouponByIDOrVCodeParam request = new CouponByIDOrVCodeParam()
    //        {
    //            MallID = TestConfig.MALL_ID,
    //            VCode = PubData.UseCoupon_Standard_VCodeList.First().VCode
    //        };
            
    //        return request;
    //    }

    //    /// <summary>
    //    /// 获取指定券详情 回参校验
    //    /// </summary>
    //    /// <param name="response"></param>
    //    /// <returns></returns>
    //    private bool CouponByIDOrVCode_CheckResponse(APIResponse<CouponByIDOrVCodeModel> response)
    //    {
    //        if (response.Code != ClientCode.APIClientCode.Success || response.Data == null)
    //        {
    //            return false;
    //        }

    //        if (response.Data.VCode != PubData.UseCoupon_Standard_VCodeList.First().VCode)
    //        {
    //            return false;
    //        }

    //        return true;
    //    }
    //    #endregion
    //}
}
