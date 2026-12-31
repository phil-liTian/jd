using Mc.Gift.Enum;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Newtonsoft.Json;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.ClientApp.ContractModel
{
    public class GiftInfoListRequest : RequestModel, ISearchKey
    {
        [JsonProperty("mid")]
        public long MallID { get; set; }
        [JsonProperty("m")]
        public long? UID { get; set; }
        [JsonProperty("cid")]
        public long? CategoryID { get; set; }
        [JsonProperty("bs")]
        public int? BonusSort { get; set; }// 积分排序 0:asc,1:desc
        [JsonProperty("pi")]
        public int PageIndex { get; set; } = 1;
        [JsonProperty("ps")]
        public int PageSize { get; set; } = 10;
        /// <summary>
        /// 是否客服台礼品
        /// </summary>
        public bool? IsMPGift { get; set; }

        /// <summary>
        /// 关键字
        /// </summary>
        public string KeyWord { get; set; }

        /// <summary>
        /// 库存来源
        /// </summary>
        public GiftType? GiftType { get; set; }
        /// <summary>
        /// 我可兑换
        /// </summary>
        [JsonProperty("ce")]
        public int CanExchange { get; set; } = 0;

        /// <summary>
        /// 礼品分类(多个分类)
        /// </summary>
        [JsonProperty("cids")]
        public List<long> CategoryIDs { get; set; }

        /// <summary>
        /// 排除礼品分类(排除这些分类id的礼品)
        /// </summary>
        [JsonProperty("ecids")]
        public List<long> ExcludeCategoryIDs { get; set; }

        /// <summary>
        /// 搜索字段 1：最新(日期倒序) 2：最热（权重倒叙） 3:已兑数量倒叙
        /// </summary>
        [JsonProperty("st")]
        public int? SearchType { get; set; }

        /// <summary>
        /// 不看售罄
        /// </summary>
        public int NotSellOut { get; set; } = 0;
        /// <summary>
        /// 根据ids选择商品
        /// </summary>
        public List<long> Ids { get; set; }
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }

        public long? ShopId { get; set; }
        /// <summary>
        /// 最大积分
        /// </summary>
        public double? MaxBonus{ get; set; }
        /// <summary>
        /// 最小积分
        /// </summary>
        public double? MinBonus { get; set; }

        /// <summary>
        /// 专享过滤列表（可多传），匹配 GiftInfo.Labels 标签字段，不传或为空则不过滤。
        /// </summary>
        [JsonProperty("excl")]
        public List<string> ExclusiveFilters { get; set; }

        /// <summary>
        /// 最新上架过滤：1=只查近三个月内创建的礼品，0或不传=不过滤
        /// </summary>
        [JsonProperty("isnew")]
        public int IsNew { get; set; } = 0;
    }

    [DataContract]
    public class GiftInfoListResponse : ResponseModel<List<GiftInfoModel>>
    {
        [DataMember(Name = "c")]
        public long Count { get; set; }
    }

    /// <summary>
    /// 礼品列表请求（V2，支持分页、多维排序、专享过滤、我可兑换、多分类）
    /// </summary>
    public class GiftInfoListV2Request : RequestModel
    {
        /// <summary>商场ID</summary>
        [JsonProperty("mid")]
        public long MallID { get; set; }

        /// <summary>用户ID（我可兑换时必传）</summary>
        [JsonProperty("m")]
        public long? UID { get; set; }

        // ── 分页 ──────────────────────────────────────────────────
        /// <summary>页码，默认 1</summary>
        [JsonProperty("pi")]
        public int PageIndex { get; set; } = 1;

        /// <summary>每页条数，默认 10</summary>
        [JsonProperty("ps")]
        public int PageSize { get; set; } = 10;

        // ── 排序 ──────────────────────────────────────────────────
        /// <summary>
        /// 基础排序（与积分排序可组合）：
        /// 0 = 默认排序（权重倒序 + 时间倒序）；
        /// 1 = 时间倒序（最新）；
        /// 2 = 人气倒序（权重倒序）
        /// </summary>
        [JsonProperty("sort")]
        public int SortType { get; set; } = 0;

        /// <summary>
        /// 积分排序（可与基础排序组合）：
        /// null = 不按积分排序；
        /// 0 = 积分从低到高；
        /// 1 = 积分从高到低
        /// </summary>
        [JsonProperty("bs")]
        public int? BonusSort { get; set; }

        // ── 专享过滤 ───────────────────────────────────────────────
        /// <summary>
        /// 专享过滤列表（可多传），匹配 GiftInfo.Labels 标签字段，不传或为空则不过滤。
        /// </summary>
        [JsonProperty("excl")]
        public List<string> ExclusiveFilters { get; set; }

        // ── 我可兑换 ──────────────────────────────────────────────
        /// <summary>1=只看我可兑换，0=不过滤（默认）</summary>
        [JsonProperty("ce")]
        public int CanExchange { get; set; } = 0;

        // ── 分类（支持多个分类ID）────────────────────────────────
        /// <summary>分类ID集合（多选），为空则不过滤</summary>
        [JsonProperty("cids")]
        public List<long> CategoryIDs { get; set; }

        /// <summary>
        /// 最新上架过滤：1=只查近三个月内创建的礼品，0或不传=不过滤
        /// </summary>
        [JsonProperty("isnew")]
        public int IsNew { get; set; } = 0;

    }

    public class GiftInfoDetailRequest : RequestModel,ISearchKey
    {
        [JsonProperty("mid")]
        public long MallID { get; set; }
        [JsonProperty("gid")]
        public long GID { get; set; }
        [JsonProperty("m")]
        public long? UID { get; set; }

        /// <summary>
        /// 折扣价ID
        /// </summary>
        [JsonProperty("did")]
        public string DiscountID { get; set; }
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID},gid:{GID}";
        }
    }

    public class GiftInfoDetailResponse : ResponseModel<GiftInfoDetailModel>
    {

    }

    public class GiftInfoDetailModel : GiftBaseInfoModel
    {
        /// <summary>
        /// 礼品说明
        /// </summary>
        [JsonProperty("ct")]
        public string Content { get; set; }

        /// <summary>
        /// 兑换须知
        /// </summary>
        [JsonProperty("desc")]
        public string Desc { get; set; }

        /// <summary>
        /// 单次最大兑换个数
        /// </summary>
        [JsonProperty("sec")]
        public int SingleExchangeCount { get; set; }

        /// <summary>
        ///参与商场会员卡类型
        /// </summary>
        [JsonProperty("mtl")]
        public List<MallCardTypeModel> MallCardTypeList { get; set; }

        /// <summary>
        /// 付费会员卡级别列表
        /// </summary>
        [JsonProperty("vmtl")]
        public List<MallCardTypeModel> VipMallCardTypeList { get; set; }

        /// <summary>
        /// 电子券领取开始时间
        /// </summary>
        [JsonProperty("etes")]
        public DateTime? ETicketExchangeStartTime { get; set; }

        /// <summary>
        /// 电子券领取结束时间
        /// </summary>
        [JsonProperty("etee")]
        public DateTime? ETicketExchangeEndTime { get; set; }

        /// <summary>
        /// 兑换状态
        /// </summary>
        [JsonProperty("es")]
        public ExchangeStatus ExchangeStatus { get; set; } = ExchangeStatus.Normal;

        /// <summary>
        /// 使用货币
        /// </summary>
        [JsonProperty("cn")]
        public string CoinName { get; set; }



        /// <summary>
        /// 券状态
        /// </summary>
        [JsonProperty("gds")]
        public GiftDetailStatus GiftDetailStatus { get; set; }

        /// <summary>
        /// 高级限购类别(每日，每周，每天)
        /// </summary>
        [JsonProperty("artn")]
        public string AdvancedRestrictionTypeName { get; set; }

        /// <summary>
        /// 是否到货提醒
        /// </summary>
        [JsonProperty("ian")]
        public bool IsArrivalNotice { get; set; } = false;

        #region 2018-04-20 新增
        /// <summary>
        /// 口碑券
        /// </summary>
        public List<KouBeiVoucher> KouBeiVouchers { get; set; }
        #endregion

        #region 2018年7月12日 新增
        /// <summary>
        /// 是否显示领取地点
        /// </summary>
        [JsonProperty("istp")]
        public bool IsShowTakePlace { get; set; }

        /// <summary>
        /// 领取地点
        /// </summary>
        [JsonProperty("tp")]
        public string TakePlace { get; set; }
        /// <summary>
        /// 用户提交订单时确认地址
        /// </summary>
        public bool IsNeedConfirmTakePlace { get; set; }
        #endregion

        #region 礼品快递方式
        /// <summary>
        /// 礼品快递方式
        /// </summary>
        public int ExpressType { get; set; }
        #endregion

        #region 2018-11-06 新增
        /// <summary>
        /// crm礼品补发券 1：不发  0：默认(发券)
        /// </summary>
        public int CRMGiftNoCoupon { get; set; } = 0;

        /// <summary>
        /// 分享内容
        /// </summary>
        public ShareContentModel ShareContent { get; set; }
        #endregion

        #region 付费会员 2018年12月10日
        /// <summary>
        /// 是否需要付费会员
        /// </summary>
        public bool IsNeedVIPCard { get; set; }

        /// <summary>
        /// 用户付费会员名称
        /// </summary>
        public string VipCardName { get; set; }

        /// <summary>
        /// 展示付费会员价
        /// </summary>
        public bool ShowVipTips { get; set; }

        /// <summary>
        /// 用户是否是付费会员
        /// </summary>
        public bool UserIsVipCard { get; set; }
        #endregion

        #region 2019年3月20 新增券相关参数 update 2019年9月27日
        /// <summary>
        /// 券内容描述
        /// </summary>
        [JsonProperty("cpd")]
        public string CouponDesc { get; set; }
        /// <summary>
        ///  券使用时段
        /// </summary>
        [JsonProperty("cppt")]
        public string CouponPartTime { get; set; }
        /// <summary>
        ///  
        /// </summary>
        [JsonProperty("cpud")]
        public string CouponUseDesc { get; set; }
        /// <summary>
        /// 卡券投放ID
        /// </summary>
        public string CardVoucherRealID { get; set; }


        /// <summary>
        /// 投放的券
        /// </summary>
        public List<GiftCouponModel> CouponList { get; set; }
        #endregion

        #region 2018年5月30日 新增
        /// <summary>
        /// 图片列表
        /// </summary>
        public List<string> Photos { get; set; }
        /// <summary>
        /// 头图是否轮播
        /// </summary>
        public bool IsWheelPlanting { get; set; }
        /// <summary>
        /// 轮播频率
        /// </summary>
        public int WheelPlantingRate { get; set; }
        #endregion

        /// <summary>
        /// 单次发放券数量
        /// </summary>
        public int SingleCouponCount { get; set; }

        #region 新用户是否可以购买
        /// <summary>
        /// 新用户是否可以购买
        /// </summary>
        public bool NewPeopleCanBuy { get; set; } = true;
        #endregion

        #region 2020-10-13 详情接口返回备注

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
        #endregion
        /// <summary>
        /// 服务器当前时间
        /// </summary>
        public DateTime CurrentTime { get { return DateTime.Now; } }

        #region 2022年6月26日  添加控制分享
        /// <summary>
        /// 是否可分享
        /// </summary>
        public bool IsShare { get; set; } = true;
        #endregion
        #region 2022年11月3日
        /// <summary>
        /// 库存限制
        /// </summary>
        public LimitStockType LimitStockType { get; set; } = LimitStockType.None;

        private int _limitStockCount;
        /// <summary>
        ///限制剩余库存
        /// </summary>
        public int LimitStockCount
        {
            get
            {
                if (LimitStockType == LimitStockType.None)
                {

                    return StockCount;
                }
                else
                {
                    return StockCount<=0? StockCount:_limitStockCount;
                }
            }
            set
            {
                _limitStockCount = value;
            }
        }
        #endregion

        #region 是否展示倒计时 2023-06-27
        /// <summary>
        /// 是否展示倒计时
        /// </summary>
        public bool IsShowCountdown { get; set; } = false;
        #endregion

        #region 2023年6月5日 过期退和自动退
        /// <summary>
        /// 是否支付退款
        /// </summary>
        public bool IsRefund { get; set; } = false;
        /// <summary>
        /// 退款相关配置
        /// </summary>
        public RefundInfoModel RefundInfo { get; set; }
        #endregion
        #region 防刷  
        /// <summary>
        /// 是否需要验证码
        /// </summary>
        public bool IsCaptcha { get; set; } = false;
        #endregion
        #region 标签 行云【R2024032239311】
        /// <summary>
        /// 标签 
        /// </summary>
        public List<string> Labels { get; set; }
        #endregion
    }

    public class RefundInfoModel {
        /// <summary>
        /// 是否支持退款审核
        /// </summary>
        public bool IsRefundAudit { get; set; } = true;
        /// <summary>
        /// 整单退
        /// </summary>
        public bool IsWholeRefund { get; set; } = true;
        /// <summary>
        /// 随时退
        /// </summary>
        public bool IsAnyTimeRefund { get; set; } = true;
        /// <summary>
        /// 过期自动退
        /// </summary>
        public bool IsExpireAutoRefund { get; set; } = true;

    }

    public class GiftCouponModel : GiftCouponShortModel
    {
        /// <summary>
        /// 投放券类型
        /// </summary>
        [JsonProperty("cpt")]
        public string CouponType { get; set; }

        /// <summary>
        /// 投放券名称
        /// </summary>
        [JsonProperty("cpn")]
        public string CouponName { get; set; }

        /// <summary>
        /// 券有效期
        /// </summary>
        [JsonProperty("cxd")]
        public string CouponExpDate { get; set; }

        /// <summary>
        /// 券内容描述
        /// </summary>
        [JsonProperty("cpd")]
        public string CouponDesc { get; set; }
        /// <summary>
        ///  券使用时段
        /// </summary>
        [JsonProperty("cppt")]
        public string CouponPartTime { get; set; }
        /// <summary>
        ///  
        /// </summary>
        [JsonProperty("cpud")]
        public string CouponUseDesc { get; set; }
    }

    public class GiftCouponShortModel
    {
        /// <summary>
        /// 卡券投放ID
        /// </summary>
        public string CardVoucherRealID { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Count { get; set; } = 1;
    }

    public class ShareContentModel
    {
        /// <summary>
        /// 转发图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 转发标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 转发内容
        /// </summary>
        public string Content { get; set; }
    }

    public class KouBeiVoucher
    {
        /// <summary>
        /// 猫酷营销活动主键ID
        /// </summary>
        public long ActivityID { get; set; }
        /// <summary>
        /// 券副标题
        /// </summary>
        public string SubTitle { get; set; }
        /// <summary>
        ///  券名称（标题）
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 券有效期描述
        /// </summary>
        public string ValidateTimeDesc { get; set; }

        /// <summary>
        /// 猫酷券ID
        /// </summary>
        public long VoucherID { get; set; }

        /// <summary>
        /// 券类型 1:兑换券 2：代金券 3：减至券  4：折扣券 5：红包
        /// </summary>
        public int VoucherType { get; set; }
    }


    public class GiftBaseInfoModel
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [JsonProperty("id")]
        public long ID { get; set; }

        /// <summary>
        /// 礼品名称
        /// </summary>
        [JsonProperty("n")]
        public string Name { get; set; }


        /// <summary>
        /// 礼品图片
        /// </summary>
        [JsonProperty("p")]
        public string Photo { get; set; }

        /// <summary>
        /// 所需积分
        /// </summary>
        [JsonProperty("b")]
        public double Bonus { get; set; }

        /// <summary>
        /// 当前 库存数量
        /// </summary>
        [JsonProperty("sc")]
        public int StockCount { get; set; }

        /// <summary>
        /// 已兑换数
        /// </summary>
        [JsonProperty("ec")]
        public int ExchangedCount { get; set; }

        /// <summary>
        /// 已领取数
        /// </summary>
        [JsonProperty("rc")]
        public int ReceivedCount { get; set; }

        /// <summary>
        /// 限购数量
        /// </summary>
        [JsonProperty("mcc")]
        public int MaxChangeCount { get; set; }

        /// <summary>
        /// 是否有缩略图
        /// </summary>
        [JsonProperty("iht")]
        public bool IsHaveThumbnail { get; set; }

        /// <summary>
        /// 缩略图
        /// </summary>
        [JsonProperty("tn")]
        public string Thumbnail { get; set; }


        #region 开放平台新增

        /// <summary>
        /// 排序权重
        /// </summary>
        public int OrderRank { get; set; }

        /// <summary>
        /// 所属分类
        /// </summary>
        public long GiftCategoryID { get; set; }

        /// <summary>
        /// 货币分类
        /// </summary>
        public CurrencyType CurrencyType { get; set; } = CurrencyType.Bonus;

        private double currencyValue;
        /// <summary>
        /// 货币值
        /// </summary>
        public double CurrencyValue
        {
            get { return currencyValue; }
            set { currencyValue = Bonus; }
        }

        /// <summary>
        /// 上线时间
        /// </summary>
        public DateTime OnlineTime { get; set; }

        /// <summary>
        /// 下线时间
        /// </summary>
        public DateTime OfflineTime { get; set; }

        /// <summary>
        /// 是否仅限会员购买
        /// </summary>
        public bool? IsNeedCard { get; set; } = false;

        /// <summary>
        /// 客服台价格
        /// </summary>
        public double MPPrice { get; set; }

        /// <summary>
        /// 是否启用高级限购设置
        /// </summary>
        public bool IsAdvancedRestriction { get; set; }

        /// <summary>
        /// 高级限购设置
        /// </summary>
        public AdvancedRestriction AdvancedRestriction { get; set; }

        /// <summary>
        ///参与商场会员卡类型
        /// </summary>
        public List<MallCardTypeModel> MallCardTypeList { get; set; }
        #endregion

        /// <summary>
        /// 市场价
        /// </summary>
        public double? MarketPrice { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public int PayType { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public double PayMoney { get; set; }

        /// <summary>
        ///  券类型 1:口碑券
        /// </summary>
        public int? CouponType { get; set; }

        /// <summary>
        /// 是否显示已售出库存
        /// </summary>
        public bool IsNotShowSellStock { get; set; }

        /// <summary>
        /// 兑换开始时间
        /// </summary>
        public DateTime? ExchangeStartTime { get; set; }

        /// <summary>
        /// 兑换结束时间  
        /// </summary>
        public DateTime? ExchangeEndTime { get; set; }

        #region 2019年9月24日 新增会员优惠价
        /// <summary>
        /// 是否开启会员优惠价
        /// </summary>
        [JsonIgnore]
        public bool IsOpenDiscount { get; set; } = false;

        /// <summary>
        /// 会员优惠价
        /// </summary>
        public List<DiscountPriceDetailModel> DiscountPrices { get; set; }

        /// <summary>
        /// 是否可以兑换
        /// </summary>
        public bool CanExchange { get; set; } = true;

        /// <summary>
        /// 会员折扣价格
        /// </summary>
        public DiscountPriceModel DiscountPrice { get; set; }
        #endregion
    }

    public class GiftInfoModel
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [JsonProperty("id")]
        public long ID { get; set; }

        /// <summary>
        /// 礼品名称
        /// </summary>
        [JsonProperty("n")]
        public string Name { get; set; }


        /// <summary>
        /// 礼品图片
        /// </summary>
        [JsonProperty("p")]
        public string Photo { get; set; }

        /// <summary>
        /// 所需积分
        /// </summary>
        [JsonProperty("b")]
        public double Bonus { get; set; }

        /// <summary>
        /// 当前 库存数量
        /// </summary>
        [JsonProperty("sc")]
        public int StockCount { get; set; }

        /// <summary>
        /// 已兑换数
        /// </summary>
        [JsonProperty("ec")]
        public int ExchangedCount { get; set; }

        /// <summary>
        /// 已领取数
        /// </summary>
        [JsonProperty("rc")]
        public int ReceivedCount { get; set; }

        /// <summary>
        /// 限购数量
        /// </summary>
        [JsonProperty("mcc")]
        public int MaxChangeCount { get; set; }

        /// <summary>
        /// 是否有缩略图
        /// </summary>
        [JsonProperty("iht")]
        public bool IsHaveThumbnail { get; set; }

        /// <summary>
        /// 缩略图
        /// </summary>
        [JsonProperty("tn")]
        public string Thumbnail { get; set; }


        #region 开放平台新增

        /// <summary>
        /// 排序权重
        /// </summary>
        public int OrderRank { get; set; }

        /// <summary>
        /// 所属分类
        /// </summary>
        public long GiftCategoryID { get; set; }

        /// <summary>
        /// 货币分类
        /// </summary>
        public CurrencyType CurrencyType { get; set; } = CurrencyType.Bonus;

        private double currencyValue;
        /// <summary>
        /// 货币值
        /// </summary>
        public double CurrencyValue
        {
            get { return currencyValue; }
            set { currencyValue = Bonus; }
        }

        /// <summary>
        /// 上线时间
        /// </summary>
        public DateTime OnlineTime { get; set; }

        /// <summary>
        /// 下线时间
        /// </summary>
        public DateTime OfflineTime { get; set; }

        /// <summary>
        /// 是否仅限会员购买
        /// </summary>
        public bool? IsNeedCard { get; set; } = false;

        /// <summary>
        /// 客服台价格
        /// </summary>
        public double MPPrice { get; set; }

        /// <summary>
        /// 兑换并核销
        /// </summary>
        public bool IsMPGiftUseNow { get; set; } = false;

        /// <summary>
        /// 是否启用高级限购设置
        /// </summary>
        public bool IsAdvancedRestriction { get; set; }

        /// <summary>
        /// 高级限购设置
        /// </summary>
        public AdvancedRestriction AdvancedRestriction { get; set; }

        /// <summary>
        ///参与商场会员卡类型
        /// </summary>
        public List<MallCardTypeModel> MallCardTypeList { get; set; }
        #endregion

        /// <summary>
        /// 市场价
        /// </summary>
        public double? MarketPrice { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public int PayType { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public double PayMoney { get; set; }

        /// <summary>
        ///  券类型 1:口碑券
        /// </summary>
        public int? CouponType { get; set; }

        /// <summary>
        /// 是否显示已售出库存
        /// </summary>
        public bool IsNotShowSellStock { get; set; }

        /// <summary>
        /// 兑换开始时间
        /// </summary>
        public DateTime? ExchangeStartTime { get; set; }

        /// <summary>
        /// 兑换结束时间  
        /// </summary>
        public DateTime? ExchangeEndTime { get; set; }

        #region 2019年9月24日 新增会员优惠价
        /// <summary>
        /// 是否开启会员优惠价
        /// </summary>
        public bool IsOpenDiscount { get; set; } = false;

        /// <summary>
        /// 会员优惠价
        /// </summary>
        [JsonIgnore]
        public List<DiscountPriceModel> DiscountPrices { get; set; }

        /// <summary>
        /// 所需积分
        /// </summary>
        public double DiscountBonus
        {
            get
            {
                if (IsOpenDiscount && DiscountPrices != null)
                {
                    var min = DiscountPrices.OrderBy(e => e.Bonus).ThenBy(e => e.Price).FirstOrDefault();
                    if (min != null)
                    {
                        DiscountPayMoney = min.Price;
                        return min.Bonus;
                    }
                }
                else
                {
                    DiscountPayMoney = PayMoney;
                }
                return Bonus;
            }
        }

        /// <summary>
        /// 支付金额
        /// </summary>
        public double DiscountPayMoney { get; set; } = 0;

        /// <summary>
        /// 是否付费会员优惠价
        /// </summary>
        public bool IsVipPrice
        {
            get
            {
                if (IsNeedCard.HasValue && IsNeedCard.Value)
                {
                    return MallCardTypeList.All(e => e.IsVipCard);
                }
                return false;
            }
        }
        #endregion

        #region 2020年12月3日 新增即将开始  禅道：7633
        /// <summary>
        /// 服务器当前时间
        /// </summary>
        public DateTime CurrentTime { get { return DateTime.Now; } }
        /// <summary>
        /// 是否即将开始
        /// </summary>
        public bool IsAboutBegin { get { return ExchangeStartTime != null && ExchangeStartTime.Value > CurrentTime; } }
        #endregion
        #region 2020年12月3日 新增备注  禅道：7635
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
        #endregion
        #region 2022年10月09日 添加状态
        /// <summary>
        ///状态
        /// </summary>
        public GiftStatus Status { get; set; }
        #endregion
        #region 2022年11月3日
        /// <summary>
        /// 库存限制
        /// </summary>
        public LimitStockType LimitStockType { get; set; } = LimitStockType.None;

        private int _limitStockCount;
        /// <summary>
        ///限制剩余库存
        /// </summary>
        public int LimitStockCount
        {
            get
            {
                if (LimitStockType == LimitStockType.None)
                {

                    return StockCount;
                }
                else
                {
                    return StockCount<=0? StockCount:_limitStockCount;
                }
            }
            set
            {
                _limitStockCount = value;
            }
        }
        #endregion

        #region 是否展示倒计时 2023-06-27
        /// <summary>
        /// 是否展示倒计时
        /// </summary>
        public bool IsShowCountdown { get; set; } = false;
        #endregion

        #region 标签 行云【R2024032239311】
        /// <summary>
        /// 标签 
        /// </summary>
        public List<string> Labels { get; set; }
        #endregion
        /// <summary>
        /// 当日已兑数量
        /// </summary>
        public int ExchangedCountByDay { get; set; }
    }


    public class GiftDiscountPriceResponse : ResponseModel<List<DiscountPriceDetailModel>>
    {
        /// <summary>
        /// 用户付费会员ID
        /// </summary>
        public long UserVipCardID { get; set; }

        /// <summary>
        /// 用户卡级ID
        /// </summary>
        public long UserCardID { get; set; }

        [IgnoreDataMember]
        public bool NewPeopleCanBuy { get; set; } = true;
    }

    public class DiscountPriceDetailModel : DiscountPriceModel
    {
        /// <summary>
        /// 是否开通
        /// </summary>
        public bool IsOpen { get; set; }
    }

    public class DiscountPriceModel : MallCardTypeModel
    {
        /// <summary>
        /// 等级优惠ID
        /// </summary>
        public string DiscountID { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        public double Price { get; set; }
    }

    public class MallCardTypeModel
    {
        /// <summary>
        ///卡样类别
        /// </summary>
        public long ID;

        /// <summary>
        ///卡样类别
        /// </summary>
        public string Name;

        /// <summary>
        /// 是否付费会员
        /// </summary>
        public bool IsVipCard { get; set; } = false;
    }


    public class FocusPhotoModelRequest : RequestModel,ISearchKey
    {
        [JsonProperty("mid")]
        public long MallID { get; set; }
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }

    [DataContract]
    public class FocusPhotoModelResponse : ResponseModel<List<FocusPhotoModel>>
    {
        [DataMember(Name = "c")]
        public long Count { get; set; }

        /// <summary>
        /// 是否定制
        /// </summary>
        [DataMember]
        public bool IsCustom { get; set; } = false;
    }

    public class FocusPhotoModel
    {
        public long ID { get; set; }

        /// <summary>
        /// 推荐位图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 推荐位URL
        /// </summary>
        public string Url { get; set; }
    }


    public class ExchangeRequest : RequestModel,ISearchKey
    {
        [JsonProperty("blackBox")]
        public string BlackBox { get; set; }
        [JsonProperty("behaviorToken")]
        public string BehaviorToken { get; set; }
        [JsonProperty("riskEventId")]
        public string RiskEventID { get; set; }
        [JsonProperty("verifySlideTokenCRequest")]
        public VerifySlideTokenCRequest VerifySlideTokenCRequest { get; set; }

        [JsonProperty("mid")]
        public long MallID { get; set; }
        [JsonProperty("gid")]
        public long GID { get; set; }
        [JsonProperty("m")]
        public long UID { get; set; }
        [JsonProperty("c")]
        public int Count { get; set; }
        [JsonProperty("s")]
        public DataSource DataSource { get; set; } = DataSource.Web;
        [JsonProperty("pwd")]
        public string Password { get; set; }
        [JsonProperty("ip")]
        public string IP { get; set; }
        [JsonProperty("imei")]
        public string IMEI { get; set; }
        [JsonProperty("egs")]
        public ExchangeSource ExchangeSource = ExchangeSource.UserClient;

        /// <summary>
        ///  支付成功,回掉地址
        /// </summary>
        [JsonProperty("cbu")]
        public string CallbackUrl { get; set; }

        /// <summary>
        /// 快递信息
        /// </summary>
        [JsonProperty("exp")]
        public ExpressModel Express { get; set; }

        #region 等级优惠
        /// <summary>
        /// 等级优惠ID
        /// </summary>
        [JsonProperty("did")]
        public string DiscountID { get; set; }


        #endregion

        #region 客服台兑换
        /// <summary>
        /// 操作人ID
        /// </summary>
        public long? OperatorId { get; set; }
        /// <summary>
        /// 操作人
        /// </summary>
        public string Operator { get; set; }
        #endregion
        /// <summary>
        /// 小程序授权ID
        /// </summary>
        public string  AuthApplyId { get; set; }
        /// <summary>
        /// 优惠核心选择的权益
        /// </summary>
        public List<RightsModel> RightsList { get; set; }

        /// <summary>
        /// 验证码关键字
        /// </summary>
        public string CaptchaKeyword { get; set; }
        /// <summary>
        /// 验证码
        /// </summary>
        public string CaptchaVCode { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }
        /// <summary>
        /// 是否拆单
        /// </summary>
        public bool IsSplitOrder { get; set; } = false;
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"{MallID}-{GID}";
        }
    }
    /// <summary>
    ///  优惠细项
    /// </summary>
    public class RightsModel
    {
        /// <summary>
        /// 订单记录字段
        /// </summary>
        public string OrderRecord { get; set; }
        /// <summary>
        /// 优惠项编号 非必填 该规则下具体优惠项唯一id，核销时使用
        /// </summary>
        public string RightsID { get; set; }
        /// <summary>
        ///   优惠项名称 必填 优惠项名称如（300积分抵扣xx元）； 缴费、快照页、详情页 优惠名称（如：商场补贴）；
        /// </summary>
        public string RightsName { get; set; }
        /// <summary>
        /// 优惠类型 必填 金额、时长 0=金额，1=时长 (影院：2=兑换券)
        /// </summary>
        public int RightsType { get; set; }
        /// <summary>
        ///     优惠金额 必填 金额时长至少二选一 金额单位分
        /// </summary>
        public int Amount { get; set; }
        /// <summary>
        ///  优惠时长 必填 金额时长至少二选一 时长单位分钟
        /// </summary>
        public int Minutes { get; set; }
    }
    public class ExpressModel
    {
        /// <summary>
        /// 收件人
        /// </summary>
        public string ShippingName { get; set; }

        /// <summary>
        /// 收件人手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 省市区
        /// </summary>
        public string ProvincialAreas { get; set; }

        /// <summary>
        /// 收货地址
        /// </summary>
        public string Address { get; set; }
    }

    [DataContract]
    public class ExchangeResponse : ResponseModel
    {
        [DataMember(Name = "riskEventId", EmitDefaultValue = false)]
        public string RiskEventID { get; set; }
        [DataMember(Name = "riskDisposalType", EmitDefaultValue = false)]
        public string RiskDisposalType { get; set; }
        [DataMember(Name = "riskVerifyResult", EmitDefaultValue = false)]
        public string RiskVerifyResult { get; set; }

        [DataMember(Name = "cids")]
        public List<long> CIDS { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        [DataMember(Name = "oid")]
        public long? OrderID { get; set; }

        /// <summary>
        /// 支付单ID
        /// </summary>
        [DataMember(Name = "pid")]
        public string PayOrderID { get; set; }
        /// <summary>
        /// 订单号
        /// </summary>
        [DataMember(Name = "OrderNo")]
        public string OrderNo { get; set; }
    }

    #region 礼品兑换记录
    public class ExchangeRecordListRequest : RequestModel,ISearchKey
    {
        [JsonProperty("mid")]
        public long MallID { get; set; }
        [JsonProperty("m")]
        public long? UID { get; set; }
        [JsonProperty("pi")]
        public int PageIndex { get; set; } = 1;
        [JsonProperty("ps")]
        public int PageSize { get; set; } = 10;
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }


    [DataContract]
    public class ExchangeRecordListResponse : ResponseModel<List<ExchangeRecordModel>>
    {
        [DataMember(Name = "c")]
        public long Count { get; set; }
    }

    public class ExchangeRecordModel
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 礼品名称
        /// </summary>
        public string GiftName { get; set; }

        /// <summary>
        /// 消耗积分
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 兑换时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///兑换状态 1:成功 -1：失败  2：库存退还
        /// </summary>
        public OrderRecordStatus Status { get; set; }

        /// <summary>
        /// 礼品兑换单单据号
        /// </summary>
        public string OrderNo { get; set; }
    }


    public class ExchangeRecordDetailRequest : RequestModel
    {
        [JsonProperty("mid")]
        public long MallID { get; set; }
        [JsonProperty("m")]
        public long? UID { get; set; }
        [JsonProperty("rid")]
        public long RID { get; set; }
    }

    public class ExchangeRecordDetailResponse : ResponseModel<ExchangeRecordModel>
    {

    }
    #endregion


    #region 礼品订单
    public class GiftOrderListRequest : RequestModel,ISearchKey
    {
        [JsonProperty("mid")]
        public long MallID { get; set; }
        [JsonProperty("m")]
        public long? UID { get; set; }

        [JsonProperty("pi")]
        public int PageIndex { get; set; } = 1;
        [JsonProperty("ps")]
        public int PageSize { get; set; } = 10;

        /// <summary>
        /// 礼品分类(多个分类)
        /// </summary>
        [JsonProperty("cids")]
        public List<long> GiftCategoryIDs { get; set; }

        /// 礼品分类(单个分类)
        /// </summary>
        [JsonProperty("cid")]
        public long? GiftCategoryID { get; set; }

        /// <summary>
        /// 兑换状态
        /// 空:全部
        /// 2:待支付
        /// 1:兑换成功
        /// 12:兑换失败
        /// 22:退款
        /// </summary>
        [JsonProperty("st")]
        public int? Status { get; set; }
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }

    public class MallGiftOrderListRequest : RequestModel,ISearchKey
    {
        public long MallID { get; set; }
        public long? UID { get; set; }
        public string GiftName { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>
        /// 兑换状态
        /// </summary>
        [JsonProperty("st")]
        public int? Status { get; set; }
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }


    [DataContract]
    public class GiftOrderListResponse : ResponseModel<List<BaseGiftOrderModel>>
    {
        [DataMember(Name = "c")]
        public long Count { get; set; }
    }

    public class BaseGiftOrderModel {
        /// <summary>
        /// 自增ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 交易订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 购买礼品数量
        /// </summary>
        public int RealCount { get; set; }

        /// <summary>
        /// 支付费用
        /// </summary>
        public double RealFee { get; set; }

        /// <summary>
        /// 兑换时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 礼品ID
        /// </summary>
        public long GiftID { get; set; }

        /// <summary>
        /// 礼品名称
        /// </summary>
        public string GiftName { get; set; }

        /// <summary>
        /// 礼品编号
        /// </summary>
        public string GiftNo { get; set; }

        /// <summary>
        /// 兑换货币分类(当前只有积分)
        /// </summary>
        public CurrencyType CurrencyType { get; set; }

        /// <summary>
        /// 兑换状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 扣减积分状态
        /// </summary>
        public int ReduceFeeStatus { get; set; }


        /// <summary>
        /// 支付状态
        /// </summary>
        public int PayStatus { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public int GiftPayType { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public double PayMoney { get; set; }

        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderId { get; set; }


        /// <summary>
        /// 
        /// </summary>
        public int SendCouponStatus { get; set; }

        /// <summary>
        /// 倒计时
        /// </summary>
        public int CountdownSeconds
        {
            get
            {
                return 20 * 60 - (int)DateTime.Now.Subtract(this.CreateTime).TotalSeconds;
            }
        }

        /// <summary>
        /// 礼品图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 礼品缩略图
        /// </summary>
        public string Thumbnail { get; set; }

        /// <summary>
        /// 券类型
        /// </summary>
        public int CouponType { get; set; } = 0;


        #region 2018年7月12日 新增
        /// <summary>
        /// 是否显示领取地点
        /// </summary>
        public bool IsShowTakePlace { get; set; }

        /// <summary>
        /// 领取地点
        /// </summary>
        public string TakePlace { get; set; }
        #endregion

        #region 2018年7月18日 新增
        public List<CouponModel> CouponList { get; set; }
        #endregion
        /// <summary>
        /// 服务器时间
        /// </summary>
        public DateTime ServiceTime
        {
            get
            {
                return DateTime.Now;
            }
        }

        /// <summary>
        /// 是否付费会员
        /// </summary>
        public bool IsVipCard { get; set; } = false;


        /// <summary>
        /// 会员折扣价格
        /// </summary>
        public DiscountPriceModel Discount { get; set; }

        /// <summary>
        /// 礼品券列表
        /// </summary>
        public List<GiftCouponShortModel> GiftCoupons { get; set; }

        #region 退款信息
        /// <summary>
        /// 退还数量
        /// </summary>
        public int RefundCount { get; set; }

        /// <summary>
        /// 退还金额
        /// </summary>
        public double RefundAmount { get; set; }

        /// <summary>
        /// 退还积分
        /// </summary>
        public double RefundBonus { get; set; }
        #endregion

        /// <summary>
        /// 礼品备注
        /// </summary>
        public string GiftRemark { get; set; }
        #region 优惠核心（价格）
        /// <summary>
        /// 总金额
        /// </summary>
        public double AllMoney { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public double DiscountMoney { get; set; }
        #endregion

        #region 2023年6月5日 过期退和自动退
        /// <summary>
        /// 是否支持随意退
        /// </summary>
        public bool IsRefund { get; set; } = false;
        /// <summary>
        /// 是否需要审核
        /// </summary>
        public bool IsRefundAudit { get; set; } = false;
        /// <summary>
        /// 整单退
        /// </summary>
        public bool IsWholeRefund { get; set; } = false;
        /// <summary>
        /// 随时退
        /// </summary>
        public bool IsAnyTimeRefund { get; set; } = false;
        /// <summary>
        /// 是否有退款
        /// </summary>
        public bool IsHasRefund { get; set; } = false;
        /// <summary>
        /// 退款状态
        /// </summary>
        public RefundOrderStatus RefundStatus { get; set; }
        /// <summary>
        /// 退款单详情
        /// </summary>
        public List<RefundOrderListModel> RefundOrderInfo { get; set; }
        #endregion
        /// <summary>
        /// 单价(金额)
        /// </summary>
        //  public double UnitPrice { get set; }

        private double _unitPrice;
        /// <summary>
        /// 单价(价格)
        /// </summary>
        public double UnitPrice
        {
            get
            {
                if (Discount != null)
                {
                    return Discount.Price;
                }
                return _unitPrice;
            }
            set { _unitPrice = value; }
        }
        /// <summary>
        /// 单价(积分)
        /// </summary>
        [JsonIgnore]
        public double Price { get; set; }
        /// <summary>
        /// 单价(积分)
        /// </summary>
        public double UnitBonus
        {
            get
            {
                if (Discount != null)
                {
                    return Discount.Bonus;
                }
                return Price;
            }
        }

        public List<string> BusinessIDList { get; set; }

        /// <summary>
        /// 可退数量
        /// </summary>
        public int RefundableCount { get; set; }
        #region 兑换方式

        private string _exchangeMethod;
        public string ExchangeMethod { get { return string.IsNullOrEmpty(_exchangeMethod) ? (ExpressType == Mc.Gift.Enum.ExpressType.Express.GetValue() ? "快递" : "到店兑换") : _exchangeMethod; } set { _exchangeMethod = value; } }
        #endregion
        public int ExpressType { get; set; }
    }
    public class GiftOrderModel :BaseGiftOrderModel
    {

        #region 2018年8月23日新增

        /// <summary>
        /// 发货状态
        /// </summary>
        public int ShipStatus { get; set; }

        /// <summary>
        /// 快递单号
        /// </summary>
        public string TrackingNumber { get; set; }

        /// <summary>
        /// 收件人
        /// </summary>
        public string ShippingName { get; set; }

        /// <summary>
        /// 收件人手机号
        /// </summary>
        public string ShippingMobile { get; set; }

        /// <summary>
        /// 省市区
        /// </summary>
        public string ProvincialAreas { get; set; }

        /// <summary>
        /// 收货地址
        /// </summary>
        public string ShippingAddress { get; set; }

        /// <summary>
        /// 快递公司
        /// </summary>
        public string ExpressCompany { get; set; }
        #endregion
    }

    [DataContract]
    public class MallGiftOrderListResponse : ResponseModel<List<MallGiftOrderModel>>
    {
        [DataMember(Name = "c")]
        public long Count { get; set; }
    }

    public class MallGiftOrderModel
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 用户卡id
        /// </summary>
        public string CardID { get; set; }

        /// <summary>
        /// 买家卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 买家手机(会员卡)
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 买家姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 会员卡等级(等级名称)
        /// </summary>
        public string CardGrade { get; set; }

        /// <summary>
        /// 交易订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 购买礼品数量
        /// </summary>
        public int RealCount { get; set; }

        /// <summary>
        /// 支付费用
        /// </summary>
        public double RealFee { get; set; }

        /// <summary>
        /// 兑换时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 礼品ID
        /// </summary>
        public long GiftID { get; set; }

        /// <summary>
        /// 礼品名称
        /// </summary>
        public string GiftName { get; set; }

        /// <summary>
        /// 礼品编号
        /// </summary>
        public string GiftNo { get; set; }

        /// <summary>
        /// 礼品分类
        /// </summary>
        public GiftType GiftType { get; set; }

        /// <summary>
        /// 兑换货币分类(当前只有积分)
        /// </summary>
        public CurrencyType CurrencyType { get; set; }

        /// <summary>
        /// 兑换状态
        /// </summary>
        public OrderStatus Status { get; set; }

        /// <summary>
        /// 扣减积分状态
        /// </summary>
        public ReduceFeeStatus ReduceFeeStatus { get; set; }


        /// <summary>
        /// 支付状态
        /// </summary>
        public OrderPayStatus PayStatus { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public GiftPayType GiftPayType { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public double PayMoney { get; set; }

        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderId { get; set; }


        /// <summary>
        /// 发券状态
        /// </summary>
        public SendCouponStatus SendCouponStatus { get; set; }


        /// <summary>
        /// 礼品图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 礼品缩略图
        /// </summary>
        public string Thumbnail { get; set; }

        /// <summary>
        /// 券类型
        /// </summary>
        public int CouponType { get; set; } = 0;


        //public List<CouponModel> CouponList { get; set; }
        /// <summary>
        /// 是否付费会员
        /// </summary>
        public bool IsVipCard { get; set; } = false;
    }

    public class CouponModel
    {
        /// <summary>
        /// 券ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 券状态
        /// </summary>
        public int CouponStatus { get; set; }

        /// <summary>
        /// 券码地址
        /// </summary>
        public string CodeUrl { get; set; }
    }


    public class GiftOrderDetailRequest : RequestModel,ISearchKey
    {
        [JsonProperty("mid")]
        public long MallID { get; set; }
        [JsonProperty("m")]
        public long? UID { get; set; }
        [JsonProperty("id")]
        public long ID { get; set; }

        [JsonProperty("ito")]
        public bool IsTimeout { get; set; } = false;
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }

    [DataContract]
    public class GiftOrderDetailResponse : ResponseModel<GiftOrderModel>
    {
        /// <summary>
        /// 是否定制
        /// </summary>
        [DataMember]
        public bool IsCustom { get; set; } = false;
    }
    #endregion


    public class CommonModelRequest : RequestModel
    {
        [JsonProperty("mid")]
        public long MallID { get; set; }
    }

    [DataContract]
    public class GiftInfoListByGiftInfoIdLstRequest : RequestModel
    {
        [JsonProperty("mid")]
        public long MallID { get; set; }
        [JsonProperty("giftinfoidlst")]
        public List<long> GiftInfoIdLst { get; set; }
    }
    [DataContract]
    public class GiftInfoListByGiftInfoIdLstResponse : ResponseModel<List<GiftInfoModel>>
    {
      
    }

    /// <summary>
    /// 根据mallid查询
    /// </summary>
    public class BaseMallIDRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }
}