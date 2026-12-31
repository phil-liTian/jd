using ShoppingMall.Entity;
using ShoppingMall.Entity.Other;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMallService.Business.Model
{
    /// <summary>
    /// 添加退款申请单
    /// </summary>
    public class AddRefundOrderBModel
    {
        public OrderTrade OrderTrade { get; set; }

        public Order Order { get; set; }

        public OrderDetail OrderDetail { get; set; }

        public ReturnOrder ReturnOrder { get; set; }

        public OrderDetail ReturnOrderDetail { get; set; }

        public bool IsReturnPostFee { get; set; }

        public ShopShowConfig Shop { get; set; }


    }
}
