using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.MP.Use;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.MP.Repository;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service.Use
{
    /// <summary>
    /// 用券service
    /// </summary>
    public class UseCouponService
    {
        #region GetInstance
        private static Lazy<UseCouponService> lazy = new Lazy<UseCouponService>(() => { return new UseCouponService(); });
        public static UseCouponService GetInstance => lazy.Value;
        private UseCouponService() { }
        #endregion

        #region Init
        /// <summary>
        /// CMS相关服务
        /// </summary>
        private static CMSService cmsService = new CMSService();

        /// <summary>
        /// 卡券模板信息服务
        /// </summary>
        private static CardVoucherRuleService cvrService = new CardVoucherRuleService();

        /// <summary>
        /// 券仓储实例
        /// </summary>
        private CardVoucherInfoRepositoryAsync couponRepAsync = RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();
        #endregion

        #region 商场核销
        /// <summary>
        /// 商场核销
        /// </summary>
        /// <param name="operatorMallID"></param>
        /// <param name="vcodeList"></param>
        /// <param name="operatorID"></param>
        /// <param name="operatorName"></param>
        /// <returns></returns>
        public async Task<MPResponse<VerificationModel>> MallVerification(long operatorMallID, List<string> vcodeList
            , long operatorID, string operatorName)
        {
            return await Verification(operatorMallID, 0, vcodeList, operatorID, operatorName);
        }
        #endregion

        #region 商户核销
        /// <summary>
        /// 商户核销
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="operatorShopID"></param>
        /// <param name="vcodeList"></param>
        /// <param name="operatorID"></param>
        /// <param name="operatorName"></param>
        /// <returns></returns>
        public async Task<MPResponse<VerificationModel>> ShopVerification(long mallID, long operatorShopID, List<string> vcodeList
            , long operatorID, string operatorName)
        {
            return await Verification(mallID, operatorShopID, vcodeList, operatorID, operatorName);
        }
        #endregion

        #region 核销指定券【支持商场或商户来核销】
        /// <summary>
        /// 核销指定券【支持商场或商户来核销】
        /// </summary>
        /// <param name="mallID">操作商场ID</param>
        /// <param name="operatShopID">操作商户ID</param>
        /// <param name="vcodeList">要核销的券码集合</param>
        /// <param name="operatorID">操作人ID</param>
        /// <param name="operatorName">操作人名</param>
        /// <returns></returns>
        private async Task<MPResponse<VerificationModel>> Verification(long mallID, long operatShopID, List<string> vcodeList
            , long operatorID, string operatorName)
        {
            MPResponse<VerificationModel> response = new MPResponse<VerificationModel>();

            //获取核销券接口入参对象
            UseCouponParam param = await GetUseRequest(mallID, operatShopID, vcodeList, operatorID, operatorName);

            #region V2版本核销
            var useCouponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.Use(param);
            response.Code = (Code)useCouponResult.Code;
            response.Message = useCouponResult.Message;
            if (useCouponResult.Code != Coupon.API.ClientCode.APIClientCode.Success || useCouponResult.Data == null
                || useCouponResult.Data.UseInfoList == null || useCouponResult.Data.UseInfoList.Count == 0)
            {
                return response;
            }
            #endregion

            //结果集处理
            response.Data = await HandUseModel(vcodeList, useCouponResult.Data);
            return response;
        }

        #region 核销成功的结果集处理
        /// <summary>
        /// 核销成功的结果集处理
        /// </summary>
        /// <param name="vcodeList"></param>
        /// <param name="useRawModel"></param>
        /// <returns></returns>
        private async Task<VerificationModel> HandUseModel(List<string> vcodeList, UseCouponModel useRawModel)
        {
            List<CardVoucherInfo> couponList = await couponRepAsync.GetListByVCodeListForMpUse(vcodeList);
            var ruleEntity = await cvrService.GetByID(useRawModel.UseInfoList.First().CVRID);
            VerificationModel model = new VerificationModel()
            {
                Name = ruleEntity.Name,
                RuleNo = ruleEntity.RuleNo,
                TypeDesc = ruleEntity.Type.Description(),
                Desc = CouponBusiness.GenerateCouponDesc(ruleEntity),
                CouponList = new List<VerifiCouponModel>(couponList.Count)
            };
            foreach (CardVoucherInfo coupon in couponList)
            {
                model.CouponList.Add(new VerifiCouponModel()
                {
                    VCode = coupon.VCode,
                    OperatorBodyName = coupon.Verification == VerificationType.MallVerification ? coupon.OperatorMallName : (coupon.Verification == VerificationType.ShopVerification ? coupon.OperatorShopName : ""),
                    OperatorName = coupon.OperatorName,
                    OperatorTimeDesc = coupon.OperatorTime > DateTime.MinValue ? coupon.OperatorTime.ToString("yyyy-MM-dd HH:mm:ss") : "",
                    ReceiveTimeDesc = coupon.ReceiveTime > DateTime.MinValue ? coupon.ReceiveTime.ToString("yyyy-MM-dd HH:mm:ss") : "",
                    Mobile = coupon.Mobile,
                    UseStateDesc = coupon.UseState.Description()
                });
            }

            return model;
        }
        #endregion

        #region 获取核销券接口入参对象
        /// <summary>
        /// 获取核销券接口入参对象
        /// </summary>
        /// <param name="operatMallID">核销商场ID</param>
        /// <param name="operatShopID">核销商户ID，没有传0</param>
        /// <param name="vcodeList">要核销的券码集合</param>
        /// <param name="operatorID">核销人ID</param>
        /// <param name="operatorName">核销人姓名</param>
        /// <returns></returns>
        private static async Task<UseCouponParam> GetUseRequest(long operatMallID, long operatShopID, List<string> vcodeList
            , long operatorID, string operatorName)
        {
            var shopName = string.Empty;
            var mallName = string.Empty;
            if (operatMallID > 0)
            {
                mallName = await cmsService.GetByMallName(operatMallID);
            }

            if (operatShopID > 0)
            {
                shopName += await cmsService.GetShopName(operatShopID);
            }

            #region 拼接v2版本券核销参数
            var param = new UseCouponParam
            {
                ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.MP,
                ChangePlatform = Mc.CouponCenter.Enum.CouponChangePlatformV2.Web,
                IsAllSuccess = true,
                MallID = operatMallID,
                MallName = mallName,
                OperatorID = operatorID,
                OperatorName = operatorName,
                UseShopID = operatShopID,
                UseShopName = shopName,
                UseInfoList = new List<UseCoupon_Input>(vcodeList.Count)
            };
            foreach (string vcode in vcodeList)
            {
                param.UseInfoList.Add(new UseCoupon_Input()
                {
                    VCode = vcode
                });
            }
            #endregion

            return param;
        }
        #endregion
        #endregion
    }
}
