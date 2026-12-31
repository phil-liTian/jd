using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    /// <summary>
    /// 积分变更 入参
    /// </summary>
    public class ConsumeRequest : BaseRequest
    {
        /// <summary>
        /// 业务关联单号
        /// </summary>
        public string refID { get; set; }
        /// <summary>
        ///  应用一级渠道
        /// </summary>
        public string channel1 { get; set; }

        /// <summary>
        /// 应用二级渠道
        /// </summary>
        public string channel2 { get; set; }

        /// <summary>
        ///  应用三级渠道
        /// </summary>
        public string channel3 { get; set; }

        /// <summary>
        ///拓展渠道
        /// </summary>
        public string expand { get; set; }

        /// <summary>
        /// 项目ID
        /// </summary>
        public long projectId { get; set; }
        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }
        /// <summary>
        ///  商户ID
        /// </summary>
        public long shopID { get; set; }

        /// <summary>
        /// 第三方商户编号
        /// </summary>
        public string shopCode { get; set; }

        /// <summary>
        /// 交易金额
        /// </summary>
        public double amount { get; set; }

        /// <summary>
        /// 消费积分来源
        /// </summary>
        public int consBonusOrigin { get; set; }

        /// <summary>
        /// 交易流水号
        /// </summary>
        public string tradeSerialNo { get; set; }

        /// <summary>
        /// 交易单号
        /// </summary>
        public string tradeNO { get; set; }

        /// <summary>
        /// 设备ID
        /// </summary>
        public string deviceID { get; set; }

        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime tradeTime { get; set; }

        /// <summary>
        /// 用户提交时间
        /// </summary>
        public DateTime submitTime { get; set; }

        /// <summary>
        /// 是否整单
        /// </summary>
        public bool isComplate { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string desc { get; set; }

        /// <summary>
        /// 预留拓展字段
        /// </summary>
        public string other { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long opreateUserID { get; set; }

        /// <summary>
        /// 操作人UserName
        /// </summary>
        public string opreateUserName { get; set; }

        /// <summary>
        /// 消费商品信息
        /// </summary>
        public List<ConsumeSkuCModel> consumeSku { get; set; }

        /// <summary>
        /// 订单优惠
        /// </summary>
        public List<ConsumePromotionCModel> consumePromotion { get; set; }

        /// <summary>
        /// 支付明细
        /// </summary>
        public List<ConsumePayCModel> consumePay { get; set; }

        /// <summary>
        ///  订单总金额=应付金额+优惠金额
        /// </summary>
        public double totalAmount { get; set; }

        /// <summary>
        /// 优惠金额
        /// </summary>
        public double promotionAmount { get; set; }

        /// <summary>
        /// 其它条件集合
        /// </summary>
        public List<ExternalSystemDetail> externalSystemDetailList { get; set; }

        /// <summary>
        ///  业务来源ID
        /// </summary>
        public string businessSourceID { get; set; }

        /// <summary>
        ///  业务来源自定义数据
        /// </summary>
        public string businessSourceData { get; set; }

        /// <summary>
        ///  应用渠道ID
        /// </summary>
        public string appChannelID { get; set; }

        /// <summary>
        /// 应用渠道名称
        /// </summary>
        public string appChannelName { get; set; }

        /// <summary>
        /// 应用渠道名称
        /// </summary>
        public List<string> consumePhotoList { get; set; }

        #region 外币

        /// <summary>
        /// 录入单据币种
        /// </summary>
        public int currency { get; set; }

        /// <summary>
        /// 录入的外币金额
        /// </summary>
        public double currencyAmount { get; set; }

        /// <summary>
        /// 录入外币汇率(1人民币=xxx币种)
        /// </summary>
        public decimal exchangeRate { get; set; }

        /// <summary>
        /// 外币汇率
        /// </summary>
        public List<ExchangeRateItemCModel> exchangeRateItems { get; set; }

        #endregion

        /// <summary>
        /// 支付宝消费积分活动倍数
        /// </summary>
        public double? multiplier { get; set; }

        /// <summary>
        /// 是否不积分：1代表是，0代表否
        /// </summary>
        public int? notBonus { get; set; }

        public ConsumeRequest()
        {
        }
    }
    public class ConsumeSkuCModel
    {

        /**
         * 商品名称
         */
        //商品名称
        public string goodsName;


        /**
         * sku编号
         */
        //sku编号
        public string skuNumber;


        /**
         * 商品类别
         */
        //商品类别
        public string goodsType;


        /**
         * 商品单价
         */
        //商品单价
        public double goodsUnitCost;


        /**
         * 数量
         */
        //数量
        public double goodsNumber;


        /**
         * 总价（原价）
         */
        //总价（原价）
        public double goodsTotalPrice;

        /**
         * 优惠金额
         */
        //优惠金额
        public double discountsAmount;


        /**
         * 应付金额
         */
        //应付金额
        public double dealWithAmount;
        /**
    * 备注
    */
        public string remark;
    }

    public class ConsumePromotionCModel
    {
        /// <summary>
        /// 优惠类型
        /// </summary>
        //优惠类型
        public int promotionType;
        /// <summary>
        /// 优惠规则编码
        /// </summary>
        //优惠规则编码
        public string ruleNo;
        /// <summary>
        /// 优惠码
        /// </summary>
        //优惠码
        public string no;
        /// <summary>
        /// 优惠说明
        /// </summary>
        //优惠说明
        public string desc;
        /// <summary>
        /// 优惠金额
        /// </summary>
        //优惠金额
        public double amount;
    }
    public class ConsumePayCModel
    {
        /// <summary>
        /// 支付方式
        /// </summary>
        //支付方式
        public int PayType;
        /// <summary>
        ///支付金额
        /// </summary>
        //支付金额
        public double Amount;
        /// <summary>
        /// 支付单号
        /// </summary>
        //支付单号
        public string PayNo;
    }
    public class ExternalSystemDetail
    {
        /// <summary>
        /// 外部系统类型
        /// </summary>
        public int externalsystemtype;
        /// <summary>
        /// 外部系统标签
        /// </summary>
        public List<string> externalTag;
    }

    public class ExchangeRateItemCModel
    {
        /// <summary>
        /// 源货币代码（如 USD, CNY, EUR 等）
        /// </summary>
        public int sourceCurrency;

        /// <summary>
        /// 目标货币代码（如 USD, CNY, EUR 等）
        /// </summary>
        public int targetCurrency;

        /// <summary>
        /// 固定换算汇率（例如 1 USD = 6.5 CNY）
        /// </summary>
        public decimal exchangeRate;

        /// <summary>
        /// 反向固定换算汇率（例如 1 CNY = 0.1538 USD）
        /// </summary>
        public decimal revExchangeRate;
    }

    /// <summary>
    /// 积分变更 出参
    /// </summary>
    public class ConsumeResponse
    {
        /**
     * 项目ID
     */
        //项目ID
        public long projectID;

        /**
         * 商户ID
         */
        //商户ID
        public long shopID;

        /**
         * 获得积分
         */
        //获得积分
        public double bonus;

        /**
         * 当前可用积分
         */
        //当前可用积分
        public double curBonus;

        /**
         * 历史总积分
         */
        //历史总积分
        public double totalBonus;
        /**
     * 基础消费积分
     */
        //基础消费积分
        public double basicConsumeBonus;

        /**
         * 备注信息
         */
        //备注信息
        public string remark;

        /**
         * 记录创建时间
         */
        //记录创建时间
        public DateTime createTime;

        /**
         * 交易ID
         */
        //交易ID
        public string tradeID;

        /**
         * 卡级Id
         */
        //卡级Id
        public long cardTypeId;
    }

    /// <summary>
    /// 消费积分作废 入参
    /// </summary>
    public class ConsumeDiscardRequest : BaseRequest
    {
        /// <summary>
        /// 强流水号方式 SerialNumberStrong和SerialNumberWeak选填一个
        /// </summary>
        public SerialNumberStrong serialNumberStrong;

        /// <summary>
        /// 弱流水号方式 SerialNumberStrong和SerialNumberWeak选填一个
        /// </summary>
        public SerialNumberWeakNew serialNumberWeak;

        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId;

        /// <summary>
        /// 作废原因
        /// </summary>
        public string discardRemark;

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long operatorId;

        /// <summary>
        /// 修改人
        /// </summary>
        public string operatorName;

        public ConsumeDiscardRequest()
        {
        }
    }
}
