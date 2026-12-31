using Mc.PayCenter.Enum.CustomDeclare;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.CustomDeclare
{

    /// <summary>
    /// 报关单流水
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CustomDeclareOrderFlow : IEntity<String>
    {

        /// <summary>
        /// 主键Key
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 商户系统内部订单号，要求32个字符内，只能是数字、大小写字母_-|*@ ，且在同一个商户号下唯一。
        /// </summary>
        public string CombineOrderId { get; set; }
        /// <summary>
        /// 支付中心订单号
        /// </summary>
        public string PayOrderId { get; set; }

        /// <summary>
        /// 业务订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 第三方支付单号
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        /// 支付中心报关单号
        /// </summary>
        public string CustomDeclareOrderId { get; set; }

        /// <summary>
        /// 渠道报关单号
        /// </summary>
        public string ChannelCustomDeclareOrderId { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 应用类型（交易中心）
        /// </summary>
        public int PayTarget { get; set; }

        /// <summary>
        /// 微信分配的公众账号ID
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 微信支付分配的商户号
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// 海关
        /// </summary>
        public string Customs { get; set; }

        /// <summary>
        /// 商户在海关登记的备案号，customs非NO，此参数必填
        /// </summary>
        public string MchCustomNo { get; set; }

        /// <summary>
        /// 微信支付订单支付时使用的币种，暂只支持人民币CNY,如有拆单则必传
        /// </summary>
        public string FeeType { get; set; }

        /// <summary>
        /// 子订单金额，以分为单位，不能超过原订单金额，order_fee=transport_fee+product_fee（应付金额=物流费+商品价格），如有拆单则必传
        /// </summary>
        public int OrderFee { get; set; }

        /// <summary>
        /// 物流费用，以分为单位，如有拆单则必传
        /// </summary>
        public int TransportFee { get; set; }

        /// <summary>
        /// 商品费用，以分为单位，如有拆单则必传
        /// </summary>
        public int ProductFee { get; set; }

        /// <summary>
        /// 请传固定值IDCARD,暂只支持大陆身份证。
        /// </summary>
        public string CertType { get; set; }

        /// <summary>
        /// 用户大陆身份证号，尾号为字母X的身份证号，请大写字母X
        /// </summary>
        public string CertId { get; set; }

        /// <summary>
        /// 用户姓名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 验核机构包括：1:银联-UNIONPAY,2: 网联-NETSUNION,3:其他-OTHERS(如余额支付，零钱通支付等)
        /// </summary>
        public VerifyDepartmentType VerifyDepartmentType { get; set; }

        /// <summary>
        /// 交易流水号，来自验核机构，如银联记录的交易流水号，供商户报备海关
        /// </summary>
        public string VerifyDepartmenTradeId { get; set; }

        /// <summary>
        /// 报关结果
        /// </summary>
        public string Result { get; set; }
        /// <summary>
        /// 错误原因
        /// </summary>
        public string ErrMsg { get; set; }
        /// <summary>
        ///请求信息
        /// </summary>
        public string RequestInfo { get; set; }

        /// <summary>
        /// 响应信息
        /// </summary>
        public string ResponseInfo { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
