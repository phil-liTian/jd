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
    /// 报关单
    /// </summary>
    public class CustomDeclareOrder:IEntity<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 业务报关单号
        /// </summary>
        public string CustomDeclareOrderNo { get; set; }
        /// <summary>
        /// 报关流水单号
        /// </summary>
        public string CustomDeclareFlowId { get; set; }

        #region 基础业务字段

        /// <summary>
        /// 微信分配的公众账号ID
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 微信支付分配的商户号
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 商户系统内部订单号，要求32个字符内，只能是数字、大小写字母_-|*@ ，且在同一个商户号下唯一。
        /// </summary>
        public string CombineOrderId { get; set; }

        /// <summary>
        /// 微信支付返回的订单号
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 应用类型（交易中心）
        /// </summary>
        public int PayTarget { get; set; }

        /// <summary>
        /// 海关
        /// </summary>
        public string Customs { get; set; }

        /// <summary>
        /// 商户在海关登记的备案号，customs非NO，此参数必填
        /// </summary>
        public string MchCustomNo { get; set; }

        /// <summary>
        /// 不传，默认是新增 ADD 新增报关申请 MODIFY 修改报关信息
        /// </summary>
        public string ActionType { get; set; }

        //以下字段合单才会有


        /// <summary>
        /// 业务订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 支付订单号
        /// </summary>
        public string PayOrderId { get; set; }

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

        #endregion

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

        #region 报关业务字段

        /// <summary>
        /// 验核机构包括：1:银联-UNIONPAY,2: 网联-NETSUNION,3:其他-OTHERS(如余额支付，零钱通支付等)
        /// </summary>
        public VerifyDepartmentType VerifyDepartmentType { get; set; }

        /// <summary>
        /// 交易流水号，来自验核机构，如银联记录的交易流水号，供商户报备海关
        /// </summary>
        public string VerifyDepartmenTradeId { get; set; }

        /// <summary>
        /// 报关状态
        /// </summary>
        public CustomDeclareOrderState CustomDeclareState { get; set; }

        /// <summary>
        /// 此字段是通信标识，非交易标识，交易是否成功需要查看result_code来判断
        /// </summary>
        public string DeclareResultCode { get; set; }

        /// <summary>
        /// 返回信息，如非空，为错误原因 如：签名失败 等
        /// </summary>
        public string DeclareResultMsg { get; set; }

        /// <summary>
        /// 通知记录，报关不管是成功还是失败都要通知业务系统
        /// </summary>
        public List<NotifyRecord> NotifyRecord { get; set; }

        #endregion

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
    }
}
