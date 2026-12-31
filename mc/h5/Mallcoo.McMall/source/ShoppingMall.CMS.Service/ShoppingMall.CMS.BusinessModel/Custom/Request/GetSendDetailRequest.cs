using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 订单发货信息
    /// </summary>
    public class GetSendDetailRequest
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
    }

    /// <summary>
    /// 快递单号信息
    /// </summary>
    public class WaybillNoDTO
    {
        /// <summary>
        ///  快递公司Id
        /// </summary>
        public long ExpressCompanyID { get; set; }

        /// <summary>
        /// 快递编号
        /// </summary>
        public string ExpressNo { get; set; }
    }
}
