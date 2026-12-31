using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.OpenService.Repository
{
    /// <summary>
    /// 自动退支付任务（已有退款单的情况下， 自动退支付） 仓储
    /// </summary>
    public class AutoRefundPayTaskRepository : ShoppingMallBaseRepository_Mongo<AutoRefundPayTask, string>
    {

    }
}
