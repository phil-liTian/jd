using Mc.CatCoupon.ClientApp.ContractModel.DTO;
using Mc.CatCoupon.Enum;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;

namespace Mc.CatCoupon.ClientApp.Service
{
    /// <summary>
    /// 我的券包服务
    /// </summary>
    public class MyCouponService
    {
        #region 初始化

        /// <summary>
        /// 卡券信息-异步仓储
        /// </summary>
        //private CardVoucherInfoRepositoryAsync cviRepAsync
        //{
        //    get { return RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>(); }
        //}

        /// <summary>
        /// 卡券规则-异步仓储
        /// </summary>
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

        private CouponByIDOrVCodeModel GetMallCardVoucherInfo(long mallID, string vcode)
        {
            var request = new CouponByIDOrVCodeParam()
            {
                 MallID = mallID,
                 VCode = vcode
            };
            try
            {
                var response = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCode(request);
                if (response != null && response.Code == Coupon.API.ClientCode.APIClientCode.Success)
                {
                    return response.Data;
                }
            }
            catch(Exception ex)
            {
                Util.Log.Error("GetMallCardVoucherInfo 出现异常：" + ex.ToString());
            }
            return null;
        }

        /// <summary>
        /// 根据券码获取其对应的核销方
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="vcode">券码</param>
        /// <returns>券的核销方</returns>
        public async Task<VerificationType> GetVerifiByVCode(long mallID, string vcode)
        {
            var coupon = GetMallCardVoucherInfo(mallID,  vcode);
            if (coupon == null || coupon.CouponID <= 0) { return VerificationType.None; }
            return (Mc.CatCoupon.Enum.VerificationType) System.Enum.Parse(typeof(Mc.CatCoupon.Enum.VerificationType), ((int)coupon.Verification).ToString());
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
            LappResponse<GetDetailByIDModel> response = new LappResponse<GetDetailByIDModel>() { Code = Code.Success };

            #region 基础信息获取及判断
            if (request == null || request.MallID <= 0 || request.CouponID <= 0)
            {
                response.Code = Code.ParameterError;
                response.Message = response.Code.Description();
                return response;
            }
            #endregion

            #region 获取券明细
            Mc.Coupon.API.ContractModel.APIResponse<Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCVIDetailByIDAndUserModel> couponResponse = null;
            try
            {
                var getCouponRequest = new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCVIDetailByIDAndUserParam()
                {
                    MallID = request.MallID,
                    UserID = userID,
                    CouponID = request.CouponID
                };
                couponResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCVIDetailByIDAndUserAsync(getCouponRequest);
                if (couponResponse.Code != Coupon.API.ClientCode.APIClientCode.Success || couponResponse.Data == null)
                {
                    response.Code = Code.DataEmpty;
                    response.Message = "数据不存在";
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.Code = Code.DataError;
                response.Message = "获取券信息失败【" + ex.ToString() + "】";
                return response;
            }
            #endregion


            #region 拼接结果集
            response.Data = new GetDetailByIDModel()
            {
                ID = couponResponse.Data.ID,
                TypeID = (int)couponResponse.Data.Type,
                TypeName = couponResponse.Data.TypeName,
                Name = couponResponse.Data.Name,
                Subtitle = couponResponse.Data.Subtitle,
                //ValidityPeriod = couponinfo.Data.EnableTime.ToString("yyyy.MM.dd") + "-" + couponinfo.Data.OverdueTime.ToString("yyyy.MM.dd"),
                ValidityPeriodStart = couponResponse.Data.ValidityPeriodStartDesc,
                ValidityPeriodEnd = couponResponse.Data.ValidityPeriodEndDesc,
                OverdueTime = couponResponse.Data.OverdueTimeDesc,
                OperatorTime = couponResponse.Data.OperatorTimeDesc,
                OperatorMallName = couponResponse.Data.OperatorMallName,
                OperatorShopName = couponResponse.Data.OperatorShopName,
                OperatorShopID = couponResponse.Data.OperatorShopID,
                Desc = couponResponse.Data.CouponDesc,
                PartTime = couponResponse.Data.PartTimeDesc,
                ConsumerHotline = couponResponse.Data.ConsumerHotline,
                UseDesc = couponResponse.Data.UseDesc,
                UseState = (int)couponResponse.Data.UseState,
                IsPwdForVerify = couponResponse.Data.IsPwdForVerify,
                VCode = couponResponse.Data.VCode,
                SplitVCode = Mc.Web.Util.StringUtility.SplitVRCode(couponResponse.Data.VCode, 4),
                Verification = (int)couponResponse.Data.Verification,
                imgUrl = couponResponse.Data.VCodeUrl,
                cvrID = couponResponse.Data.CardVoucherRuleID,
                ShowType = (int)couponResponse.Data.ShowType,
                EntranceVoucherInfo = couponResponse.Data.EntranceVoucherInfo,
                IsAllApplyBusiness = couponResponse.Data.IsAllApplyBusiness,
                ApplyChannelList = ConvertData(couponResponse.Data.ApplyChannelList)
            };
            #endregion

            return response;
        }

        private List<Mc.CatCoupon.Enum.CouponChangeChannelV2> ConvertData(List<Mc.CouponCenter.Enum.CouponChangeChannelV2> data)
        {
            var result = data.Select(x => (Mc.CatCoupon.Enum.CouponChangeChannelV2)(System.Enum.Parse(typeof(Mc.CatCoupon.Enum.CouponChangeChannelV2), ((int)x).ToString()))).ToList();
            return result;
        }
        #endregion
    }
}
