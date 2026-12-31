using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Custom.request
{
    /// <summary>
    /// 发货接口
    /// </summary>
    public class CustomSendRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 定制单ID
        /// </summary>
        public long COrderID { get; set; }

        /// <summary>
        /// 酒窖发货明细ID 
        /// </summary>
        public long? CellarDeliveryDetailID { get; set; }

        /// <summary>
        /// 快递单号信息
        /// </summary>
        public List<WaybillNoDTO> WaybillNoList { get; set; }


        /// <summary>
        /// 操作人id
        /// </summary>
        public long OperatorID { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string Operator { get; set; }
    }

    /// <summary>
    /// 快递单号信息
    /// </summary>
    public class WaybillNoDTO
    {
        /// <summary>
        ///  快递公司Id
        /// </summary>
        public string ExpressComCode { get; set; }

        /// <summary>
        /// 快递编号
        /// </summary>
        public string ExpressNo { get; set; }
    }
}
