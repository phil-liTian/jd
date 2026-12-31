using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp;
using Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Coupon;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Util;

namespace Mc.CardVoucher.ClientApp.Service.Lapp
{
    /// <summary>
    /// 我的券包服务
    /// </summary>
    public class MyCouponService
    {
        #region 初始化

        ///// <summary>
        ///// 卡券信息-异步仓储
        ///// </summary>
        //private CardVoucherInfoRepositoryAsync cviRepAsync
        //{
        //    get { return RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>(); }
        //}

        ///// <summary>
        ///// 卡券规则-异步仓储
        ///// </summary>
        //private CardVoucherRuleRepositoryAsync cvrRepAsync
        //{
        //    get { return RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>(); }
        //}

        #endregion

        #region 我的券包列表查询（废弃）
        ///// <summary>
        ///// 我的券包列表查询
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //public async Task<LappResponse<MyCouponListModel>> GetMyCouponList(MyCouponListParam param)
        //{
        //    var result = new LappResponse<MyCouponListModel>();

        //    //获取满足条件的券数据
        //    var data = await cviRepAsync.GetMyCouponList(param);
        //    if (data.Item1 == null || data.Item1.Count == 0 || data.Item2 == 0)
        //    {
        //        return new LappResponse<MyCouponListModel>()
        //        {
        //            Code = Mc.CardVoucher.ClientCode.Code.Success,
        //            Message = Mc.CardVoucher.ClientCode.Code.Success.Description(),
        //            Data = null
        //        };
        //    }
        //    result.Data = new MyCouponListModel();
        //    result.Data.Count = data.Item2;

        //    //取得券绑定的券规则ID集合
        //    var cvrIDList = data.Item1.Select(x => x.CardVoucherRuleID).Distinct().ToList();
        //    if (cvrIDList == null || cvrIDList.Count == 0)
        //    {
        //        return new LappResponse<MyCouponListModel>()
        //        {
        //            Code = Mc.CardVoucher.ClientCode.Code.DataError,
        //            Message = Mc.CardVoucher.ClientCode.Code.DataError.Description() + "；券信息表中没有绑定券规则",
        //            Data = null
        //        };
        //    }

        //    //获取券规则信息
        //    var cvrList = await cvrRepAsync.GetList(cvrIDList);
        //    if (cvrList == null || cvrList.Count == 0)
        //    {
        //        return new LappResponse<MyCouponListModel>()
        //        {
        //            Code = Mc.CardVoucher.ClientCode.Code.DataError,
        //            Message = Mc.CardVoucher.ClientCode.Code.DataError.Description() + "；券信息里面的券规则ID在券规则表中查询不到数据！",
        //            Data = null
        //        };
        //    }

        //    var CouponInfoList = Mc.Util.ModelConverter.ConvertObject<List<CardVoucherInfo>, List<MyCouponList_CouponInfo>>(data.Item1);

        //    CouponInfoList.ForEach(c =>
        //    {
        //        cvrList.ForEach(cvr =>
        //        {
        //            if (c.CardVoucherRuleID == cvr.ID)
        //            {
        //                c.Subtitle = cvr.Subtitle;
        //            }
        //        });

        //        //有效期描述拼接
        //        c.ValidityPeriodDesc = CouponBusiness.GetUseSpanDesc_List(c.EnableTime, c.OverdueTime, c.Type);
        //    });

        //    result.Code = Mc.CardVoucher.ClientCode.Code.Success;
        //    result.Message = Mc.CardVoucher.ClientCode.Code.Success.Description();
        //    result.Data.CouponInfoList = CouponInfoList;

        //    return result;
        //}
        #endregion

        #region 根据券码获取其对应的核销方
        /// <summary>
        /// 根据券码获取其对应的核销方
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="vcode">券码</param>
        /// <returns>券的核销方</returns>
        public async Task<VerificationType> GetVerifiByVCode(long mallID, long userID, string vcode)
        {
            VerificationType verificationType = VerificationType.None;

            var getDetailResponse = await GetDetailByID(userID, new GetDetailByIDParam() { MallID = mallID, VCode = vcode });
            if (getDetailResponse.Code != ClientCode.Code.Success || getDetailResponse.Data == null)
            {
                return verificationType;
            }

            verificationType = (VerificationType)getDetailResponse.Data.Verification;
            return verificationType;


            //CardVoucherInfo coupon = await cviRepAsync.GetAsync(x => x.MallID == mallID && x.VCode == vcode, p => new { p.ID, p.CardVoucherRuleID });
            //if (coupon == null || coupon.ID <= 0) { return VerificationType.None; }

            //CardVoucherRule couponRule = await cvrRepAsync.GetAsync(x => x.ID == coupon.CardVoucherRuleID, p => new { p.ID, p.Verification });
            //if (couponRule == null || couponRule.ID <= 0) { return VerificationType.None; }

            //return couponRule.Verification;
        }
        #endregion

        #region 根据券ID获取券明细信息（券详情页面适用）
        /// <summary>
        /// 根据券ID获取券明细信息（券详情页面适用）
        /// </summary>
        /// <param name="userID">用户ID</param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<LappResponse<GetDetailByIDModel>> GetDetailByID(long userID, GetDetailByIDParam request)
        {
            LappResponse<GetDetailByIDModel> response = new LappResponse<GetDetailByIDModel>() { Code = ClientCode.Code.Success };

            #region 基础信息获取及判断
            if (request == null || request.MallID <= 0 || (request.CouponID <= 0 && string.IsNullOrWhiteSpace(request.VCode)))
            {
                response.Code = ClientCode.Code.ParameterError;
                response.Message = response.Code.Description();
                return response;
            }
            #endregion

            #region 获取券明细
            Mc.Coupon.API.ContractModel.APIResponse<Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCVIDetailByIDAndUserModel> couponResponse = null;
            var getCouponRequest = new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCVIDetailByIDAndUserParam()
            {
                MallID = request.MallID,
                UserID = userID,
                CouponID = request.CouponID,
                VCode = request.VCode,
                DataType = request.DataType
            };
            try
            {
                couponResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCVIDetailByIDAndUserAsync(getCouponRequest);
            }
            catch (Exception ex)
            {
                response.Code = ClientCode.Code.DataError;
                response.Message = "获取券信息失败【" + ex.ToString() + "】";
                return response;
            }
            if (couponResponse.Code != Coupon.API.ClientCode.APIClientCode.Success || couponResponse.Data == null)
            {
                response.Code = ClientCode.Code.DataEmpty;
                response.Message = "数据不存在";
                return response;
            }
            #endregion


            #region 拼接结果集
            response.Data = Mc.Util.ModelConverter.ConvertObject<Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCVIDetailByIDAndUserModel, GetDetailByIDModel>(couponResponse.Data);
            response.Data.TypeID = (int)couponResponse.Data.Type;
            response.Data.TypeDesc = couponResponse.Data.Type.Description();
            response.Data.ValidityPeriodStart = couponResponse.Data.ValidityPeriodStartDesc;
            response.Data.ValidityPeriodEnd = couponResponse.Data.ValidityPeriodEndDesc;
            response.Data.ValidityPeriodStartNew = couponResponse.Data.ValidityPeriodStartDescNew;
            response.Data.ValidityPeriodEndNew = couponResponse.Data.ValidityPeriodEndDescNew;
            response.Data.OperatorTime = couponResponse.Data.OperatorTimeDesc;
            response.Data.Desc = couponResponse.Data.CouponDesc;
            response.Data.PartTime = couponResponse.Data.PartTimeDesc;
            //response.Data.SplitVCode = Mc.Web.Util.StringUtility.SplitVRCode(couponResponse.Data.VCode, 4);
            response.Data.SplitVCode = CouponBusiness.GetPresentationVCode(couponResponse.Data.VCode);
            response.Data.imgUrl = couponResponse.Data.VCodeUrl;
            response.Data.cvrID = couponResponse.Data.CardVoucherRuleID;
            if (couponResponse.Data.ApplyChannelList != null && couponResponse.Data.ApplyChannelList.Count > 0)
            {
                response.Data.ApplyChannelList = couponResponse.Data.ApplyChannelList.Select(x => (CouponChangeChannelV2)x).ToList();
            }

            //服务器时间（用于前端判断是否生效）
            response.Data.ServerTime = DateTime.Now;
            #endregion

            return response;
        }
        #endregion

        #region 我的券包列表查询（综合获取即将到期的券 + 获取非即将到期的券的分页）

        /// <summary>
        /// 我的券包列表查询（综合获取即将到期的券 + 获取非即将到期的券的分页）
        /// 注：券中心的GetMyCouponListAsync接口是根据过期时间正序排列的，所以这里貌似不用区分即将过期和非即将过期的两种查询方式
        /// </summary>
        /// <param name="request"></param>
        /// <param name="couponVerdueCount"></param>
        /// <returns></returns>
        public async Task<LappResponse<List<GetMyCouponListModel>>> GetAboutCoupon(GetMyCouponListParam request, int couponVerdueCount)
        {
            //此方法只支持根据页码分页的方式调用， 原先的根据ID分页的不支持（因为要计算偏移量）
            if (request.PageType != 2)
            {
                return new LappResponse<List<GetMyCouponListModel>>() { Code = ClientCode.Code.ParameterError, Message = "此接口只支持根据页码分页" };
            }
            if (request.PageSize > 300)
            {
                return new LappResponse<List<GetMyCouponListModel>>() { Code = ClientCode.Code.ParameterError, Message = "单页条数不能超过300条" };
            }

            request.SearchType = 1;

            var myCouponListResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(request);
            LappResponse<List<GetMyCouponListModel>> response = new LappResponse<List<GetMyCouponListModel>>()
            { Code = (Mc.CardVoucher.ClientCode.Code)myCouponListResponse.Code, Message = myCouponListResponse.Message, Data = myCouponListResponse.Data };
            HandleGetAboutCouponModel(myCouponListResponse.Data);
            if (response.Code != ClientCode.Code.Success)
            {
                return response;
            }

            return response;
        }

        ///// <summary>
        ///// 我的券包列表查询（综合获取即将到期的券 + 获取非即将到期的券的分页）
        ///// </summary>
        ///// <param name="request"></param>
        ///// <param name="couponVerdueCount"></param>
        ///// <returns></returns>
        //public async Task<LappResponse<List<GetMyCouponListModel>>> GetAboutCoupon(GetMyCouponListParam request, int couponVerdueCount)
        //{
        //    //此方法只支持根据页码分页的方式调用， 原先的根据ID分页的不支持（因为要计算偏移量）
        //    if (request.PageType != 2)
        //    {
        //        return new LappResponse<List<GetMyCouponListModel>>() { Code = ClientCode.Code.ParameterError, Message = "此接口只支持根据页码分页" };
        //    }

        //    #region 先查即将到期的券
        //    GetMyCouponListParam aboutToExpireRequest = Mc.Util.ModelConverter.ConvertObject<GetMyCouponListParam, GetMyCouponListParam>(request);
        //    aboutToExpireRequest.OverdueTimeBegin = DateTime.Now.Date;
        //    aboutToExpireRequest.OverdueTimeEnd = DateTime.Now.Date.AddDays(GetCouponVerdueCount(aboutToExpireRequest, couponVerdueCount)).AddSeconds(-1);
        //    aboutToExpireRequest.SearchType = 1;

        //    //获取即将到期券的总数量，方便计算分页偏移量
        //    var myCouponExpireTotalCountResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponCountAsync(aboutToExpireRequest);
        //    if (myCouponExpireTotalCountResponse.Code != Coupon.API.ClientCode.APIClientCode.Success)
        //    {
        //        return new LappResponse<List<GetMyCouponListModel>>() { Code = (Mc.CardVoucher.ClientCode.Code)((int)myCouponExpireTotalCountResponse.Code), Message = myCouponExpireTotalCountResponse.Message };
        //    }

        //    var myCouponListExpireResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(aboutToExpireRequest);
        //    LappResponse<List<GetMyCouponListModel>> expireResponse = new LappResponse<List<GetMyCouponListModel>>()
        //    { Code = (Mc.CardVoucher.ClientCode.Code)myCouponListExpireResponse.Code, Message = myCouponListExpireResponse.Message, Data = myCouponListExpireResponse.Data };
        //    HandleGetAboutCouponModel(expireResponse.Data);
        //    if (expireResponse.Code != ClientCode.Code.Success)
        //    {
        //        return expireResponse;
        //    }
        //    if (expireResponse.Data != null && expireResponse.Data.Count >= aboutToExpireRequest.PageSize)
        //    {
        //        return expireResponse;
        //    }
        //    #endregion

        //    #region 即将到期的券分页查完后，再继续查非即将到期的券
        //    request.OverdueTimeBegin = DateTime.Now.Date.AddDays(GetCouponVerdueCount(request, couponVerdueCount));
        //    request.SearchType = 1;
        //    request.PageIndex = GetGetAboutCouponPageIndex(request, myCouponExpireTotalCountResponse.Data);
        //    request.PageSize = GetGetAboutCouponPageSize(request, expireResponse.Data);
        //    var myCouponListResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(request);
        //    LappResponse<List<GetMyCouponListModel>> response = new LappResponse<List<GetMyCouponListModel>>()
        //    { Code = (Mc.CardVoucher.ClientCode.Code)myCouponListResponse.Code, Message = myCouponListResponse.Message, Data = myCouponListResponse.Data };
        //    HandleGetAboutCouponModel(expireResponse.Data);
        //    if (response.Code != ClientCode.Code.Success)
        //    {
        //        return response;
        //    }

        //    if (response.Data != null && expireResponse.Data != null && expireResponse.Data.Count > 0)
        //    {
        //        response.Data.InsertRange(0, expireResponse.Data);
        //    }

        //    return response;
        //    #endregion
        //}

        ///// <summary>
        ///// 通过偏移量来反向计算当前需要的实际页数
        ///// </summary>
        ///// <param name="request"></param>
        ///// <param name="data"></param>
        ///// <returns></returns>
        //private int GetGetAboutCouponPageIndex(GetMyCouponListParam request, long data)
        //{
        //    /**
        //     * 假设即将过期券有19条数据，非即将过期券有33条数据
        //     * 第一页：即将过期 15 + 非即将过期5 = 20
        //     * 第二页：即将过期 0 + 非即将过期20 = 20
        //     * 第三页：即将过期 0 + 非即将过期20 = 20
        //     * 问题：第二页中剔除不了第一页中的非即将过期的5张券，导致这5张券会重复展示
        //     * 
        //     */

        //    if (data <= 0)
        //    {
        //        return request.PageIndex;
        //    }

        //    int skipCount = (request.PageIndex - 1) * request.PageSize;
        //    skipCount = skipCount - (int)data;
        //    request.PageIndex = skipCount / request.PageSize + 1;
        //    if (request.PageIndex <= 0)
        //    {
        //        request.PageIndex = 1;
        //    }

        //    return request.PageIndex;
        //}


        ///// <summary>
        ///// 获取当前分页条数
        ///// </summary>
        ///// <param name="request"></param>
        ///// <param name="modelList"></param>
        ///// <returns></returns>
        //private int GetGetAboutCouponPageSize(GetMyCouponListParam request, List<GetMyCouponListModel> modelList)
        //{
        //    if (modelList == null || modelList.Count == 0)
        //    {
        //        return request.PageSize;
        //    }

        //    int pageSize = request.PageSize - modelList.Count;
        //    if (pageSize <= 0)
        //    {
        //        pageSize = 20;
        //    }

        //    return pageSize;
        //}

        /// <summary>
        /// 获取即将过期的券的天数
        /// </summary>
        /// <param name="request"></param>
        /// <param name="couponVerdueCount"></param>
        /// <returns></returns>
        public int GetCouponVerdueCount(GetMyCouponListParam request, int couponVerdueCount)
        {
            //默认是最近 1 天
            var verdueCount = couponVerdueCount;
            //如果使用了新的按照页码分页的方式，则默认时间调整为最近 7 天（为了兼容老版本小程序）
            if (request.PageType == 2)
            {
                return verdueCount + 6;
            }

            return verdueCount;
        }


        /// <summary>
        /// 获取用户可用券列表接口返回Model处理
        /// </summary>
        /// <param name="myCouponList"></param>
        private void HandleGetAboutCouponModel(List<GetMyCouponListModel> myCouponList)
        {
            if (myCouponList == null || myCouponList.Count == 0)
            {
                return;
            }

            //将单张券的适用商户限制为最多10个（有的商场可能配置几百个商户，导致获取到的集合数据量很大，前端渲染很慢）
            foreach (var coupon in myCouponList)
            {
                if (coupon.JoinShopList != null && coupon.JoinShopList.Count > 5)
                {
                    coupon.JoinShopList = coupon.JoinShopList.Take(5).ToList();
                }
            }
        }
        #endregion


        #region aaa

        /// <summary>
        /// 获取用户最新获得的一批券模板名称
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<LappResponse<List<GetMyCouponLatestRuleModel>>> GetMyCouponLatestRuleList(GetMyCouponLatestRuleListParam request)
        {
            var myCouponListResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponLatestRuleListAsync(request);

            LappResponse<List<GetMyCouponLatestRuleModel>> response = new LappResponse<List<GetMyCouponLatestRuleModel>>()
            { Code = (Mc.CardVoucher.ClientCode.Code)myCouponListResponse.Code, Message = myCouponListResponse.Message, Data = myCouponListResponse.Data };

            return response;
        }
        #endregion
    }
}
