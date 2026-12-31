using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 订单券自动过期退款任务
    /// </summary>
    public class CouponAutoRefundTaskRepository : ShoppingMallBaseRepository_Mongo<CouponAutoRefundTask, long>
    {
    }
}
