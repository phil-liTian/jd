using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MallCoo.Framework.MongoDB;
using Mallcoo.Extensions;
using Mc.ClientUser.Entity.MemberCard;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using NLog;

namespace Mc.ClientUser.Service
{
    /// <summary>
    /// 抖音无感积分可积分判定服务
    /// <para>按“项目无感积分开关 → 当前抖音账号对应用户 → 可积分商品范围”的顺序逐级判断，
    /// 命中第一处不满足即返回具体原因；本服务只做判定，不写入任何数据、不产生积分。</para>
    /// </summary>
    public static class DouyinPointsEligibilityService
    {
        #region 抖音商品字段口径

        /// <summary>
        /// 交易类型：买单
        /// </summary>
        private const int TradeTypeBuyOrder = 110;

        /// <summary>
        /// 权益包标识：主品
        /// </summary>
        private const int PatternTypeMain = 1;

        /// <summary>
        /// 权益包标识：子品
        /// </summary>
        private const int PatternTypeSub = 0;

        #endregion

        #region 积分商品业务类别

        /// <summary>
        /// 普通团购商品
        /// </summary>
        private const int ProductTypeNormalGroup = 1;

        /// <summary>
        /// 多次核销
        /// </summary>
        private const int ProductTypeMultiVerify = 2;

        /// <summary>
        /// 商场权益包
        /// </summary>
        private const int ProductTypeMallBenefitPackage = 3;

        /// <summary>
        /// 纯买单/买单尾款
        /// </summary>
        private const int ProductTypePurePayOrder = 4;

        #endregion

        /// <summary>
        /// 履约方式：即送
        /// </summary>
        private const int FulfillmentTypeImmediate = 1;

        /// <summary>
        /// 履约方式：非即送
        /// </summary>
        private const int FulfillmentTypeDeferred = 2;

        /// <summary>
        /// 商户范围类型：全部商户
        /// </summary>
        private const int JoinTypeAllShop = 1;

        #region 判定结果码

        /// <summary>
        /// 可积分
        /// </summary>
        private const int ReasonSuccess = 0;

        /// <summary>
        /// 项目未配置无感积分范围
        /// </summary>
        private const int ReasonRuleAbsent = 1001;

        /// <summary>
        /// 项目无感积分开关未开启
        /// </summary>
        private const int ReasonPointsSwitchOff = 1002;

        /// <summary>
        /// 未找到抖音账号对应的用户绑定
        /// </summary>
        private const int ReasonUserNotBound = 2001;

        /// <summary>
        /// 商品类型不在可积分范围
        /// </summary>
        private const int ReasonProductTypeNotMatched = 3001;

        /// <summary>
        /// 履约方式未开启积分
        /// </summary>
        private const int ReasonFulfillmentDisabled = 3002;

        /// <summary>
        /// 商户不在该履约方式的可积分商户范围
        /// </summary>
        private const int ReasonShopNotMatched = 3003;

        /// <summary>
        /// 商场核销未开启积分
        /// </summary>
        private const int ReasonMallVerifyDisabled = 3004;

        /// <summary>
        /// 商场核销未配置承接商户
        /// </summary>
        private const int ReasonMallVerifyShopAbsent = 3005;

        /// <summary>
        /// 商场权益包主品不参与积分
        /// </summary>
        private const int ReasonBenefitPackageMainProduct = 3006;

        #endregion

        private static readonly Logger _logger = NLogFactory.Instance;

        private static readonly MallDouyinPointsRuleRepo mallPointsRuleRepo =
            RepositoryContainer.Resolve<MallDouyinPointsRuleRepo>();

        /// <summary>
        /// 判断一笔抖音核销消费是否可以积分
        /// </summary>
        /// <param name="request">判定请求，字段口径对齐自动积分交易事件通知</param>
        /// <returns>判定结果；Code=1 表示判定完成（是否可积分见 Data.ReasonCode，0 为可积分，其余为不可积分原因），Code 非 1 表示参数或系统异常</returns>
        /// <remarks>判定顺序固定：项目无感积分开关（MallDouyinPointsRule.PointsEnabled）→ 抖音账号对应用户 →
        /// 可积分商品范围（商品业务类别、履约方式、商户范围、商场核销承接商户）。
        /// 平台商场状态与用户授权状态不参与判定，以抖音侧推送为准；未配置范围一律视为不积分，不做全量兜底。</remarks>
        public static async Task<ResponseModel<DouyinPointsEligibilityModel>> CheckEligibilityAsync(
            DouyinPointsEligibilityRequest request)
        {
            _logger.Info("抖音无感积分可积分判定入参：{0}", JsonConvert.SerializeObject(request));

            var response = new ResponseModel<DouyinPointsEligibilityModel>();
            var validateMessage = ValidateRequest(request);
            if (validateMessage != null)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = validateMessage;
                _logger.Warn("抖音无感积分可积分判定参数不合法：{0}，报文：{1}", validateMessage, JsonConvert.SerializeObject(request));
                return response;
            }

            try
            {
                var mallId = request.MallId.Value;
                var isMallVerify = IsMallVerify(request.StorePoiId, request.MallPoiId);
                var productType = ClassifyProductType(request);
                var model = new DouyinPointsEligibilityModel
                {
                    MallId = mallId,
                    ShopId = request.ShopId,
                    IsMallVerify = isMallVerify,
                    ProductType = productType,
                    ProductTypeName = GetProductTypeText(productType)
                };

                // 第一级：项目无感积分开关
                var rule = await mallPointsRuleRepo.GetByMallIdAsync(mallId);
                if (rule == null)
                {
                    return FillReject(response, model, ReasonRuleAbsent, "本项目未配置抖音无感积分范围");
                }

                if (!rule.PointsEnabled)
                {
                    return FillReject(response, model, ReasonPointsSwitchOff, "本项目无感积分开关未开启");
                }

                // 第二级：当前抖音账号对应的用户
                var bindingRes = await UserSNSInfoService.GetDouyinLaikeUserInfo(new GetDouyinLaikeUserInfoRequest()
                {
                    OpenID = request.OpenId,
                    AccountID = request.AccountId,
                });
                if (bindingRes.Code != 1 || bindingRes.Data == null || bindingRes.Data.UserID == 0)
                {
                    return FillReject(response, model, ReasonUserNotBound, "未找到该抖音账号在本项目下的用户绑定");
                }

                model.UserId = bindingRes.Data.UserID;

                // 第三级：可积分商品范围（商品业务类别、履约方式、商户范围、商场核销承接商户）
                var ruleReject = EvaluatePointsRule(rule, request, productType, isMallVerify, model);
                if (ruleReject != null)
                {
                    return FillReject(response, model, ruleReject.Value.code, ruleReject.Value.reason);
                }

                model.ReasonCode = ReasonSuccess;
                model.Reason = "可积分";
                response.Data = model;
                return response;
            }
            catch (Exception ex)
            {
                response.Code = CodeEnum.Error.GetValue();
                response.Message = "可积分判定异常：" + ex.Message;
                _logger.Error(ex, "抖音无感积分可积分判定异常，报文：{0}", JsonConvert.SerializeObject(request));
                return response;
            }
        }

        /// <summary>
        /// 校验判定请求的必填项与枚举范围
        /// </summary>
        /// <returns>校验不通过时返回失败原因，通过时返回 null</returns>
        private static string ValidateRequest(DouyinPointsEligibilityRequest request)
        {
            if (request == null)
            {
                return "请求不能为空";
            }

            if (string.IsNullOrWhiteSpace(request.OpenId))
            {
                return "open_id 不能为空";
            }

            if (request.MallId == null || request.MallId <= 0)
            {
                return "mall_id 不能为空";
            }

            if (request.ShopId == null || request.ShopId <= 0)
            {
                return "shop_id 不能为空";
            }

            if (request.FulfillmentType != FulfillmentTypeImmediate &&
                request.FulfillmentType != FulfillmentTypeDeferred)
            {
                return "fulfillment_type 枚举不支持，仅支持 1即送 2非即送";
            }

            if (request.TradeType != TradeTypeBuyOrder && request.ProductType == 0)
            {
                return "非买单场景 product_type 不能为空";
            }

            return null;
        }

        /// <summary>
        /// 判断是否为商场核销：核销门店 POI 与核销商场 POI 为同一标识
        /// </summary>
        private static bool IsMallVerify(string storePoiId, string mallPoiId)
        {
            return !string.IsNullOrWhiteSpace(storePoiId)
                   && !string.IsNullOrWhiteSpace(mallPoiId)
                   && string.Equals(storePoiId.Trim(), mallPoiId.Trim(), StringComparison.Ordinal);
        }

        /// <summary>
        /// 按抖音原始商品字段推导积分商品业务类别
        /// </summary>
        /// <param name="request">判定请求</param>
        /// <returns>积分商品业务类别：1普通团购商品 2多次核销 3商场权益包 4纯买单/买单尾款；权益包主品返回 0 由后续判定拦截</returns>
        /// <remarks>归类顺序与产品确认口径一致：先看 trade_type=110 归买单/买单尾款；
        /// 再看权益包主品（pattern_type=1）不参与积分；随后按 type + sub_type 组合识别商场权益包子品与多次核销；
        /// 其余一律归普通团购商品。</remarks>
        private static int ClassifyProductType(DouyinPointsEligibilityRequest request)
        {
            if (request.TradeType == TradeTypeBuyOrder)
            {
                return ProductTypePurePayOrder;
            }

            var type = request.ProductType;
            var subType = request.ProductSubType;
            if (type == 1 && subType == 101 && request.PatternType == PatternTypeMain)
            {
                return 0;
            }

            if ((type == 1 && subType == 101 && request.PatternType == PatternTypeSub)
                || (type == 11 && subType == 1103 && request.PatternType == PatternTypeSub))
            {
                return ProductTypeMallBenefitPackage;
            }

            if ((type == 15 && subType == 0) || (type == 15 && subType == 1501) || (type == 15 && subType == 1502))
            {
                return ProductTypeMultiVerify;
            }

            return ProductTypeNormalGroup;
        }

        /// <summary>
        /// 第三级判定：按项目积分范围规则判断商品业务类别、履约方式、商户范围与商场核销承接商户
        /// </summary>
        /// <param name="rule">项目积分范围规则</param>
        /// <param name="request">判定请求</param>
        /// <param name="productType">由抖音原始商品字段推导出的积分商品业务类别</param>
        /// <param name="isMallVerify">是否按商场核销判定</param>
        /// <param name="model">判定结果，商户ID可能被承接商户替换</param>
        /// <returns>不通过时返回结果码与原因，通过时返回 null</returns>
        private static (int code, string reason)? EvaluatePointsRule(MallDouyinPointsRule rule,
            DouyinPointsEligibilityRequest request,
            int productType, bool isMallVerify, DouyinPointsEligibilityModel model)
        {
            if (productType == 0)
            {
                return (ReasonBenefitPackageMainProduct, "商场权益包主品不参与积分，仅子品按分摊金额积分");
            }

            if (rule.ProductTypeList == null || !rule.ProductTypeList.Contains(productType))
            {
                return (ReasonProductTypeNotMatched, "商品类型不在可积分范围：" + GetProductTypeText(productType));
            }

            var fulfillmentType = request.FulfillmentType;
            var fulfillment = rule.FulfillmentList?.FirstOrDefault(t => t != null && t.Type == fulfillmentType);
            if (fulfillment == null || fulfillment.Enabled != true)
            {
                return (ReasonFulfillmentDisabled, "履约方式未开启积分：" + GetFulfillmentTypeText(fulfillmentType));
            }

            var shopId = request.ShopId;
            if (isMallVerify)
            {
                if (!rule.OpenMallPoints)
                {
                    _logger.Info("抖音无感积分可积分判定：商场核销未开启积分，MallID={0}", rule.MallID);
                    return (ReasonMallVerifyDisabled, "商场核销未开启积分");
                }

                if (rule.DefaultShopID == null || rule.DefaultShopID <= 0)
                {
                    _logger.Info("抖音无感积分可积分判定：商场核销未配置承接商户，MallID={0}", rule.MallID);
                    return (ReasonMallVerifyShopAbsent, "商场核销未配置承接商户");
                }

                // 商场核销以项目映射的承接商户参与履约商户范围匹配，不直接用核销门店商户
                shopId = rule.DefaultShopID.Value;
            }

            model.ShopId = shopId;

            if (fulfillment.JoinType == JoinTypeAllShop)
            {
                return null;
            }

            if (fulfillment.ShopIdList == null || !fulfillment.ShopIdList.Contains(shopId))
            {
                _logger.Info("抖音无感积分可积分判定：商户不在该履约方式的可积分商户范围，MallID={0}, ShopID={1}, IsMallVerify={2}",
                    rule.MallID, shopId, isMallVerify);
                return (ReasonShopNotMatched, isMallVerify
                    ? "商场核销承接商户不在该履约方式的可积分商户范围"
                    : "当前商户不在该履约方式的可积分商户范围");
            }

            return null;
        }

        /// <summary>
        /// 填充不通过结果并记录判定日志
        /// </summary>
        private static ResponseModel<DouyinPointsEligibilityModel> FillReject(
            ResponseModel<DouyinPointsEligibilityModel> response, DouyinPointsEligibilityModel model, int reasonCode,
            string reason)
        {
            model.ReasonCode = reasonCode;
            model.Reason = reason;
            response.Data = model;
            return response;
        }

        /// <summary>
        /// 积分商品业务类别枚举转文案
        /// </summary>
        private static string GetProductTypeText(int productType)
        {
            switch (productType)
            {
                case ProductTypeNormalGroup: return "普通团购商品";
                case ProductTypeMultiVerify: return "多次核销类";
                case ProductTypeMallBenefitPackage: return "商场权益包";
                case ProductTypePurePayOrder: return "纯买单/买单尾款";
                default: return "未归入积分类别";
            }
        }

        /// <summary>
        /// 履约方式枚举转文案
        /// </summary>
        private static string GetFulfillmentTypeText(int fulfillmentType)
        {
            switch (fulfillmentType)
            {
                case FulfillmentTypeImmediate: return "即送";
                case FulfillmentTypeDeferred: return "非即送";
                default: return "未知履约方式(" + fulfillmentType + ")";
            }
        }
    }
}