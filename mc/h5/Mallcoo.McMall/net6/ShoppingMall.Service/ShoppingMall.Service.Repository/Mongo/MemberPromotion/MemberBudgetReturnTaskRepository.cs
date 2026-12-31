using ShoppingMall.Entity.MemberPromotion;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo.MemberPromotion
{
    /// <summary>
    /// 会员权益预算退款任务
    /// </summary>
    public class MemberBudgetReturnTaskRepository : ShoppingMallBaseRepository_Mongo<MemberBudgetReturnTask, long>
    {
    }
}
