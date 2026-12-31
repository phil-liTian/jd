using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.MP.Repository;
using Mc.CardVoucher.MP.Repository.Basic;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service.Info
{
    /// <summary>
    /// 券明细 service
    /// </summary>
    public class CouponInfoService
    {
        #region GetInstance
        private static Lazy<CouponInfoService> _lazy = new Lazy<CouponInfoService>(() => { return new CouponInfoService(); });
        public static CouponInfoService GetInstance => _lazy.Value;
        private CouponInfoService() { }
        #endregion

        #region Init
        /// <summary>
        /// 卡券详细信息服务
        /// </summary>
        private CardVoucherInfoService cviService = new CardVoucherInfoService();

        /// <summary>
        /// 卡券模板信息服务
        /// </summary>
        private static CardVoucherRuleService cvrService = new CardVoucherRuleService();

        /// <summary>
        /// 投放渠道业务
        /// </summary>
        private static PutInChannelService dcService = new PutInChannelService();

        /// <summary>
        /// 卡券信息-异步仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync cviRepAsync
        {
            get { return RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>(); }
        }

        ///// <summary>
        ///// 券中心 - 券附属模板表 异步仓储
        ///// </summary>
        //private CouponAffiliateRepositoryAsync ccCouponAffiliateRepAsync => RepositoryContainer.Resolve<CouponAffiliateRepositoryAsync>();

        /// <summary>
        /// 券中心 - 券附属规则表V2 异步仓储
        /// </summary>
        private CouponAffiliateV2RepositoryAsync ccCouponAffiliateV2RepAsync => RepositoryContainer.Resolve<CouponAffiliateV2RepositoryAsync>();

        /// <summary>
        /// 核销规则表 仓储
        /// </summary>
        private VerificationRuleRepositoryAsync versionRuleRepAsync => RepositoryContainer.Resolve<VerificationRuleRepositoryAsync>();

        /// <summary>
        ///投放渠道service
        /// </summary>
        private PutInChannelService channelService = new PutInChannelService();
        #endregion

        #region 分页获取券明细列表
        /// <summary>
        /// 分页获取券明细列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<Result<List<CouponInfoPageModel>>> GetCouponInfoPage(VoucherDetailsListView param)
        {
            Result<List<CouponInfoPageModel>> result = new Result<List<CouponInfoPageModel>>() { Code = Code.Success };

            //获取对应一批券明细列表
            Result<List<CardVoucherInfo>> couponListResult = await cviService.GetPageList(param);
            if (couponListResult.Code != Enum.Code.Success || couponListResult.Data.Count == 0)
            {
                result.Code = couponListResult.Code;
                result.Message = couponListResult.Message;
                return result;
            }

            List<long> cav2IDs = couponListResult.Data.Select(x => x.CAV2ID).Distinct().ToList();
            var cvrList = await cvrService.GetPageAffiliateList(cav2IDs);

            List<PutInChannel> channelList = await dcService.GetAllPutInChannel();

            //结果集处理
            result.Count = couponListResult.Count;
            result.Data = HandlePageResult(couponListResult.Data, cvrList, channelList);
            return result;
        }

        /// <summary>
        /// 获取券明细列表分页处理
        /// </summary>
        /// <param name="couponList"></param>
        /// <param name="cvrList"></param>
        /// <param name="channelList"></param>
        /// <returns></returns>
        private List<CouponInfoPageModel> HandlePageResult(List<CardVoucherInfo> couponList, List<CouponAffiliateV2> cvrList, List<PutInChannel> channelList)
        {
            List<CouponInfoPageModel> modelList = new List<CouponInfoPageModel>();

            foreach (var coupon in couponList)
            {
                CouponInfoPageModel info = Mc.Util.ModelConverter.ConvertObject<CardVoucherInfo, CouponInfoPageModel>(coupon);
                modelList.Add(info);
                
                //发券渠道
                var channelItem = channelList.FirstOrDefault(x => x.ID == coupon.PutInChannelID);
                info.PICName = channelItem?.Name;

                #region 券模板信息
                var ruleItem = cvrList.FirstOrDefault(x => x.ID == coupon.CAV2ID);
                HandlePageRuleResult(info, ruleItem);
                #endregion
            }

            return modelList;
        }

        /// <summary>
        /// 券对应模板信息赋值
        /// </summary>
        /// <param name="info"></param>
        /// <param name="ruleItem"></param>
        private void HandlePageRuleResult(CouponInfoPageModel info, CouponAffiliateV2 ruleItem)
        {
            if (ruleItem == null)
            {
                return;
            }

            info.RuleNo = ruleItem.CouponCenterRuleNo;
            info.Subtitle = ruleItem.Subtitle;
            info.SingleCosts = ruleItem.SingleCosts;
            info.ReduceMoney = ruleItem.ReduceMoney;
            info.Deductible = ruleItem.Deductible;
            info.DiscountAmount = ruleItem.DiscountAmount;
            info.IsPwdForVerify = ruleItem.IsPwdForVerify;
            info.InsteadMoney = ruleItem.InsteadMoney;
            info.InsteadTime = ruleItem.InsteadTime;
            info.ExchangeInfo = ruleItem.ExchangeInfo;
            info.YouHuiInfo = ruleItem.YouHuiInfo;
            info.Subsidy = ruleItem.Subsidy;
            info.DonationCount = ruleItem.DonationCount;
        }
        #endregion


        #region 根据券ID获取其明细信息
        /// <summary>
        /// 根据券ID获取其明细信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Result<CouponDetailModel>> GetCouponDetail(GetCouponDetailRequest request)
        {
            Result<CouponDetailModel> result = new Result<CouponDetailModel>() { Code = Code.Success };
            if (request == null || (request.GroupID <= 0 && request.MallID <= 0 && request.ShopID <= 0) || request.CouponID <= 0)
            {
                result.Code = Enum.Code.ParameterError;
                result.Message = result.Code.Description();
                return result;
            }

            //获取其对应券信息
            CardVoucherInfo coupon = await cviRepAsync.GetDetailByID(request.GroupID, request.MallID, request.ShopID, request.CouponID);
            if (coupon == null)
            {
                result.Code = Enum.Code.DataEmpty;
                result.Message = result.Code.Description();
                return result;
            }
            //券附属信息
            //CouponAffiliate affiliate = await ccCouponAffiliateRepAsync.GetDetailByCouponID(request.CouponID);
            CouponAffiliateV2 affiliate = await ccCouponAffiliateV2RepAsync.GetDetailByCAV2ID(coupon.CAV2ID);
            //渠道信息
            PutInChannel channel = await channelService.GetChannelByID(coupon.PutInChannelID);
            //核销信息
            VerificationRule veriRule = await versionRuleRepAsync.GetByVersionID(coupon.VerifiRuleVersionID);

            //处理结果集
            result.Data = HandleDetailResult(coupon, affiliate, channel, veriRule);
            return result;
        }

        /// <summary>
        /// 处理结果集
        /// </summary>
        /// <param name="coupon"></param>
        /// <param name="affiliate"></param>
        /// <param name="channel"></param>
        /// <param name="veriRule"></param>
        /// <returns></returns>
        private CouponDetailModel HandleDetailResult(CardVoucherInfo coupon, CouponAffiliateV2 affiliate, PutInChannel channel, VerificationRule veriRule)
        {
            CouponDetailModel detail = Mc.Util.ModelConverter.ConvertObject<CardVoucherInfo, CouponDetailModel>(coupon);
            detail.RuleID = coupon.CouponCenterRuleID;
            detail.VerificationSourceDesc = detail.VerificationSource.Description();

            #region 券附属信息赋值
            HandleDetailAffiliateResult(detail, affiliate);
            #endregion

            //券渠道名赋值
            detail.ChannelName = channel?.Name;

            #region 核销信息赋值
            if (veriRule != null)
            {
                detail.JoinMallList = Mc.Util.ModelConverter.ConvertObject<List<Entity.JoinMall>, List<ContractModel.JoinMall>>(veriRule.JoinMallList);
                detail.JoinShopList = Mc.Util.ModelConverter.ConvertObject<List<Entity.JoinShop>, List<ContractModel.JoinShop>>(veriRule.JoinShopList);
            }
            #endregion

            return detail;
        }

        /// <summary>
        /// 券明细的附属信息赋值
        /// </summary>
        /// <param name="detail"></param>
        /// <param name="affiliate"></param>
        private void HandleDetailAffiliateResult(CouponDetailModel detail, CouponAffiliateV2 affiliate)
        {
            detail.RuleNo = affiliate.CouponCenterRuleNo;
            detail.Subtitle = affiliate.Subtitle;
            detail.SingleCosts = affiliate.SingleCosts;
            detail.ReduceMoney = affiliate.ReduceMoney;
            detail.Deductible = affiliate.Deductible;
            detail.DiscountAmount = affiliate.DiscountAmount;
            detail.Desc = affiliate.Desc;
            detail.ConsumerHotline = affiliate.ConsumerHotline;
            detail.PartTimeDesc = CouponBusiness.GetPartTime(affiliate.PartTimeList, affiliate.DPTList);
            detail.IsPwdForVerify = affiliate.IsPwdForVerify;
            detail.OperationTips = affiliate.OperationTips;
            detail.UseDesc = affiliate.UseDesc;
            detail.MallLogo = affiliate.MallLogo;
            detail.InsteadMoney = affiliate.InsteadMoney;
            detail.InsteadTime = affiliate.InsteadTime;
            detail.ExchangeInfo = affiliate.ExchangeInfo;
            detail.YouHuiInfo = affiliate.YouHuiInfo;
            detail.Subsidy = affiliate.Subsidy;
            detail.ShowType = affiliate.ShowType;
            detail.IsAllApplyBusiness = affiliate.IsAllApplyBusiness;
            detail.ApplyChannelList = affiliate.ApplyChannelList;
            detail.GroupRuleNo = affiliate.GroupRuleNo;
            detail.DonationCount = affiliate.DonationCount;
        }
        #endregion
    }
}
