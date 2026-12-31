using EntityFramework.Repository;
using ShoppingMall.Entity.Custom.YOD;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.EF.YOD
{
    /// <summary>
    /// 电商订单支付用户信息（仅分销使用）
    /// </summary>
    public class DrpShopPayRepository : EFRepository<DrpShopPay, long>
    {
        public DrpShopPayRepository(DbContext context)
     : base(context)
        { }
    }
}
