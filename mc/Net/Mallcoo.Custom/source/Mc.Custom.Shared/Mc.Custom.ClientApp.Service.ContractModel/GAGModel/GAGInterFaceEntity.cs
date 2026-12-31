using System.Collections.Generic;

namespace Mc.Custom.ClientApp.Service.ContractModel.GAGModel
{
    /// <summary>
    /// 
    /// </summary>
    public class GAGInterFaceEntity<T>
    {
        public string rescode { get; set; }
        public string resmsg { get; set; }
        public T data { get; set; }
        public string sign { get; set; }
    }
    #region findBillInfoById 

    /// <summary>
    /// 账单详情
    /// 金额使用【receivableAmount】
    /// </summary>
    public class GAGBillEntityDetails
    {
        /// <summary>
        /// 返回的账单ID，账单唯一标识
        /// </summary>
        public string id { get; set; }
        public string rowKey { get; set; }
        /// <summary>
        /// 数衍平台机构编号，平台内要求唯一性
        /// </summary>
        public string shopId { get; set; }
        /// <summary>
        /// 数衍平台机构名称
        /// </summary>
        public string shopName { get; set; }
        /// <summary>
        /// 数衍平台店铺编号，平台内要求唯一性
        /// </summary>
        public string shopEntityId { get; set; }
        /// <summary>
        /// 酒店行业账单数据中会存在“房间号”
        /// </summary>
        public string roomNo { get; set; }
        /// <summary>
        /// 餐饮行业账单数据中会存在“桌号”
        /// </summary>
        public string deskNo { get; set; }
        /// <summary>
        /// 数衍平台店铺名称
        /// </summary>
        public string shopEntityName { get; set; }
        /// <summary>
        /// 账单数据存入数据库
        /// </summary>
        public string createTime { get; set; }
        /// <summary>
        /// 账单数据由桥接终端发起上传平台的时间
        /// </summary>
        public string hcTime { get; set; }
        /// <summary>
        /// 采集终端与平台间通讯时产生的消息流水号
        /// </summary>
        public string hserial { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string fixTerminal { get; set; }
        /// <summary>
        /// 数衍平台设备编号，平台内要求唯一性，12位
        /// </summary>
        public string terminalNumber { get; set; }
        /// <summary>
        /// 数衍科技系统生成的账单文件名（唯一）解密后的文件名
        /// </summary>
        public string billfileName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string tsuuid { get; set; }
        /// <summary>
        /// 数衍科技账单系统会将历史账单与重打印的账单进行合并，并将历次合并的账单文件名进行返回
        /// </summary>
        public List<string> billfileNameHis { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string billNo { get; set; }
        /// <summary>
        /// 采集时间，桥接产品采集到数据的时间
        /// </summary>
        public string interceptTime { get; set; }
        /// <summary>
        /// 应收金额
        /// </summary>
        public string receivableAmount { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string defaultReceivableAmount { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string totalNum { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string defaultTotalNum { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string totalFee { get; set; }
        public string defaultTotalFee { get; set; }
        public string paidAmount { get; set; }
        public string defaultPaidAmount { get; set; }
        public string discountAmount { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string defaultDiscountAmount { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public string couponAmount { get; set; }
        public string defaultCouponAmount { get; set; }
        /// <summary>
        /// 保留两位小数；账单小票中会存在消费后的找零金额
        /// </summary>
        public string changeAmount { get; set; }
        public string defaultChangeAmount { get; set; }
        /// <summary>
        /// 销售时间，一般指打印小票上的销售时间戳
        /// </summary>
        public string saleTime { get; set; }
        /// <summary>
        /// 小票地址
        /// </summary>
        public string billImage { get; set; }
        /// <summary>
        /// 商品详情
        /// </summary>
        public List<GAGGoodsEntityDetails> goodsDetails { get; set; }
        public string consumeNum { get; set; }
        public string defaultConsumeNum { get; set; }
        /// <summary>
        /// 原始账单所有文本内容
        /// </summary>
        public string billText { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string inTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string outTime { get; set; }
        public string defaultPrintDate { get; set; }
        public string defaultInTime { get; set; }
        public string defaultOutTime { get; set; }
        public string uploadType { get; set; }
        public string billType { get; set; }
        public string modifyType { get; set; }
        public string billSource { get; set; }
        public string defaultSaleTime { get; set; }
        public string printDate { get; set; }
        public string defaultInterceptTime { get; set; }
        public string printMatchType { get; set; }
        public List<string> modifyAmountList { get; set; }
        public string uniqueId { get; set; }
        public List<string> uniqueIdHis { get; set; }
        public string voucherType { get; set; }
        /// <summary>
        /// 账单二维码内容
        /// </summary>
        public string qrCode { get; set; }
        public string integralmark { get; set; }
        public string rechargeableCardConsumeAmount { get; set; }
        public string defaultRechargeableCardConsumeAmount { get; set; }
        public string outOfPocketAmount { get; set; }
        public string defaultOutOfPocketAmount { get; set; }
        public string rechargeAmount { get; set; }
        public string defaultRechargeAmount { get; set; }
        public string memberPrice { get; set; }
        public string defaultMemberPrice { get; set; }
        public string memberDiscountrate { get; set; }
        public string defaultMemberDiscountrate { get; set; }
        public string memberTotalConsumption { get; set; }
        public string defaultMemberTotalConsumption { get; set; }
        public string smallCount { get; set; }
        public string defaultSmallCount { get; set; }
        public string ctimeStamp { get; set; }
        /// <summary>
        /// 票据上的流水号
        /// </summary>
        public string billSerialNumber { get; set; }
    }
    /// <summary>
    /// 商品详情
    /// </summary>
    public class GAGGoodsEntityDetails
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string itemserial { get; set; }
        /// <summary>
        /// 单价
        /// </summary>
        public decimal price { get; set; }
        /// <summary>
        /// 原始单价
        /// </summary>
        public decimal defaultPrice { get; set; }
        /// <summary>
        /// 总数量
        /// </summary>
        public decimal totalnum { get; set; }
        /// <summary>
        /// 原始总数量
        /// </summary>
        public decimal defaultTotalnum { get; set; }
        /// <summary>
        /// 总价
        /// </summary>
        public decimal totalprice { get; set; }
        /// <summary>
        /// 原始总价
        /// </summary>
        public decimal defaultTotalprice { get; set; }
        /// <summary>
        /// 实收金额
        /// </summary>
        public decimal paidinamount { get; set; }
        /// <summary>
        /// 原始是收金额
        /// </summary>
        public string defaultPaidinamount { get; set; }
        public string defaultDiscountPrice { get; set; }
        /// <summary>
        /// 商品类别
        /// </summary>
        public string goodstype { get; set; }
        /// <summary>
        /// 商品折扣率
        /// </summary>
        public string discountRate { get; set; }
        /// <summary>
        /// 商品折扣金额
        /// </summary>
        public string discountPrice { get; set; }
    }
    #endregion

    #region shopEntityRelations 
    /// <summary>
    /// 第三方店铺对应关系
    /// 时间格式"Aug 9, 2016 4:17:30 PM"
    /// </summary>
    public class StoreEntityRelation
    {
        /// <summary>
        /// 
        /// </summary>
        public ShopEntityRelation ShopRelation { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<ShopEntityRelationList> shopEntityRelationList { get; set; }
    }
    /// <summary>
    /// 店铺对应关系对象
    /// </summary>
    public class ShopEntityRelationList
    {
        /// <summary>
        /// 对应关系主键
        /// </summary>
        public string id { get; set; }
        /// <summary>
        /// 数衍科技机构ID
        /// </summary>
        public string shopId { get; set; }
        /// <summary>
        /// 数衍科技店铺ID
        /// </summary>
        public string shopEntityId { get; set; }
        /// <summary>
        /// 渠道类型
        /// </summary>
        public string channelCode { get; set; }
        /// <summary>
        /// 第三方店铺id
        /// </summary>
        public string merchantCode { get; set; }
        /// <summary>
        /// 第三方店铺名称
        /// </summary>
        public string merchantName { get; set; }
        /// <summary>
        /// 设备号
        /// </summary>
        public string deviceNo { get; set; }
        /// <summary>
        /// 合同号
        /// </summary>
        public string contractNo { get; set; }
        /// <summary>
        /// 备用字段，为json存储数据
        /// </summary>
        public string note { get; set; }
        /// <summary>
        /// 本条对应关系创建时间
        /// </summary>
        public string createTime { get; set; }
        /// <summary>
        /// 本条对应关系修改时间
        /// </summary>
        public string cTimeStamp { get; set; }
    }
    /// <summary>
    /// 机构对应关系对象
    /// </summary>
    public class ShopEntityRelation
    {
        /// <summary>
        /// 机构对应关系主键
        /// </summary>
        public string id { get; set; }
        /// <summary>
        /// 数衍科技机构ID
        /// </summary>
        public string shopId { get; set; }
        /// <summary>
        /// 渠道类型
        /// </summary>
        public string channelCode { get; set; }
        /// <summary>
        /// 第三方机构ID
        /// </summary>
        public string squareCode { get; set; }
        /// <summary>
        /// 第三方机构名称
        /// </summary>
        public string squareName { get; set; }
        /// <summary>
        /// 机构对应关系备用字段 json
        /// </summary>
        public string note { get; set; }
        /// <summary>
        /// 本条对应关系创建时间
        /// </summary>
        public string createTime { get; set; }
        /// <summary>
        /// 本条对应关系修改时间
        /// </summary>
        public string cTimeStamp { get; set; }
    }

    /// <summary>
    /// 店铺对应关系note 备用字段
    /// </summary>
    public class shopEntityNoteJson
    {
        /// <summary>
        /// 商品代码
        /// </summary>
        public string goodsNo { get; set; }
        /// <summary>
        /// 商品序号
        /// </summary>
        public string Inx { get; set; }
    }
    #endregion

    #region shopSingleEntityRelations
    /// <summary>
    /// 
    /// </summary>
    public class StoreSingleEntity
    {
        /// <summary>
        /// 
        /// </summary>
        public string cTimeStamp { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string createTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string note { get; set; }
        /// <summary>
        /// 第三方店铺名称
        /// </summary>
        public string merchantName { get; set; }
        /// <summary>
        /// 第三方店铺ID
        /// </summary>
        public string merchantCode { get; set; }
        /// <summary>
        /// 第三方店铺ID
        /// </summary>
        public string channelCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string shopEntityId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string shopId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string id { get; set; }
    }
    #endregion
}
