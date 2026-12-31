using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.CQRing.Request
{
    /// <summary>
    /// 重庆光环发货接口
    /// </summary>
    public class CQRingOrderDeliverRequest : BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 物流信息
        /// </summary>
        public List<CQRingLogisticsDTO> LogisticsList { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string Operator { get; set; }

        /// <summary>
        /// 操作人 id
        /// </summary>
        public long OperatorId { get; set; }
    }

    public class CQRingLogisticsDTO
    {
        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 发货公司编号
        /// </summary>
        public string DeliveryCompanyCode { get; set; }

        /// <summary>
        /// 发货公司名称
        /// </summary>
        public string DeliveryCompanyName { get; set; }

        /// <summary>
        /// 物流单号
        /// </summary>
        public string DeliveryOrderNo { get; set; }


        /// <summary>
        /// 发货时间  格式：yyyy-MM-ddHH:mm:ss
        /// </summary>
        public DateTime DeliveryTime { get; set; }
    }
}
