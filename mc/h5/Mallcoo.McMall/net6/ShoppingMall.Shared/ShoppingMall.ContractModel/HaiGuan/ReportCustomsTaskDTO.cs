using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.HaiGuan
{
    /// <summary>
    /// 报关数据
    /// </summary>
    public class ReportCustomsTaskDTO
    {
        /// <summary>
        /// 任务ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>

        /// <summary>
        /// 订单No（Order.OrderNo）
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 海关发起请求时，平台接收的会话ID。
        /// </summary>
        public string SessionID { get; set; }

        /// <summary>
        /// 调用时的系统时间(两分钟时间内)
        /// </summary>
        public DateTime ServiceTime { get; set; }

        /// <summary>
        /// 支付原始数据表头 
        /// </summary>
        public PayExchangeInfoHeadDTO PayExchangeInfoHead { get; set; }

        /// <summary>
        /// 支付原始数据表体
        /// </summary>
        public List<PayExchangeInfoDTO> PayExchangeInfoList { get; set; }
    }

    /// <summary>
    /// 支付原始数据表头
    /// </summary>
    public class PayExchangeInfoHeadDTO {
        /// <summary>
        /// 企业系统生成36位唯一序号（英文字母大写）
        /// </summary>
        public string Guid { get; set; }

        /// <summary>
        /// 跨境电商平台企业向支付企业发送的原始信息
        /// </summary>
        public string InitalRequest { get; set; }

        /// <summary>
        /// 支付企业向跨境电商平台企业反馈的原始信息
        /// </summary>
        public string InitalResponse { get; set; }

        /// <summary>
        /// 电商平台代码-电商平台的海关注册登记编号
        /// </summary>
        public string EbpCode { get; set; }

        /// <summary>
        /// 支付企业代码-支付企业的海关注册登记编号
        /// </summary>
        public string PayCode { get; set; }

        /// <summary>
        /// 交易流水号-交易唯一编号（可在央行认可的机构验证）
        /// </summary>
        public string PayTransactionId { get; set; }

        /// <summary>
        /// 交易金额- 实际交易金额
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// 币制-实际交易币制（海关编码）
        /// </summary>
        public string Currency { get; set; }

        /// <summary>
        /// 验核机构-1-银联 2-网联 3-其他
        /// </summary>
        public string VerDept { get; set; }

        /// <summary>
        /// 交易成功时间- 交易支付时间 时间戳
        /// </summary>
        public string TradingTime { get; set; }
    }

    /// <summary>
    /// 支付原始数据表体
    /// </summary>
    public class PayExchangeInfoDTO {
        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 商品信息
        /// </summary>
        public List<GoodsDTO> GoodsInfo { get; set; }

        /// <summary>
        /// 收款账号
        /// </summary>
        public string RecpAccount { get; set; }

        /// <summary>
        /// 收款企业代码
        /// </summary>
        public string RecpCode { get; set; }

        /// <summary>
        /// 收款企业名称
        /// </summary>
        public string RecpName { get; set; }
    }

    /// <summary>
    /// 商品信息
    /// </summary>
    public class GoodsDTO {
        /// <summary>
        /// 商品名称
        /// </summary>
        public string GName { get; set; }

        /// <summary>
        /// 商品展示链接地址
        /// </summary>
        public string ItemLink { get; set; }
    }
}
