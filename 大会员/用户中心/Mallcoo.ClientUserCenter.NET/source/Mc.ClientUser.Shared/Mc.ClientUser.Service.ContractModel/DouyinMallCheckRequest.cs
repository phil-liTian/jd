using System;

namespace Mc.ClientUser.Service.ContractModel
{
    /// <summary>
    /// 抖音商场/商户校验请求
    /// </summary>
    public class DouyinMallCheckRequest
    {
        /// <summary>
        /// 已废弃：不再作为入参参与校验，可忽略
        /// </summary>
        public string AccountId { get; set; }

        /// <summary>
        /// 抖音侧商场编码，需转成 long 后作为猫酷项目 ID；转换失败视为项目 ID 不正确
        /// </summary>
        public string MallPoiCode { get; set; }

        /// <summary>
        /// 抖音侧核销门店编码。与 MallPoiCode 相同表示商场核销；不同时转成 long 作为猫酷商户 ID，并校验归属该商场
        /// </summary>
        public string ShopPoiCode { get; set; }
    }

    /// <summary>
    /// 抖音商场/商户校验结果
    /// </summary>
    public class DouyinMallCheckModel
    {
        /// <summary>
        /// 由 MallPoiCode 转换得到的猫酷项目 ID；转换失败时为 0
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 参与业务的猫酷商户 ID：商场核销且开启商场核销积分时为 DefaultShopID，否则由 ShopPoiCode 转换；无法解析时为 0
        /// </summary>
        public long ShopId { get; set; }
    }

    /// <summary>
    /// 抖音商场/商户校验的结果码
    /// </summary>
    public static class DouyinMallCheckCode
    {
        /// <summary>
        /// 校验通过
        /// </summary>
        public const int Success = 1;

        /// <summary>
        /// 当前项目 ID 不正确：MallPoiCode 为空、无法转换成 long，或项目不存在
        /// </summary>
        public const int MallIdInvalid = -1;

        /// <summary>
        /// 该项目未配置抖音会员卡：按 mallId / 所属 groupId 均查不到 Status=Normal 配置
        /// </summary>
        public const int AccountNotAuthorized = -2;

        /// <summary>
        /// 保留码：历史 accountId 与 mallId 不匹配（当前逻辑不再使用）
        /// </summary>
        public const int AccountMallMismatch = -3;

        /// <summary>
        /// 保留码：历史集团层项目不匹配（当前逻辑不再使用）
        /// </summary>
        public const int MallNotInGroup = -4;

        /// <summary>
        /// 门店核销时，ShopPoiCode 对应商户不属于该商场
        /// </summary>
        public const int ShopNotInMall = -5;
    }
}
