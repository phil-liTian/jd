using Newtonsoft.Json;

namespace Mc.ClientUser.Service.ContractModel
{
    /// <summary>
    /// 抖音无感积分可积分判定请求
    /// <para>字段口径对齐自动积分交易事件通知（merchant.member.points_event.notify）：由通知处理方把一条核销事件
    /// 转换成该请求，用于在落库前判断这笔消费是否可以积分。商品业务类别由本接口按抖音原始商品字段推导，不需调用方传入。</para>
    /// </summary>
    public class DouyinPointsEligibilityRequest
    {
        /// <summary>
        /// 用户 OpenID（应用维度），必填
        /// </summary>
        public string OpenId { get; set; }

        /// <summary>
        /// 猫酷项目ID，必填
        /// </summary>
        public long? MallId { get; set; }

        /// <summary>
        /// 抖音来客总部账户ID，选填；传值时用于精确匹配抖音会员绑定
        /// </summary>
        public string AccountId { get; set; }

        /// <summary>
        /// 核销门店对应的猫酷商户ID，必填；商场核销场景会被承接商户替换
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 核销门店抖音POI ID，选填；与 mall_poi_id 相同即判定为商场核销
        /// </summary>
        public string StorePoiId { get; set; }

        /// <summary>
        /// 核销商场抖音POI ID，选填
        /// </summary>
        public string MallPoiId { get; set; }

        /// <summary>
        /// 履约方式：1即送 2非即送，必填
        /// </summary>
        public int FulfillmentType { get; set; }

        /// <summary>
        /// 交易类型，选填；110 表示买单，按纯买单/买单尾款归类
        /// </summary>
        public int TradeType { get; set; }

        /// <summary>
        /// 抖音商品类型（协议 product_info.type），非买单场景必填
        /// </summary>
        [JsonProperty("product_type")]
        public int ProductType { get; set; }

        /// <summary>
        /// 抖音商品子类型（协议 product_info.sub_type），选填
        /// </summary>
        [JsonProperty("product_sub_type")]
        public int ProductSubType { get; set; }

        /// <summary>
        /// 权益包主/子品标识：1主品 0子品，选填
        /// </summary>
        [JsonProperty("pattern_type")]
        public int PatternType { get; set; }
    }

    /// <summary>
    /// 抖音无感积分可积分判定结果
    /// </summary>
    public class DouyinPointsEligibilityModel
    {
        /// <summary>
        /// 判定结果码，0 表示可积分，其余为不可积分的具体原因
        /// <para>代码段划分：1xxx 项目无感积分配置，2xxx 用户绑定，3xxx 商品与商户范围</para>
        /// <list type="table">
        /// <item><term>0</term><description>可积分</description></item>
        /// <item><term>1001</term><description>本项目未配置抖音无感积分范围（MallDouyinPointsRule 不存在）</description></item>
        /// <item><term>1002</term><description>本项目无感积分开关未开启（PointsEnabled=false）</description></item>
        /// <item><term>2001</term><description>未找到该抖音账号在本项目下的用户绑定</description></item>
        /// <item><term>3001</term><description>商品类型不在可积分范围（推导出的商品类别未被配置勾选）</description></item>
        /// <item><term>3002</term><description>履约方式未开启积分（该 fulfillment_type 未勾选）</description></item>
        /// <item><term>3003</term><description>商户不在该履约方式的可积分商户范围（指定商户名单不含该商户）</description></item>
        /// <item><term>3004</term><description>商场核销未开启积分（OpenMallPoints=false）</description></item>
        /// <item><term>3005</term><description>商场核销未配置承接商户（DefaultShopID 为空）</description></item>
        /// <item><term>3006</term><description>商场权益包主品不参与积分（仅子品按分摊金额积分）</description></item>
        /// </list>
        /// </summary>
        public int ReasonCode { get; set; }

        /// <summary>
        /// 不可积分的具体原因；可积分时为“可积分”
        /// </summary>
        public string Reason { get; set; }

        /// <summary>
        /// 命中的猫酷项目ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 命中的猫酷用户ID，未匹配到用户时为 0
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 参与判定的商户ID：普通门店核销为请求商户，商场核销为承接商户
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 是否按商场核销判定
        /// </summary>
        public bool IsMallVerify { get; set; }

        /// <summary>
        /// 由抖音原始商品字段推导出的积分商品业务类别：1普通团购商品 2多次核销 3商场权益包 4纯买单/买单尾款；未推导出时为 0
        /// </summary>
        public int ProductType { get; set; }

        /// <summary>
        /// 积分商品业务类别名称，便于排查
        /// </summary>
        public string ProductTypeName { get; set; }
    }
}
