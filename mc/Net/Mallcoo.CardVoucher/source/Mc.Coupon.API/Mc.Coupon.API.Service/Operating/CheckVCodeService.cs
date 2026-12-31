using Mc.CardVoucher.API.Business;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.Coupon.API.ClientCode;
using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Coupon.API.Repository;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Service.Operating
{
    /// <summary>
    /// 验证券码 service
    /// </summary>
    public class CheckVCodeService
    {
        #region GetInstance
        private static Lazy<CheckVCodeService> _lazy = new Lazy<CheckVCodeService>(() => { return new CheckVCodeService(); });
        public static CheckVCodeService GetInstance => _lazy.Value;
        private CheckVCodeService() { }
        #endregion

        #region Repository Init
        /// <summary>
        /// 券信息-异步仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync cviRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

        /// <summary>
        /// 券附属模板信息 - 异步仓储
        /// </summary>
        //private CouponAffiliateRepositoryAsync CouponAffiliateRepAsync => RepositoryContainer.Resolve<CouponAffiliateRepositoryAsync>();
        private CouponAffiliateV2RepositoryAsync CouponAffiliateRepAsync => RepositoryContainer.Resolve<CouponAffiliateV2RepositoryAsync>();

        /// <summary>
        /// 券核销商户规则表 - 异步仓储
        /// </summary>
        private VerificationRuleRepositoryAsync VerifiRuleRepAsync => RepositoryContainer.Resolve<VerificationRuleRepositoryAsync>();

        /// <summary>
        /// 商户信息-异步仓储
        /// </summary>
        private ShopRepositoryReaderAsync shopRepAsync => RepositoryContainer.Resolve<ShopRepositoryReaderAsync>();
        #endregion

        #region 校验VCode
        /// <summary>
        /// 校验VCode
        /// 本方法逻辑是：
        /// 1、先校验输入的vcode满足使用的要求
        /// 2、按照条件查询出来所有的可以使用的优惠券（上限50）
        /// 3、对所有查询出来的券进行模型整理，返回
        /// </summary>
        /// <param name="param"></param>
        /// <param name="CheckVCode_API_MAXData">校验VCode此数量为最大一次性返回给前台得到优惠券的数量，包括可使用和不可使用</param>
        /// <returns></returns>
        public async Task<APIResponse<CheckVCodeModel>> CheckVCode(CheckVCodeParam request, int CheckVCode_API_MAXData)
        {
            APIResponse<CheckVCodeModel> response = new APIResponse<CheckVCodeModel>();

            #region 基础参数校验
            if (request == null || string.IsNullOrWhiteSpace(request.VCode) || request.MallID < 1)
            {
                return response.SetResponse(APIClientCode.ParamError);
            }
            #endregion

            #region 根据传入券码获取对应数据，并做基础校验
            var cvi = await cviRepAsync.GetForCheckVCode(request.MallID, request.VCode.Trim().Replace(" ", ""));
            if (cvi == null)
            {
                return response.SetResponse(APIClientCode.MallAndCouponNotMatched);
            }

            #region 获取对应券附属模板信息及核销商户信息
            var affiliateTop = await CouponAffiliateRepAsync.GetTopForCheckVCode(cvi.CAV2ID);//获取卡券附属模板信息 
            var vrTop = await VerifiRuleRepAsync.GetByVerisionID(cvi.VerifiRuleVersionID);
            if (vrTop == null) { vrTop = new VerificationRule() { JoinShopList = new List<JoinShop>() }; }
            if (vrTop.JoinShopList == null) { vrTop.JoinShopList = new List<JoinShop>(); }
            #endregion

            #region 验证当前券是否可使用
            APIResponse checkCouponResponse = CheckCoupon(cvi);
            if (checkCouponResponse.Code != APIClientCode.Success)
            {
                return response.SetResponse(checkCouponResponse);
            }
            APIResponse checkRuleResponse = CheckRule(request, affiliateTop, vrTop, null, null);
            if (checkRuleResponse.Code != APIClientCode.Success)
            {
                return response.SetResponse(checkRuleResponse);
            }
            #endregion

            #endregion

            #region 获取核销商户信息并验证
            var shopInfoListResponse = await GetShopListByCheck(request, affiliateTop, vrTop);
            if (shopInfoListResponse.Code != APIClientCode.Success)
            {
                return response.SetResponse(shopInfoListResponse);
            }
            #endregion


            #region 按照条件查询出来所有的可以使用的优惠券（上限MAXVERIFYNUMBER）
            #region 取前“CheckVCode_API_MAXData”条（不加limit且做sort操作时，若某个用户券太多会导致数据库操作报错）
            List<CardVoucherInfo> couponList = await GetCouponListForCheckVCode(request, CheckVCode_API_MAXData, cvi);
            #endregion

            #region 获取其对应的券附属模板信息和核销规则信息
            List<CouponAffiliateV2> affiliateList = await CouponAffiliateRepAsync.GetListForCheckVCode(couponList.Select(x => x.CAV2ID));
            List<VerificationRule> vrList = await VerifiRuleRepAsync.GetListByVersionIDs(couponList.Select(x => x.VerifiRuleVersionID).Distinct());
            #endregion

            #endregion

            #region 对所有查询出来的券进行模型整理，返回
            response.Data = GetCheckVCodeModel(affiliateTop, shopInfoListResponse.Data);
            foreach (var coupon in couponList)
            {
                #region 验证当前券是否可使用
                checkCouponResponse = CheckCoupon(coupon);
                if (checkCouponResponse.Code != APIClientCode.Success) { continue; }

                CouponAffiliateV2 affiliate = affiliateList.FirstOrDefault(x => x.ID == coupon.CAV2ID);
                VerificationRule vr = vrList.FirstOrDefault(x => x.ID == coupon.VerifiRuleVersionID);
                checkRuleResponse = CheckRule(request, affiliate, vr, affiliateTop, vrTop);
                if (checkRuleResponse.Code != APIClientCode.Success) { continue; }
                #endregion

                //拼接券信息Model
                CouponInfo_CheckVCode couponInfo = GetCouponInfoCheckModel(coupon, affiliate);
                response.Data.CouponInfos.Add(couponInfo);
            }
            #endregion

            return response;
        }

        #region 获取checkvcode的外层Model
        /// <summary>
        /// 获取checkvcode的外层Model
        /// </summary>
        /// <param name="affiliateTop"></param>
        /// <param name="shopInfoList"></param>
        /// <returns></returns>
        private CheckVCodeModel GetCheckVCodeModel(CouponAffiliateV2 affiliateTop, List<ShopInfo_CheckVCode> shopInfoList)
        {
            CheckVCodeModel model = new CheckVCodeModel();
            model.Name = affiliateTop.Name;
            model.CardVoucherRuleID = affiliateTop.PlatformRuleID;
            model.Subtitle = affiliateTop.Subtitle;
            model.Desc = CouponBusiness.GenerateCouponDesc(affiliateTop.Type, affiliateTop.DiscountAmount, affiliateTop.InsteadMoney, affiliateTop.InsteadTime
                , affiliateTop.Deductible, affiliateTop.ReduceMoney, affiliateTop.ExchangeInfo, affiliateTop.YouHuiInfo, affiliateTop.Desc);
            model.Verification = affiliateTop.Verification;
            model.UsePartTime = CouponBusiness.GetPartTime(affiliateTop.PartTimeList, affiliateTop.DPTList);
            model.ConsumerHotline = affiliateTop.ConsumerHotline;
            model.UseDesc = affiliateTop.UseDesc;
            model.ShopInfo = shopInfoList;

            return model;
        }
        #endregion

        #region 获取可使用的券信息Model
        /// <summary>
        /// 获取可使用的券信息Model
        /// </summary>
        /// <param name="coupon">券信息</param>
        /// <param name="affiliate">券附属信息</param>
        /// <returns></returns>
        private CouponInfo_CheckVCode GetCouponInfoCheckModel(CardVoucherInfo coupon, CouponAffiliateV2 affiliate)
        {
            CouponInfo_CheckVCode couponInfo = new CouponInfo_CheckVCode();
            couponInfo.Type = affiliate.Type;
            couponInfo.OperatorTime = coupon.OperatorTime;
            couponInfo.ID = coupon.ID;
            couponInfo.OverdueTime = coupon.OverdueTime;
            couponInfo.VCode = coupon.VCode;
            couponInfo.NickName = coupon.NickName;
            couponInfo.OperatorName = coupon.OperatorName;
            couponInfo.State = coupon.State;
            couponInfo.UseState = coupon.UseState;
            couponInfo.ReceiveState = coupon.ReceiveState;
            couponInfo.EnableTime = coupon.EnableTime;
            couponInfo.Mobile = coupon.Mobile;
            couponInfo.UserID = coupon.UserID;
            couponInfo.IsCompensation = coupon.IsCompensation;
            couponInfo.IsCompenScale = coupon.IsCompenScale;

            //增加优惠减免信息
            couponInfo.ReduceMoney = affiliate.ReduceMoney;
            couponInfo.Deductible = affiliate.Deductible;
            couponInfo.DiscountAmount = affiliate.DiscountAmount;
            couponInfo.InsteadMoney = affiliate.InsteadMoney;
            couponInfo.InsteadTime = affiliate.InsteadTime;
            couponInfo.Subsidy = affiliate.Subsidy;

            return couponInfo;
        }
        #endregion

        #region 获取相关的可用券列表
        /// <summary>
        /// 获取相关的可用券列表
        /// </summary>
        /// <param name="request"></param>
        /// <param name="CheckVCode_API_MAXData"></param>
        /// <param name="cvi"></param>
        /// <returns></returns>
        private async Task<List<CardVoucherInfo>> GetCouponListForCheckVCode(CheckVCodeParam request, int CheckVCode_API_MAXData, CardVoucherInfo cvi)
        {
            //取五十张，然后看里面是否有传入的券码，如果有则直接用，如果没有，则用传入券码再查询一次（默认排序即可）
            List<CardVoucherInfo> couponList = await cviRepAsync.GetListForCheckVCode(request.MallID, cvi.UserID, cvi.CardVoucherRuleID, CouponBusiness.PLATFORMTYPE_VALUE, CheckVCode_API_MAXData);
            var queryCoupon = couponList.FirstOrDefault(l => l.VCode == request.VCode);
            if (queryCoupon == null)
            {
                queryCoupon = cvi;
            }
            couponList.RemoveAll(l => l.VCode == request.VCode);
            couponList.Insert(0, queryCoupon);

            return couponList;
        }
        #endregion

        #region 检查券信息是否可用
        /// <summary>
        /// 检查券信息是否可用
        /// </summary>
        /// <param name="cvi">券实体</param>
        /// <returns></returns>
        private APIResponse CheckCoupon(CardVoucherInfo cvi)
        {
            APIResponse response = new APIResponse();

            if (cvi.ReceiveState != ReceiveState.Receive)
            {
                response.Code = APIClientCode.NotReceive;
                response.Message = response.Code.GetDesc();
                return response;
            }

            if (cvi.UseState == UseCouponState.Used)
            {
                response.Code = APIClientCode.Used;
                response.Message = response.Code.GetDesc();
                return response;
            }

            if (cvi.UseState == UseCouponState.Expire)
            {
                response.Code = APIClientCode.Expire;
                response.Message = response.Code.GetDesc();
                return response;
            }

            if (cvi.UseState == UseCouponState.GroupbuyCancel)
            {
                response.Code = APIClientCode.CouponDelete;
                response.Message = response.Code.GetDesc();
                return response;
            }

            if (cvi.State == State.Deleted)
            {
                response.Code = APIClientCode.CouponDelete;
                response.Message = response.Code.GetDesc();
                return response;
            }

            if (cvi.State == State.Freezed)
            {
                response.Code = APIClientCode.CouponFreezed;
                response.Message = response.Code.GetDesc();
                return response;
            }

            //判断当前券是否已经启动或者已经结束
            if (cvi.EnableTime > DateTime.Now || cvi.OverdueTime < DateTime.Now)
            {
                response.Code = APIClientCode.NotWithinTheTimeOfUse;
                response.Message = response.Code.GetDesc();
                return response;
            }

            return response;
        }
        #endregion

        #region 检查券对应的附属模板信息是否可用
        /// <summary>
        /// 检查券对应的附属模板信息是否可用
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <param name="affiliate">当前券对应的附属模板信息</param>
        /// <param name="vr">当前券对应的核销规则信息</param>
        /// <param name="chooseAffiliate">输入券码对应的附属模板信息</param>
        /// <param name="chooseVR">输入券码对应的核销规则信息</param>
        /// <returns></returns>
        private APIResponse CheckRule(CheckVCodeParam request, CouponAffiliateV2 affiliate, VerificationRule vr
            , CouponAffiliateV2 chooseAffiliate, VerificationRule chooseVR)
        {
            APIResponse response = new APIResponse();

            if (affiliate == null || (affiliate.Verification == VerificationType.ShopVerification && vr == null))
            {
                response.Code = APIClientCode.DataError;
                response.Message = response.Code.GetDesc();
                return response;
            }

            if (request.ShopID > 0 && affiliate.Verification == VerificationType.MallVerification)
            {
                response.Code = APIClientCode.ShopCannotUseMallCoupon;
                response.Message = response.Code.GetDesc();
                return response;
            }
            #region 如果是商户来核销，则商户必须得是核销自己的券
            if (request.ShopID > 0 && affiliate.Verification == VerificationType.ShopVerification)
            {
                var findShop = vr.JoinShopList.Find(x => x.ID == request.ShopID);
                if (findShop == null)
                {
                    response.Code = APIClientCode.ShopCannotUseThisCoupon;
                    response.Message = response.Code.GetDesc();
                    return response;
                }
            }
            #endregion

            //判断是否在使用时间范围之内
            if (affiliate.PartTimeList.Count > 0 && !affiliate.PartTimeList.Contains(CouponBusiness.GetDayOfWeek()))
            {
                response.Code = APIClientCode.NotWithinTheTimeOfUse;
                response.Message = response.Code.GetDesc();
                return response;
            }

            #region 核销渠道限制
            if (request.ChangeChannel.HasValue && !affiliate.IsAllApplyBusiness && !affiliate.ApplyChannelList.Contains(request.ChangeChannel.Value))
            {
                response.Code = APIClientCode.UseChangeChannelError;
                response.Message = response.Code.GetDesc();
                return response;
            }
            #endregion

            #region 验证每日可用时段
            if (affiliate.DPTList != null && affiliate.DPTList.Count > 0)
            {
                var msg = string.Empty;
                if (CouponBusiness.VerifyPartTime(affiliate.DPTList, out msg))
                {
                    response.Code = APIClientCode.NotWithinTheTimeOfUse;
                    response.Message = response.Code.GetDesc() + "，此券只能在" + msg + "时间范围内核销";
                    return response;
                }
            }
            #endregion

            #region 与输入券码对应信息做比较
            if (chooseAffiliate != null)
            {
                //1. 准备批量核销的券，核销方必须完全一样
                if (affiliate.Verification != chooseAffiliate.Verification)
                {
                    response.Code = APIClientCode.DataError;
                    return response;
                }

                //2. 如果是商户核销，则核销商户必须完全一样
                if (affiliate.Verification == VerificationType.ShopVerification)
                {
                    //数量必须一样
                    if (chooseVR == null || vr.JoinShopList.Count != chooseVR.JoinShopList.Count)
                    {
                        response.Code = APIClientCode.DataError;
                        return response;
                    }
                    //支持的核销商户必须一样
                    foreach (var joinShop in chooseVR.JoinShopList)
                    {
                        if (vr.JoinShopList.FirstOrDefault(x => x.ID == joinShop.ID) == null)
                        {
                            response.Code = APIClientCode.DataError;
                            return response;
                        }
                    }
                }
            }
            #endregion

            return response;
        }
        #endregion

        #region 获取核销商户信息
        /// <summary>
        /// 获取核销商户信息
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <param name="affiliate">券附属信息</param>
        /// <param name="vr">券对应的核销规则信息</param>
        /// <returns></returns>
        private async Task<APIResponse<List<ShopInfo_CheckVCode>>> GetShopListByCheck(CheckVCodeParam request, CouponAffiliateV2 affiliate, VerificationRule vr)
        {
            APIResponse<List<ShopInfo_CheckVCode>> response = new APIResponse<List<ShopInfo_CheckVCode>>();

            var shopList = await shopRepAsync.GetListForVerify(request.MallID, vr.JoinShopList.Select(l => l.ID));
            var checkShopList = from s in shopList
                                select new ShopInfo_CheckVCode() { Logo = s.Logo, ShopID = s.ID, ShopName = s.Name };

            var shopInfoList = new List<ShopInfo_CheckVCode>();//表示此券可以进行核销的商家

            //如果是商户核销，判断当前商户状态是否异常
            if (request.ShopID > 0)//当前查询的请求来自于商家账户
            {
                if (checkShopList == null || checkShopList.Count() < 1)
                {
                    response.Code = APIClientCode.ShopIsNull;
                    response.Message = response.Code.GetDesc();
                    return response;
                }

                ShopInfo_CheckVCode checkShopInfo = checkShopList.FirstOrDefault(c => c.ShopID == request.ShopID);
                if (checkShopInfo == null)
                {
                    response.Code = APIClientCode.ShopCannotUseThisCoupon;
                    response.Message = response.Code.GetDesc();
                    return response;
                }

                shopInfoList = new List<ShopInfo_CheckVCode>() { checkShopInfo };
            }

            if (request.ShopID < 1 && affiliate.Verification == VerificationType.ShopVerification)//商场账户查询,商场核销商场券
            {
                shopInfoList = checkShopList.ToList();
            }

            response.Data = shopInfoList;
            return response;
        }
        #endregion

        #endregion
    }
}
