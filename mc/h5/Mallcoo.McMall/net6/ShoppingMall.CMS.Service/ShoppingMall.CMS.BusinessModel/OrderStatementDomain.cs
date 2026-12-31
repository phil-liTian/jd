using Mall.Entity;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Service.ContractModel;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 对账导出Domain
    /// </summary>
    public class OrderStatementDomain
    {
        //public List<StatementRoot> StatementRoots { get; set; }

        //public List<ShopInfoModel> Shops { get; set; }

        public List<ShopOrderRoot> ShopOrderRoots { get; set; }

        public int OrderCount { get; set; }

        /// <summary>
        /// //用于记录因合单自动补全的订单ID，不再继续查询
        /// </summary>
        public List<long> DupOrderIds { get; set; }

        public OrderStatementDomain()
        {
            //this.StatementRoots = new List<StatementRoot>();
            //this.Shops=new List<ShopInfoModel>();

            this.ShopOrderRoots = new List<ShopOrderRoot>();
        }
    }

    public class ShopOrderRoot
    {
        public string TradeRebateNo { get; set; }

        public string MallName { get; set; }

        public string ShopName { get; set; }

        public string ShopCode { get; set; }

        /// <summary>
        /// 支付单编号
        /// </summary>
        public string PayOrderID { get; set; }

        /// <summary>
        /// 第三方交易单号
        /// </summary>
        public string TransactionID { get; set; }

        /// <summary>
        /// 支付时间
        /// </summary>
        public string PayDateTime { get; set; }

        public List<StatementRoot> StatementRoots { get; set; }

        public ShopOrderRoot()
        {
            StatementRoots = new List<StatementRoot>();
        }

    }

    /// <summary>
    /// 单个订单明细
    /// </summary>
    public class StatementRoot
    {
        public Order Order { get; set; }

        //public OrderTrade OrderTrade { get; set; }
        

        public List<OrderDetail> OrderDetails { get; set; }
             
        public List<ReturnOrder> ReturnOrders { get; set; }


        public StatementRoot()
        {
            this.OrderDetails = new List<OrderDetail>();
            this.ReturnOrders = new List<ReturnOrder>();
        }
    }
}
