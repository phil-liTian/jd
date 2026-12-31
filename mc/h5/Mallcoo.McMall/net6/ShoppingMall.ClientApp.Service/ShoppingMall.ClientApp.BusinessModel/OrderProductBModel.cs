using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel
{
    public class OrderProductBModel
    {
        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 购买数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 规格值Ids | 2,3
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 运输方式（1：快递、2：EMS、3：平邮）
        /// </summary>
        public TransportFormType? TransportFormType { get; set; }

        /// <summary>
        /// 发货方式方式（1：自提、2：物流）
        /// </summary>
        public DeliverType DeliverType { get; set; }
    }
}
