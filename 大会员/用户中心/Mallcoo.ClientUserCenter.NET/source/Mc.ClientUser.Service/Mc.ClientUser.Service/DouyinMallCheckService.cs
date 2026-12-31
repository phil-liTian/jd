using System;
using System.Threading.Tasks;
using Mallcoo.Extensions;
using Mc.ClientUser.Entity.MemberCard;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using MongoDB.Repository;
using Newtonsoft.Json;
using NLog;

namespace Mc.ClientUser.Service
{
    /// <summary>
    /// 抖音商场/商户校验服务
    /// <para>按 MallPoiCode 解析项目后，优先按商场层、其次按项目所属集团层查找抖音会员卡配置；
    /// 再按 MallPoiCode/ShopPoiCode 解析商户 ID，门店核销时校验商户归属该商场。</para>
    /// </summary>
    public static class DouyinMallCheckService
    {
        private static readonly Logger _logger = NLogFactory.Instance;
        private static readonly DouyinMemberCardConfigRepo douyinMemberCardConfigRepo = RepositoryContainer.Resolve<DouyinMemberCardConfigRepo>();
        private static readonly MallRepo mallRepo = RepositoryContainer.Resolve<MallRepo>();
        private static readonly ShopRepo shopRepo = RepositoryContainer.Resolve<ShopRepo>();
        private static readonly MallDouyinPointsRuleRepo mallDouyinPointsRuleRepo = RepositoryContainer.Resolve<MallDouyinPointsRuleRepo>();
        private static readonly UserBusinessPoolRepo userBusinessPoolRepo = RepositoryContainer.Resolve<UserBusinessPoolRepo>();

        /// <summary>
        /// 校验项目是否已配置抖音会员卡，并解析商户 ID
        /// </summary>
        /// <param name="request">MallPoiCode、ShopPoiCode；AccountId 已废弃可忽略</param>
        /// <returns>校验结果；Code=1 通过，其余为具体失败原因，MallId/ShopId 按可解析情况回填</returns>
        /// <remarks>MallPoiCode 转换失败或项目不存在返回 -1；按 mallId/groupId 查不到会员卡配置返回 -2；
        /// 门店核销时商户不属于该商场返回 -5。
        /// ShopId：MallPoiCode=ShopPoiCode 为商场核销，开启商场核销积分时取规则 DefaultShopID；否则将 ShopPoiCode 转 long 并校验归属。</remarks>
        public static async Task<ResponseModel<DouyinMallCheckModel>> CheckAsync(DouyinMallCheckRequest request)
        {
            _logger.Info("抖音商场商户校验入参：{0}", JsonConvert.SerializeObject(request));

            if (string.IsNullOrWhiteSpace(request?.ShopPoiCode))
            {
                return Fail(CodeEnum.ParamsError.GetValue(), "ShopPoiCode 不能为空", null, 0);
            }
            if (!TryParsePositiveLong(request.MallPoiCode, out var mallId))
            {
                return Fail(DouyinMallCheckCode.MallIdInvalid, "当前项目id不正确", null, 0);
            }

            var mall = await mallRepo.GetAsync(t => t.ID == mallId && t.Status == Status.Normal);
            if (mall == null)
            {
                return Fail(DouyinMallCheckCode.MallIdInvalid, "当前项目id不正确", mallId, 0,
                    "项目不存在或状态异常, MallId={0}", mallId);
            }

            var groupId = mall.GroupID ?? 0;
            var userBusinessPool=await userBusinessPoolRepo.GetAsync(t => t.GroupID == groupId && t.IDList.Contains(mallId) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
            var config = await douyinMemberCardConfigRepo.GetLatestByMallIdOrGroupIdAsync(mallId, groupId,userBusinessPool?.ID??0);
            if (config == null)
            {
                return Fail(DouyinMallCheckCode.AccountNotAuthorized, "该项目未配置抖音会员卡", mallId, 0,
                    "按商场/集团均未找到会员卡配置, MallId={0}, GroupID={1}", mallId, groupId);
            }

            _logger.Info("抖音商场商户校验命中会员卡配置：MallId={0}, GroupID={1}, ConfigId={2}, ConfigType={3}, AccountId={4}",
                mallId, groupId, config.ID, config.ConfigType, config.AccountId);

            var shopIdResult = await ResolveShopIdAsync(mallId, request.MallPoiCode, request.ShopPoiCode);
            if (!shopIdResult.Success)
            {
                return Fail(shopIdResult.Code, shopIdResult.Message, mallId, shopIdResult.ShopId);
            }

            var result = new ResponseModel<DouyinMallCheckModel>
            {
                Data = new DouyinMallCheckModel
                {
                    MallId = mallId,
                    ShopId = shopIdResult.ShopId
                }
            };
            _logger.Info("抖音商场商户校验通过：MallId={0}, ShopId={1}, IsMallVerify={2}, ConfigId={3}",
                mallId, shopIdResult.ShopId, shopIdResult.IsMallVerify, config.ID);
            return result;
        }

        /// <summary>
        /// 按商场/门店编码解析参与业务的商户 ID
        /// </summary>
        /// <param name="mallId">已由 MallPoiCode 转换得到的项目 ID</param>
        /// <param name="mallPoiCode">商场编码</param>
        /// <param name="shopPoiCode">核销门店编码</param>
        /// <returns>解析结果；商场核销未开启或未配置承接商户时 ShopId=0 仍视为成功</returns>
        private static async Task<ShopIdResolveResult> ResolveShopIdAsync(long mallId, string mallPoiCode, string shopPoiCode)
        {
            var normalizedMallCode = (mallPoiCode ?? string.Empty).Trim();
            var normalizedShopCode = (shopPoiCode ?? string.Empty).Trim();
            var isMallVerify = string.Equals(normalizedMallCode, normalizedShopCode, StringComparison.Ordinal);

            if (isMallVerify)
            {
                var rule = await mallDouyinPointsRuleRepo.GetByMallIdAsync(mallId);
                if (rule == null)
                {
                    _logger.Info("抖音商场商户校验：商场核销未查到积分规则，MallId={0}", mallId);
                    return ShopIdResolveResult.Ok(0, true);
                }
                if (!rule.OpenMallPoints)
                {
                    _logger.Info("抖音商场商户校验：商场核销未开启积分，MallId={0}", mallId);
                    return ShopIdResolveResult.Ok(0, true);
                }
                if (rule.DefaultShopID == null || rule.DefaultShopID <= 0)
                {
                    _logger.Info("抖音商场商户校验：商场核销已开启但未配置承接商户，MallId={0}", mallId);
                    return ShopIdResolveResult.Ok(0, true);
                }

                _logger.Info("抖音商场商户校验：商场核销使用承接商户，MallId={0}, DefaultShopID={1}",
                    mallId, rule.DefaultShopID.Value);
                return ShopIdResolveResult.Ok(rule.DefaultShopID.Value, true);
            }

            if (!TryParsePositiveLong(normalizedShopCode, out var shopId))
            {
                _logger.Warn("抖音商场商户校验：ShopPoiCode 无法转换为商户ID，MallId={0}, ShopPoiCode={1}",
                    mallId, shopPoiCode);
                return ShopIdResolveResult.Fail(CodeEnum.ParamsError.GetValue(), "ShopPoiCode 不正确", 0);
            }

            var shop = await shopRepo.GetAsync(t => t.ID == shopId && t.MallID == mallId && t.Status == Status.Normal);
            if (shop == null)
            {
                _logger.Warn("抖音商场商户校验：商户不属于该商场，MallId={0}, ShopId={1}", mallId, shopId);
                return ShopIdResolveResult.Fail(DouyinMallCheckCode.ShopNotInMall, "当前商户不属于该商场", shopId);
            }

            return ShopIdResolveResult.Ok(shopId, false);
        }

        /// <summary>
        /// 把抖音侧编码转成大于 0 的 long
        /// </summary>
        /// <returns>转换成功且大于 0 时返回 true</returns>
        private static bool TryParsePositiveLong(string code, out long value)
        {
            return long.TryParse((code ?? string.Empty).Trim(), out value) && value > 0;
        }

        /// <summary>
        /// 构造失败结果并记录日志
        /// </summary>
        private static ResponseModel<DouyinMallCheckModel> Fail(int code, string message, long? mallId, long shopId,
            string logTemplate = null, params object[] logArgs)
        {
            if (logTemplate != null)
            {
                _logger.Warn("抖音商场商户校验失败：" + logTemplate, logArgs);
            }
            else
            {
                _logger.Warn("抖音商场商户校验失败：Code={0}, Message={1}, MallId={2}, ShopId={3}",
                    code, message, mallId ?? 0, shopId);
            }
            return new ResponseModel<DouyinMallCheckModel>
            {
                Code = code,
                Message = message,
                Data = new DouyinMallCheckModel
                {
                    MallId = mallId ?? 0,
                    ShopId = shopId
                }
            };
        }

        /// <summary>
        /// 商户 ID 解析结果
        /// </summary>
        private sealed class ShopIdResolveResult
        {
            public bool Success { get; private set; }
            public int Code { get; private set; }
            public string Message { get; private set; }
            public long ShopId { get; private set; }
            public bool IsMallVerify { get; private set; }

            public static ShopIdResolveResult Ok(long shopId, bool isMallVerify)
            {
                return new ShopIdResolveResult
                {
                    Success = true,
                    Code = DouyinMallCheckCode.Success,
                    ShopId = shopId,
                    IsMallVerify = isMallVerify
                };
            }

            public static ShopIdResolveResult Fail(int code, string message, long shopId)
            {
                return new ShopIdResolveResult
                {
                    Success = false,
                    Code = code,
                    Message = message,
                    ShopId = shopId
                };
            }
        }
    }
}
