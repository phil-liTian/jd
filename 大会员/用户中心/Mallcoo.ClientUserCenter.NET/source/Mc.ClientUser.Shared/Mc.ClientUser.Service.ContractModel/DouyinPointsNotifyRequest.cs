using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mc.ClientUser.Service.ContractModel
{
    /// <summary>
    /// 抖音来客 POI 信息，对应协议中的 PoiInfo
    /// </summary>
    public class DouyinPointsPoiInfo
    {
        /// <summary>
        /// POI 名称
        /// </summary>
        [JsonProperty("name")]
        public string Name { get; set; }

        /// <summary>
        /// POI ID
        /// </summary>
        [JsonProperty("id")]
        public string Id { get; set; }

        /// <summary>
        /// 三方编码，商场侧为猫酷商场ID，门店侧为猫酷商铺ID，统一转 long 落库
        /// </summary>
        [JsonProperty("code")]
        public string Code { get; set; }
    }

    /// <summary>
    /// 商家下商场无感积分能力状态变更通知请求（SPI Action：merchant.member.mall_points_status.notify）
    /// </summary>
    public class DouyinMallPointsStatusNotifyRequest
    {
        /// <summary>
        /// 商场商家抖音来客总部账户 ID
        /// </summary>
        [JsonProperty("account_id")]
        public string AccountId { get; set; }

        /// <summary>
        /// 商场 POI 信息
        /// </summary>
        [JsonProperty("mall_poi_info")]
        public DouyinPointsPoiInfo MallPoiInfo { get; set; }

        /// <summary>
        /// 商场自动积分功能有效开始时间，毫秒时间戳
        /// </summary>
        [JsonProperty("effective_start_time")]
        public long? EffectiveStartTime { get; set; }

        /// <summary>
        /// 商场自动积分功能有效结束时间，毫秒时间戳
        /// </summary>
        [JsonProperty("effective_end_time")]
        public long? EffectiveEndTime { get; set; }

        /// <summary>
        /// 商场开通状态：1待生效 2生效中 3已失效
        /// </summary>
        [JsonProperty("status")]
        public int? Status { get; set; }

        /// <summary>
        /// 本次状态发生变化的时间，毫秒时间戳
        /// </summary>
        [JsonProperty("change_time")]
        public long? ChangeTime { get; set; }

        /// <summary>
        /// 稳定变更原因枚举
        /// </summary>
        [JsonProperty("change_reason_code")]
        public int? ChangeReasonCode { get; set; }
    }

    /// <summary>
    /// 商场内可积分门店范围变更通知请求（SPI Action：merchant.member.mall_scorable_store.notify）
    /// </summary>
    public class DouyinMallScorableStoreNotifyRequest
    {
        /// <summary>
        /// 商场商家抖音来客总部账户 ID
        /// </summary>
        [JsonProperty("account_id")]
        public string AccountId { get; set; }

        /// <summary>
        /// 商场 POI 信息
        /// </summary>
        [JsonProperty("mall_poi_info")]
        public DouyinPointsPoiInfo MallPoiInfo { get; set; }

        /// <summary>
        /// 当前时刻最新全量可积分商铺列表；空列表或 null 表示清空原范围
        /// </summary>
        [JsonProperty("scorable_store_list")]
        public List<DouyinPointsPoiInfo> ScorableStoreList { get; set; }

        /// <summary>
        /// 本次范围变更时间，毫秒时间戳
        /// </summary>
        [JsonProperty("change_time")]
        public long? ChangeTime { get; set; }

        /// <summary>
        /// 变更原因：1商家编辑 2门店停业 3商场关系解除 4治理封禁 5门店恢复
        /// </summary>
        [JsonProperty("change_reason_code")]
        public int? ChangeReasonCode { get; set; }
    }

    /// <summary>
    /// 用户自动积分授权状态变更通知请求（SPI Action：merchant.member.points_auth.notify）
    /// </summary>
    public class DouyinPointsAuthNotifyRequest
    {
        /// <summary>
        /// 当前目标 client_key 应用维度的用户 OpenID
        /// </summary>
        [JsonProperty("open_id")]
        public string OpenId { get; set; }

        /// <summary>
        /// 商场商家抖音来客总部账户 ID
        /// </summary>
        [JsonProperty("account_id")]
        public string AccountId { get; set; }

        /// <summary>
        /// 授权状态：1已授权 2已取消
        /// </summary>
        [JsonProperty("status")]
        public int Status { get; set; }

        /// <summary>
        /// 授权状态变更时间，毫秒时间戳
        /// </summary>
        [JsonProperty("change_time")]
        public long? ChangeTime { get; set; }

        /// <summary>
        /// 变更原因：1用户授权 2用户主动取消 3用户解绑/退会
        /// </summary>
        [JsonProperty("change_reason_code")]
        public int ChangeReasonCode { get; set; }
    }
}
