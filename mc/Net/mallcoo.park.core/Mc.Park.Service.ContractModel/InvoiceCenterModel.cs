using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class InvoiceCenterModel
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
        /// 发票中心订单号
        /// </summary>
        public string InvoiceOrderNo { get; set; }

        /// <summary>
        /// 发票金额
        /// </summary>
        public double Price { get; set; }

        /// <summary>
        /// 申请人ID
        /// </summary>
        public long ApplicantID { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public string CreateTime { get; set; }
        /// <summary>
        /// 业务订单号
        /// </summary>
        public string BusinessOrderNo { get; set; }
        /// <summary>
        /// 发票中心返回调整地址
        /// </summary>
        public string ReturnUrl { get; set; }
    }

    public class GetInvoiceCenterRequest : RequestModel, ISearchKey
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
        /// 发票中心回调地址
        /// </summary>
        public string ReturnUrl { get; set; }
        /// <summary>
        /// 用户UID
        /// </summary>
        public long UID { get; set; }
        
        /// <summary>
        /// 是否是分车场开票
        /// </summary>
        public long IsPark { get; set; }

        /// <summary>
        /// 业务编号
        /// </summary>
        public List<long> PkIds { get; set; }
        
        /// <summary>
        /// 未登录用户标识
        /// </summary>
        public string UUID { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{InvoiceID}_{UID}";
        }
    }

    public class GetInvoiceCenterResponse : ResponseModel<InvoiceCenterModel>
    {

    }

    public class GetInvoiceCenterListRequest : RequestModel
    {
        public long MallID { get; set; }
    }

    public class GetInvoiceCenterListResponse : ResponseModel<List<InvoiceCenterModel>>
    {

    }
}
