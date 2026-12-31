using System.Collections.Generic;

namespace Mc.Custom.ClientApp.Service.ContractModel.HDModel
{
    /// <summary>
    /// 海鼎查询小票返回结果
    /// </summary>
    public class HDTradeEntity
    {
        public int retCode { get; set; }
        public string retMsg { get; set; }
        public HDTradeDetails data { get; set; }

    }

    public class HDTradeDetails
    {
        public HDTradeDetails()
        {
            articleItems = new List<HDArticleItems>();
            paymentItems = new List<HDPaymentItems>();
            discountItems = new List<HDDiscountItems>();
        }
        /// <summary>
        /// 集团代码
        /// </summary>
        public string bloc { get; set; }
        /// <summary>
        /// 项目uuid
        /// </summary>
        public string project { get; set; }
        public string projectCode { get; set; }
        public string projectName { get; set; }
        public string floorUuid { get; set; }
        public string floorCode { get; set; }
        public string floorName { get; set; }
        public string buildingUuid { get; set; }
        public string buildingCode { get; set; }
        public string buildingName { get; set; }
        /// <summary>
        /// 商铺uuid
        /// </summary>
        public string shopUuid { get; set; }
        /// <summary>
        /// 商铺代码
        /// </summary>
        public string shopCode { get; set; }
        /// <summary>
        /// 商铺名称
        /// </summary>
        public string shopName { get; set; }
        public string businessCategoryUuid { get; set; }
        public string businessCategoryCode { get; set; }
        public string businessCategoryName { get; set; }
        public string collectionTerminalNo { get; set; }
        /// <summary>
        /// 特征码
        /// </summary>
        public string featureCode { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string tradeNumber { get; set; }
        /// <summary>
        /// 小票流水号
        /// </summary>
        public string ticketNumber { get; set; }
        /// <summary>
        /// 交易时间
        /// </summary>
        public string tradeTime { get; set; }
        /// <summary>
        /// 交易类型
        /// </summary>
        public string tradeType { get; set; }
        /// <summary>
        /// 交易额
        /// </summary>
        public string tradeAmount { get; set; }
        /// <summary>
        /// 优惠额
        /// </summary>
        public string discountAmount { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public string qty { get; set; }
        /// <summary>
        /// 交易来源
        /// </summary>
        public string tradeSource { get; set; }
        /// <summary>
        /// 来源编号
        /// </summary>
        public string tradeSourceNumbe { get; set; }
        public string member { get; set; }
        /// <summary>
        /// 商铺第三方编号
        /// </summary>
        public string thirdSysShopCode { get; set; }
        public string shopField1 { get; set; }
        public string shopField2 { get; set; }
        public string field1 { get; set; }
        public string field2 { get; set; }
        public string field3 { get; set; }
        public string field4 { get; set; }
        public string field5 { get; set; }
        public string field6 { get; set; }
        /// <summary>
        /// 商铺明细
        /// </summary>
        public List<HDArticleItems> articleItems { get; set; }
        /// <summary>
        /// 付款方式
        /// </summary>
        public List<HDPaymentItems> paymentItems { get; set; }
        /// <summary>
        /// 优惠明细
        /// </summary>
        public List<HDDiscountItems> discountItems { get; set; }

    }
    /// <summary>
    /// 商品明细
    /// </summary>
    public class HDArticleItems
    {
        /// <summary>
        /// 商品名称
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public string qty { get; set; }
        /// <summary>
        /// 单价
        /// </summary>
        public string price { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        public string amount { get; set; }
        /// <summary>
        /// 交易uuid
        /// </summary>
        public string tradeUuid { get; set; }
        public string businessCategoryUuid { get; set; }
        public string businessCategoryCode { get; set; }
        public string businessCategoryName { get; set; }
        public string field1 { get; set; }
        public string field2 { get; set; }
        public string field3 { get; set; }
        public string field4 { get; set; }
        public string field5 { get; set; }
        public string field6 { get; set; }

    }

    /// <summary>
    /// 付款方式
    /// </summary>
    public class HDPaymentItems
    {
        /// <summary>
        /// 付款方式名称
        /// </summary>
        public string payTypeName { get; set; }
        /// <summary>
        /// 小票付款方式名称
        /// </summary>
        public string ticketPayTypeName { get; set; }
        /// <summary>
        /// 交易uuid
        /// </summary>
        public string tradeUuid { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        public string amount { get; set; }
        public string field1 { get; set; }
        public string field2 { get; set; }
        public string field3 { get; set; }
        public string field4 { get; set; }
        public string field5 { get; set; }
        public string field6 { get; set; }
    }

    /// <summary>
    /// 优惠
    /// </summary>
    public class HDDiscountItems
    {
        /// <summary>
        /// name
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 交易uuid
        /// </summary>
        public string tradeUuid { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        public string amount { get; set; }

    }
}
