using Newtonsoft.Json;
using System.Collections.Generic;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request
{
    /// <summary>
    /// 抖音小程序商品新增与编辑
    /// </summary>
    public class TTProductSaveRequest
    {
        public TTProductSaveRequest()
        {
            Product = new DYProductModel();
            Sku = new SkuStruct();
        }

        /// <summary>
        /// 商品
        /// </summary>
        [JsonProperty("product")]
        public DYProductModel Product { get; set; }

        /// <summary>
        ///sku数据
        /// </summary>
        [JsonProperty("sku")]
        public SkuStruct Sku { get; set; }

        /// <summary>
        /// 商家ID
        /// </summary>
        [JsonProperty("account_id")]
        public string AccountId { get; set; }

    }

    public class UseDateStruct
    {

        /// <summary>
        /// 1指定日期 2指定天数；
        /// </summary>
        [JsonProperty("use_date_type")]
        public int UseDateType { get; set; }

        /// <summary>
        /// 购买后X天有效，use_date_type=2时有效
        /// </summary>
        [JsonProperty("day_duration")]
        public int DayDuration { get; set; }

        /// <summary>
        ///  yyyy-MM-dd  开始日期，use_date_type=1时有效
        /// </summary>
        [JsonProperty("use_start_date")]
        public string UseStartDate { get; set; }

        /// <summary>
        ///  yyyy-MM-dd   结束日期，use_date_type=1时有效
        /// </summary>
        [JsonProperty("use_end_date")]
        public string UseEndDate { get; set; }

        public UseDateStruct()
        {
        }

        public UseDateStruct(int useDateType, int dayDuration, string useStartDate, string useEndDate)
        {
            UseDateType = useDateType;
            DayDuration = dayDuration;
            UseStartDate = useStartDate;
            UseEndDate = useEndDate;
        }
    }

    /// <summary>
    /// 用户可使用时间
    /// </summary>
    public class TimePeriodStruct {


        /// <summary>
        /// 开始时间 00:00:00
        /// </summary>
        [JsonProperty("use_start_time")]
        public string UseStartTime { get; set; }

        /// <summary>
        /// 结束时间 00:00:00
        /// </summary>
        [JsonProperty("use_end_time")]
        public string UseEndTime { get; set; }


        /// <summary>
        /// 是否跨天
        /// </summary>
        [JsonProperty("end_time_is_next_day")]
        public bool EndTimeIsNextDay { get; set; }

        public TimePeriodStruct()
        {
        }

        public TimePeriodStruct(string useStartTime, string useEndTime, bool endTimeIsNextDay=false)
        {
            UseStartTime = useStartTime;
            UseEndTime = useEndTime;
            EndTimeIsNextDay = endTimeIsNextDay;
        }
    }

    public class LimitRuleModel
    {
        /// <summary>
        /// 是否限购
        /// </summary>
        [JsonProperty("is_limit")]
        public bool IsLimit { get; set; }
        /// <summary>
        /// 是否限购
        /// </summary>
        [JsonProperty("total_buy_num")]
        public int TotalBuyNum { get; set; }
    }

    /// <summary>
    /// 抖音商品SPU信息
    /// </summary>
    public class DYProductModel
    {
        public DYProductModel()
        {
            Telephone = new List<string>();
            Pois = new List<PoiStruct>();
            AttrKeyValueMap = new Dictionary<string, string>();
            ProductExt = new ProductExtStruct();
            ProductType = 1;//默认团购套餐
            BizLine = 5;// 小程序
        }


        /// <summary>
        /// 商品Id，创建时不必填写，更新时如有out_id可不填写
        /// </summary>
        [JsonProperty(PropertyName = "product_id")]
        public string ProductId { get; set; }

        /// <summary>
        /// 外部商品id
        /// </summary>
        [JsonProperty(PropertyName = "out_id")]
        public string OutId { get; set; }

        /// <summary>
        /// 商品名
        /// </summary>
        [JsonProperty(PropertyName = "product_name")]
        public string ProductName { get; set; }

        /// <summary>
        /// 品类全名，保存时不必填写
        /// </summary>
        [JsonProperty("category_full_name")]
        public string CategoryFullName { get; set; }

        /// <summary>
        /// 三级品类id
        /// 一级类目：购物5000000、二级类目：综合商场5002000、三级类目：综合商场5002001
        /// </summary>
        [JsonProperty("category_id")]
        public int CategoryId { get; set; }

        /// <summary>
        /// 商品类型：1 : 团购套餐 3 : 预售券 4 : 日历房 5 : 门票 7 : 旅行跟拍 8 : 一日游 11 : 代金券 12:酒旅新预售 15：次卡   (更新时不可修改) 
        /// </summary>
        [JsonProperty("product_type")]
        public int ProductType { get; set; }

        /// <summary>
        /// "商品二级类型(仅小程序酒旅填写)：1201（旅行社预售）  (ps：需product_type=12) (更新时不可修改)"
        /// </summary>
        [JsonProperty("product_sub_type")]
        public int ProductSubType { get; set; }

        /// <summary>
        /// 业务线 1-闭环自研开发者  5-小程序 (更新时不可修改) 
        /// </summary>
        [JsonProperty("biz_line")]
        public int BizLine { get; set; }

        /// <summary>
        /// 商家名(暂时无用)
        /// </summary>
        [JsonProperty(PropertyName = "account_name")]
        public string AccountName { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        [JsonProperty("telephone")]
        public List<string> Telephone { get; set; }

        /// <summary>
        /// 售卖开始时间(团购商品必填）
        /// </summary>
        [JsonProperty("sold_start_time")]
        public long SoldStartTime { get; set; }

        /// <summary>
        /// 售卖结束时间(团购商品必填）(到期自动下架)
        /// </summary>
        [JsonProperty("sold_end_time")]
        public long SoldEndTime { get; set; }

        /// <summary>
        /// 第三方跳转链接，小程序商品必填  OutUrlModel json
        /// </summary>
        [JsonProperty("out_url")]
        public string OutUrl { get; set; }

        /// <summary>
        /// 店铺列表
        /// </summary>
        [JsonProperty("pois")]
        public List<PoiStruct> Pois { get; set; }

        /// <summary>
        /// 商品属性KV，填写时查询“查询商品模板”接口，map的value中数据最后要转成String！
        /// </summary>
        [JsonProperty("attr_key_value_map")]
        public Dictionary<string, string> AttrKeyValueMap { get; set; }

        /// <summary>
        /// 商品额外信息
        /// </summary>
        [JsonProperty("product_ext")]
        public ProductExtStruct ProductExt { get; set; }


    }

    /// <summary>
    /// 店铺列表
    /// </summary>
    public class PoiStruct
    {
        /// <summary>
        /// poiID，技术服务商保存商品填写该字段(在来客的门店管理列表中)
        /// </summary>
        [JsonProperty("poi_id")]
        public string PoiID { get; set; }

        /// <summary>
        /// 接入方店铺id， 代运营服务商保存商品选择poi_id或者supplier_ext_id其中一个字段填写
        /// </summary>
        [JsonProperty("supplier_ext_id")]
        public string SupplierExtId { get; set; }
    }

    /// <summary>
    /// 商品额外信息
    /// </summary>
    public class ProductExtStruct
    {
        public ProductExtStruct()
        {
            //审核成功后自动上架
            AutoOnline = true;
        }


        /// <summary>
        /// "true / null - 审核通过自动上架 false - 审核通过不自动上架"
        /// </summary>
        [JsonProperty("auto_online")]
        public bool AutoOnline { get; set; }

        /// <summary>
        /// 测试商品信息
        /// </summary>
        [JsonProperty("test_extra")]
        public TestExtraModel TestExtra { get; set; }

    }


    public class ImageModel
    {
        /// <summary>
        /// 图片地址
        /// </summary>
        [JsonProperty("url")]
        public string Url { get; set; }
    }

    public class TestExtraModel
    {

        /// <summary>
        /// 商品可见的用户UID列表
        /// </summary>
        [JsonProperty("uids")]
        public List<string> Uids { get; set; }

        /// <summary>
        /// 是否为测试商品
        /// </summary>
        [JsonProperty("test_flag")]
        public bool TestFlag { get; set; }
    }

    /// <summary>
    /// 商品sku数据
    /// </summary>
    public class SkuStruct
    {
        public SkuStruct()
        {
            Stock = new StockStruct();
            AttrKeyValueMap = new Dictionary<string, string>();
            Status = 1;
        }


        /// <summary>
        /// sku名
        /// </summary>
        [JsonProperty("sku_name")]
        public string SkuName { get; set; }

        /// <summary>
        /// "原价，团购创建时如有commodity属性可不填，会根据菜品搭配计算原价，单位分， 计算方式： 菜品搭配x选n，菜品组价格从大到小排序，累加n个菜品组价格得出原价"
        /// </summary>
        [JsonProperty("origin_amount")]
        public decimal OriginAmount { get; set; }

        /// <summary>
        /// 实际支付价格，单位分
        /// </summary>
        [JsonProperty("actual_amount")]
        public decimal ActualAmount { get; set; }

        /// <summary>
        /// 库存信息
        /// </summary>
        [JsonProperty("stock")]
        public StockStruct Stock { get; set; }

        /// <summary>
        /// 第三方id
        /// </summary>
        [JsonProperty("out_sku_id")]
        public string OutSkuId { get; set; }

        /// <summary>
        /// 状态 1-在线 ； 默认传1，只能传1
        /// </summary>
        [JsonProperty("status")]
        public int Status { get; set; }

        /// <summary>
        /// sku属性KV，填写时参考下文「attr_key_value_map的格式」
        /// </summary>
        [JsonProperty("attr_key_value_map")]
        public Dictionary<string, string> AttrKeyValueMap { get; set; }
    }

    /// <summary>
    /// 库存信息
    /// </summary>
    public class StockStruct
    {

        /// <summary>
        /// 库存上限类型，为2时stock_qty和avail_qty字段无意义  1-有限库存 2-无限库存
        /// </summary>
        [JsonProperty("limit_type")]
        public int LimitType { get; set; }

        /// <summary>
        /// 总库存，limit_type=2时无意义
        /// </summary>
        [JsonProperty("stock_qty")]
        public int StockQty { get; set; }
    }

    /// <summary>
    /// 货架商品详情链接格式
    /// </summary>
    public class OutUrlModel
    {

        /// <summary>
        /// app_id
        /// </summary>
        [JsonProperty("app_id")]
        public string AppID { get; set; }

        /// <summary>
        /// 参数 json格式
        /// </summary>
        [JsonProperty("params")]
        public string Params { get; set; }

        /// <summary>
        /// 页面路径
        /// </summary>
        [JsonProperty("path")]
        public string Path { get; set; }
    }
}

