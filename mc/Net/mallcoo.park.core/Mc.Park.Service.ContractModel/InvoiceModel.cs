using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    /// <summary>
    /// 发票
    /// </summary>
    public class InvoiceModel
    {
        /// <summary>
        /// 发票记录ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单ID 列表
        /// </summary>
        public List<long> OrderIDs { get; set; }

        /// <summary>
        /// 订单编号 列表
        /// </summary>
        public List<string> OrderNos { get; set; }

        /// <summary>
        /// 验证码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 发票金额
        /// </summary>
        public double Price { get; set; }

        /// <summary>
        /// 是否领取过发票
        /// </summary>
        public bool IsGetInvoice { get; set; }

        /// <summary>
        /// 申请人ID
        /// </summary>
        public long ApplicantID { get; set; }

        /// <summary>
        /// 申请人手机号
        /// </summary>
        public string ApplicantMobile { get; set; }

        /// <summary>
        /// 申请人卡号
        /// </summary>
        public string ApplicantCardNo { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public string CreateTime { get; set; }

        /// <summary>
        /// 拿发票时间
        /// </summary>
        public string GetInvoiceTime { get; set; }

        /// <summary>
        /// 经办人id
        /// </summary>
        public long OperatorID { get; set; }

        /// <summary>
        /// 经办人
        /// </summary>
        public string Operator { get; set; }

        /// <summary>
        /// 服务台联系电话
        /// </summary>
        public string Tel { get; set; }

        /// <summary>
        /// 发票说明
        /// </summary>
        public string InvoiceIntro { get; set; }
    }

    public class GetInvoiceRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 发票记录ID
        /// </summary>
        public string InvoiceID { get; set; }

        /// <summary>
        /// 订单列表
        /// </summary>
        public List<long> OrderIDs { get; set; }

        /// <summary>
        /// 发票编码
        /// </summary>
        public string InvoiceOrderNo { get; set; }

        /// <summary>
        /// 未登录用户标识
        /// </summary>
        public string UUID { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{InvoiceID}";
        }
    }

    public class GetInvoiceResponse : ResponseModel<InvoiceModel>
    {

    }

    public class GetInvoiceListRequest : RequestModel
    {
        public long MallID { get; set; }

        public string UUID { get; set; }
    }

    public class GetInvoiceListResponse : ResponseModel<List<InvoiceModel>>
    {

    }


    public class InvoiceCenterNotifyRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 发票中心订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 发票中心Log事件(7,8,9 | 出票成功,出票失败,开票超时)
        /// </summary>
        public int LogEvent { get; set; }

        /// <summary>
        ///   * 开票状态 1：预下单成功，-1：预下单超时，-4：申请失败，* 2：开票中，-2：开票超时，3：开票成功，-3:开票失败
        /// </summary>
        public int InvoiceStatus { get; set; }

        public string GetSearchKey()
        {
            return $"{OrderNo}";
        }
    }

    public class InvoiceCenterNotifyResponse : ResponseModel<string>
    { }


}
