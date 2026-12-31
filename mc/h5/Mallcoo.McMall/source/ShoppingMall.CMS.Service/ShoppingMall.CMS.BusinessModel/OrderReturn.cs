using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 订单退款
    /// </summary>
    public class OrderReturn
    {
        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 退款说明
        /// </summary>
        public string ReturnNote { get; set; }

        /// <summary>
        /// 退款原因
        /// </summary>
        public string ReturnReason { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string ReturnPhoto { get; set; }



        /// <summary>
        /// 退款的订单明细
        /// </summary>
        //public List<OrderDetailReturn> OrderDetailReturns { get; set; }

        public OrderReturn()
        {
            //this.OrderDetailReturns = new List<OrderDetailReturn>();
        }
    }


    public class OrderDetailReturn
    {
        /// <summary>
        ///  产品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 退的数量
        /// </summary>
        public int Count { get; set; }

    }
}
