using Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class OrderUpdate
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        public long OrderID { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        public List<OrderSend> OrderSend { get; set; }

        public void Vaild()
        {
            if (this.OrderID <= 0)
            {
                throw new Exception("订单编号不存在");
            }
        }
    }

    /// <summary>
    /// 发货后，变更运单号码
    /// </summary>
    public class OrderUpdateExpress
    {

        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商場ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 原物流信息
        /// </summary>
        public long OldExpressID { get; set; }

        /// <summary>
        /// 新物流信息
        /// </summary>
        public OrderSend NewOrderSend { get; set; }

        public void Vaild()
        {
            if (this.OrderID <= 0)
            {
                throw new Exception("订单编号不存在");
            }

            if (this.OldExpressID<=0)
            {
                throw new Exception("原物流信息异常");
            }

            if (NewOrderSend == null || NewOrderSend.ExpressCompanyID <= 0 || string.IsNullOrEmpty(NewOrderSend.ExpressNo))
            {
                throw new Exception("新物流信息异常");
            }

        }
    }
}
