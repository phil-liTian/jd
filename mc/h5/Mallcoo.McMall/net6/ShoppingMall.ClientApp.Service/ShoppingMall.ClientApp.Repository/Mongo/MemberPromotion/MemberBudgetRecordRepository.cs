using ShoppingMall.Entity;
using ShoppingMall.Entity.MemberPromotion;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.MemberPromotion
{
    /// <summary>
    /// 会员权益预算扣减记录
    /// </summary>
    public class MemberBudgetRecordRepository : ShoppingMallBaseRepository_Mongo<MemberBudgetRecord, long>
    {
    }
}
