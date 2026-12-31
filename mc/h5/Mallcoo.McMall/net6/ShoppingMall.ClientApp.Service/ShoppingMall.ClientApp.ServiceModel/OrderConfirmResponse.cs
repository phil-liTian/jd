using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.IContractModel;

namespace ShoppingMall.ClientApp.ServiceModel
{

    public class OrderConfirmRequest :RequestModel
    {
        public long productId { get; set; }
        public string propertyValueIds { get; set; }
        public int quantity { get; set; }
        public long gaID { get; set; }
        public long gLadderID { get; set; }
        public long gOrderID { get; set; }
        public long? addrId { get; set; }
        public string backupfield1 { get; set; }
        public string backupfield2 { get; set; }

        public string distributerNo { get; set; }
        public long daid { get; set; }

        public OrderConfirmRequest()
        {
            addrId = null;
            backupfield1 = null;
            backupfield2 = null;
            distributerNo = null;
        }
    }

    /// <summary>
    /// 订单确认页面DTO
    /// </summary>
    [DataContract]
    public class OrderConfirmResponse
    {
        /// <summary>
        /// 商品信息相关
        /// </summary>
        [DataMember(Name = "ol")]
        public List<OrderConfirmProductSModel> OrderConfirmProductList { get; set; }

        /// <summary>
        /// 商品运费模板相关
        /// </summary>
        [DataMember(Name = "fl")]
        public List<OrderConfirmDeliverAllSModel> OrderConfirmDeliverList { get; set; }
        //public Dictionary<long, List<OrderConfirmDeliverBModel>> OrderConfirmDeliverDic { get; set; }

        /// <summary>
        /// 用户收货地址
        /// </summary>
        [DataMember(Name = "addr")]
        public OrderConfirmUserAddressSModel UserAddressModel { get; set; }

        /// <summary>
        /// 订单确认的各种判断存储
        /// </summary>
        [DataMember(Name = "judge")]
        public OrderConfirmJudgeSModel OrderConfirmJudgeSModel { get; set; }

        //所有商品是否全部可自提（true：自提，false：不能自提）
        [DataMember(Name = "isAllSp")]
        public bool isAllStorePickup { get; set; }

        //至少有一个商品支持物流（true：是）
        [DataMember(Name = "isOneExistsLogistics")]
        public bool isOneExistsLogistics { get; set; }

        //来源：1：购物车，否则为商品详情直接进入
        [DataMember(Name = "source")]
        public int Source { get; set; }

        /// <summary>
        /// 优惠列表
        /// </summary>
        [DataMember(Name = "psm")]
        public List<PromotionItemModel> OrderPromotionSModelList { get; set; }

        /// <summary>
        /// 友情提示文案
        /// </summary>
        [DataMember(Name = "remind")]
        public string ReminderText{ get; set; }

        /// <summary>
        /// 商场的一些配置
        /// </summary>
        [DataMember(Name = "config")]
        public ConfigResponse Config { get; set; }

        /// <summary>
        /// 税费相关
        /// </summary>
        [DataMember(Name = "taxInfo")]
        public OrderConfirmTaxInfoSModel TaxInfoModel { get; set; }

        /// <summary>
        /// 0 猫酷收银台 1 京东融合收银台
        /// </summary>
        [DataMember(Name = "payMethod")]
        public int PayMethod { get; set; }

        /// <summary>
        /// 是否展示打包费
        /// </summary>
        [DataMember(Name = "showParkingFee")]
        public bool ShowParkingFee { get; set; }

        /// <summary>
        /// 打包费
        /// </summary>
        [DataMember(Name = "ParkingFee")]
        public decimal ParkingFee { get; set; }

        /// <summary>
        /// 展示类型 10 仅当前用户不可修改  11 表示不限制，可修改
        /// </summary>

        [DataMember(Name = "showType")]
        public ClientShowType ShowType { get; set; }


        /// <summary>
        /// 展示子类型 1 限制手机号（福禄商品）
        /// </summary>
        [DataMember(Name = "showItemType")]
        public int ShowItemType { get; set; }

        /// <summary>
        /// 充值金额
        /// </summary>
        [DataMember(Name = "rechargeAmount")]
        public decimal RechargeAmount { get; set; }

        /// <summary>
        /// 充值手机号
        /// </summary>
        [DataMember(Name = "rechargeMobile")]
        public string RechargeMobile { get; set; }

        /// <summary>
        /// 起送价--仅餐饮专用
        /// </summary>
        [DataMember(Name = "startAmount")]
        public decimal StartAmount { get; set; }

        /// <summary>
        /// 充值提示
        /// </summary>
        [DataMember(Name = "rechargeTips")]
        public string RechargeTips { get; set; }

    }
    /// <summary>
    /// 用户收货地址
    /// </summary>
    [DataContract]
    public class OrderConfirmUserAddressSModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [DataMember(Name = "id")]
        public long ID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        [DataMember(Name = "mobile")]
        public string Mobile { get; set; }

        /// <summary>
        /// 收货人
        /// </summary>
        [DataMember(Name = "un")]
        public string UserName { get; set; }

        /// <summary>
        /// 省ID
        /// </summary>
        public int ProvinceID { get; set; }

        /// <summary>
        /// 省
        /// </summary>
        [DataMember(Name = "province")]
        public string Province { get; set; }

        /// <summary>
        /// 市ID
        /// </summary>
        public int CityID { get; set; }

        /// <summary>
        /// 市
        /// </summary>
        [DataMember(Name = "city")]
        public string City { get; set; }

        /// <summary>
        /// 区ID
        /// </summary>
        public int DistrictID { get; set; }

        /// <summary>
        /// 区
        /// </summary>
        [DataMember(Name = "county")]
        public string District { get; set; }

        /// <summary>
        /// 街道、乡镇ID
        /// </summary>
        public int TownID { get; set; }

        /// <summary>
        /// 街道、乡镇
        /// </summary>
        [DataMember(Name = "town")]
        public string Town { get; set; }

        /// <summary>
        /// 详细地址
        /// </summary>
        [DataMember(Name = "addr")]
        public string Address { get; set; }

        /// <summary>
        /// 邮编
        /// </summary>
        [DataMember(Name = "zc")]
        public string ZipCode { get; set; }

        /// <summary>
        /// 是否常用
        /// </summary>
        public bool IsFrequent { get; set; }

        /// <summary>
        /// 发票ID
        /// </summary>
        public long InvoiceID { get; set; }
    }

    /// <summary>
    /// 商品信息相关
    /// </summary>
    [DataContract]
    public class OrderConfirmProductSModel : ICurSeckill
    {
        /// <summary>
        /// 商品封面图片
        /// </summary>
        [DataMember(Name = "img")]
        public string ProductImage { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        [DataMember(Name = "iid")]
        public long ProductID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        [DataMember(Name = "iName")]
        public string ProductName { get; set; }

        /// <summary>
        /// 集团Id
        /// </summary>
        [DataMember(Name = "groupid")]
        public long GroupID { get; set; }
        

        /// <summary>
        /// 商场Id
        /// </summary>
        [DataMember(Name = "mid")]
        public long MallID { get; set; }
        

        /// <summary>
        /// 商户Id
        /// </summary>
        [DataMember(Name = "sid")]
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        [DataMember(Name = "sName")]
        public string ShopName { get; set; }

        /// <summary>
        /// 渠道ID
        /// </summary>
        [DataMember(Name = "cid")]
        public long ChannelID { get; set; }

        /// <summary>
        /// 渠道名称
        /// </summary>
        [DataMember(Name = "cName")]
        public string ChannelName { get; set; }
        
        /// <summary>
        /// 商品规格Id
        /// </summary>
        [DataMember(Name = "skuId")]
        public long ProductSpecID { get; set; }

        /// <summary>
        /// 商品规格值
        /// </summary>
        [DataMember(Name = "proIds")]
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 商品规格说明
        /// </summary>
        [DataMember(Name = "proNames")]
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 商品数量
        /// </summary>
        [DataMember(Name = "qua")]
        public int Quantity { get; set; }

        /// <summary>
        /// 商品售价
        /// </summary>
        [DataMember(Name = "p")]
        public decimal ProductSpecPrice { get; set; }

        /// <summary>
        /// 商品积分
        /// </summary>
        [DataMember(Name = "b")]
        public decimal ProductSpecBonus { get; set; }

        /// <summary>
        /// sku销售价(ProductSpecExpenses.SumPrice)
        /// </summary>
        [DataMember(Name ="sp")]
        public decimal SumPrice { get; set; }

        /// <summary>
        /// 划线价
        /// </summary>
        [DataMember(Name = "mp")]
        public decimal MarketPrice { get; set; }

        /// <summary>
        /// 计费方式
        /// </summary>
        [DataMember(Name = "et")]
        public ExpensesType? ExpensesType { get; set; }

        /// <summary>
        /// 商品发货方式
        /// </summary>
        [DataMember(Name = "dtl")]
        public List<DeliverType> DeliverTypeList { get; set; }

        /// <summary>
        /// 是否开启会员等级折扣（默认false：不开启）
        /// </summary>
        [DataMember(Name = "opencld")]
        public bool IsOpenCLDiscount { get; set; }

        /// <summary>
        /// 商品折扣后的售价
        /// </summary>
        [DataMember(Name = "p2")]
        public decimal ProductSpecPrice2 { get; set; }

        /// <summary>
        /// 商品折扣后的积分
        /// </summary>
        [DataMember(Name = "b2")]
        public decimal ProductSpecBonus2 { get; set; }

        /// <summary>
        /// 商品售价优惠金额【ProductSpecPrice - ProductSpecPrice2】
        /// </summary>
        [DataMember(Name = "dprice")]
        public decimal DiscountPrice { get; set; }

        /// <summary>
        /// 商品售价优惠积分【ProductSpecBonus - ProductSpecBonus2】
        /// </summary>
        [DataMember(Name = "dbonus")]
        public decimal DiscountBonus { get; set; }

        /// <summary>
        /// 单售卖折扣率
        /// </summary>
        [DataMember(Name = "drate")]
        public double DiscountRate { get; set; }

        /// <summary>
        /// 是否支持用户预约配送时间（默认false：不开启）
        /// SBD:Support Booking Delivery
        /// </summary>
        [DataMember(Name = "isSBDTime")]
        public bool IsSBDTime { get; set; }

        /// <summary>
        /// 备用字段1
        /// </summary>
        [DataMember(Name = "backupfield1")]
        public string BackupField1 { get; set; }

        /// <summary>
        /// 备用字段2
        /// </summary>
        [DataMember(Name = "backupfield2")]
        public string BackupField2 { get; set; }

        #region 秒杀
        /// <summary>
        /// 秒杀ID
        /// </summary>
        [DataMember(Name = "seckillid")]
        public long SeckillID { get; set; }
        /// <summary>
        /// 是否正在秒杀
        /// </summary>
        [DataMember(Name = "isinseckill")]
        public bool IsInSeckill { get; set; }
        /// <summary>
        /// 当前秒杀开始时间（IsInSeckill=true有效）
        /// </summary>
        [DataMember(Name = "seckillbeginTime")]
        public DateTime SeckillBeginTime { get; set; }
        /// <summary>
        /// 当前秒杀结束时间（IsInSeckill=true有效）
        /// </summary>
        [DataMember(Name = "seckillnedTime")]
        public DateTime SeckillEndTime { get; set; }

        #endregion

        #region 拼团
        /// <summary>
        /// 拼团活动ID
        /// </summary>
        [DataMember(Name = "gaid")]
        public long GAID { get; set; }

        /// <summary>
        /// 当前拼团开始时间（OnGroupingType=1或者2时有效）
        /// </summary>
        [DataMember(Name = "gsTime")]
        public DateTime GroupSTime { get; set; }

        /// <summary>
        /// 当前拼团结束时间（OnGroupingType=1或者2时有效）
        /// </summary>
        [DataMember(Name = "geTime")]
        public DateTime GroupETime { get; set; }

        #endregion

        #region 分销

        /// <summary>
        /// 分销人编码
        /// </summary>
        [DataMember(Name = "disno")]
        public string DistributerNo { get; set; }

        /// <summary>
        /// 分销活动ID
        /// </summary>
        [DataMember(Name = "daid")]
        public long DAID { get; set; }

        #endregion

        /// <summary>
        /// 渠道码
        /// </summary>
        [DataMember(Name = "channelCode")]
        public string ChannelCode { get; set; }


        /// <summary>
        /// 商品是否需要预约--弃用
        /// </summary>
        [DataMember(Name = "prePickUp")]
        public bool PrePickUp { get; set; }

        /// <summary>
        /// 提货地点--弃用
        /// </summary>
        [DataMember(Name = "pickUpList")]
        public List<PickUpConfigSModel> PickUpList { get; set; }



    }

    #region 商品运费模板（Key对象和Value对象）

    /// <summary>
    /// 商品运费模板相关（键值对合在一起）
    /// </summary>
    [DataContract]
    public class OrderConfirmDeliverAllSModel
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        [DataMember(Name = "sid")]
        public long ShopID { get; set; }

        /// <summary>
        /// 渠道ID
        /// </summary>
        [DataMember(Name = "cid")]
        public long ChannelID { get; set; }

        /// <summary>
        /// 包含的商品的ID
        /// </summary>
        [DataMember(Name = "iidList")]
        public HashSet<long> ProductIDList { get; set; }

        /// <summary>
        /// 支持的配送方式
        /// </summary>
        [DataMember(Name = "dtl")]
        public Enum.DeliverType DeliverType { get; set; }

        /// <summary>
        /// 键
        /// </summary>
        [DataMember(Name = "deliverKey")]
        public string DeliverKey { get; set; }

        /// <summary>
        /// 对应值
        /// </summary>
        [DataMember(Name = "l")]
        public List<OrderConfirmDeliverSModel> OrderConfirmDeliverSModelList { get; set; }
    }

    /// <summary>
    /// 商品运费模板相关（值）
    /// </summary>
    [DataContract]
    public class OrderConfirmDeliverSModel
    {
        /// <summary>
        /// 配送方式
        /// </summary>
        [DataMember(Name = "tf")]
        public TransportFormType TransportFormType { get; set; }

        /// <summary>
        /// 运费模板展示权重
        /// </summary>
        [IgnoreDataMember]
        public int Rank { get; set; }

        /// <summary>
        /// 配货方式对应值（如：EMS、快递）
        /// </summary>
        [DataMember(Name = "tfn")]
        public string TransportFormTypeName { get; set; }

        /// <summary>
        /// 单位金额
        /// </summary>
        [DataMember(Name = "amount")]
        public decimal Amount { get; set; }

        /// <summary>
        /// 单位金额转换的积分
        /// </summary>
        [DataMember(Name = "amountToBonus")]
        public decimal AmountToBonus { get; set; }

        /// <summary>
        /// 承担运费类型
        /// </summary>
        [DataMember(Name = "fs")]
        public ShoulderFreightType ShoulderFreightType { get; set; }

        /// <summary>
        /// 京东速配校验失败code
        /// </summary>
        [DataMember(Name = "JDSendCheckCode")]
        public int JDSendCheckCode { get; set; }

        /// <summary>
        /// 京东速配校验失败原因
        /// </summary>
        [DataMember(Name = "JDSendCheckMessage")]
        public string JDSendCheckMessage { get; set; }


        /// <summary>
        /// 商品是否需要预约
        /// </summary>
        [DataMember(Name = "PrePickUp")]
        public bool PrePickUp { get; set; }

        /// <summary>
        /// 提货地点
        /// </summary>
        [DataMember(Name = "PickUpList")]
        public List<PickUpConfigSModel> PickUpList { get; set; }

        /// <summary>
        /// 子配送方式 -餐饮商品专属
        /// </summary>
        [DataMember(Name = "tfItem")]
        public TransportFormType TransportFormTypeItem { get; set; }
    }

    #endregion

    /// <summary>
    /// 订单确认的各种判断存储
    /// </summary>
    [DataContract]
    public class OrderConfirmJudgeSModel
    {
        /// <summary>
        /// 是否全部支持自提（true：全部支持自提，false：有商品不支持自提）
        /// </summary>
        [DataMember(Name = "isAllSp")]
        public bool isAllStorePickup { get; set; }

        /// <summary>
        /// 是否有一个商品支持物流（false：所有商品都不支持物流，ture：里面最少有一个商品支持物流）
        /// </summary>
        [DataMember(Name = "isOneExistsLogistics")]
        public bool isOneExistsLogistics { get; set; }

        /// <summary>
        /// 储值卡金额规定
        /// </summary>
        [DataMember(Name = "MaxCardMoney")]
        public long MaxCardMoney { get; set; }

        /// <summary>
        /// 当前选择的所有储值卡金额加起来是否超出国家规定的储值卡金额限制（true：超出限制,false：没有超出限制）
        /// </summary>
        [DataMember(Name = "IsTriggerMaxCardMoney")]
        public bool IsTriggerMaxCardMoney { get; set; }

        /// <summary>
        /// 用户当前的可用积分
        /// </summary>
        [DataMember(Name = "UserBonus")]
        public double UserBonus { get; set; }

        /// <summary>
        /// 是否需要填写清关信息（true：需要填写）
        /// </summary>
        [DataMember(Name = "HasCustomClear")]
        public bool HasCustomClear { get; set; }

        /// <summary>
        /// 服务器当前时间
        /// </summary>
        [DataMember(Name = "ServerCurrentTime")]
        public DateTime ServerCurrentTime { get; set; }
    }

    /// <summary>
    /// 预约提货点
    /// </summary>
    [DataContract]
    public class PickUpConfigSModel
    {
        /// <summary>
        /// 自提点数据ID
        /// </summary>
        [DataMember(Name = "id")]
        public long ID { get; set; }

        /// <summary>
        /// 自提详细地址
        /// </summary>
        [DataMember(Name = "address")]
        public string Address { get; set; }

        /// <summary>
        /// 经度
        /// </summary>
        [DataMember(Name = "longitude")]
        public double Longitude { get; set; }

        /// <summary>
        /// 纬度
        /// </summary>
        [DataMember(Name = "latitude")]
        public double Latitude { get; set; }
    }


    /// <summary>
    /// 税费相关
    /// </summary>
    [DataContract]
    public class OrderConfirmTaxInfoSModel
    {
        /// <summary>
        /// 是否有税费（true：有，需要显示在C端，false：没有，无需显示）
        /// </summary>
        [DataMember(Name = "HasTaxInfo")]
        public bool HasTaxInfo { get; set; }

        /// <summary>
        /// 税费总额（单位：元）
        /// </summary>
        [DataMember(Name = "TotalTax")]
        public double TotalTax { get; set; }


        /// <summary>
        /// 京东融合收银台使用
        /// </summary>
        [DataMember(Name = "bizKey")]
        public string Bizkey { get; set; }
    }

}
