using EntityFramework.Repository;
using ShoppingMall.Entity.BatchCustom;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository
{
    /// <summary>
    /// 分销开票表
    /// </summary>
    public class DrpShopInvoiceRepository : EFRepository<DrpShopInvoice, long>
    {
        public DrpShopInvoiceRepository(DbContext context)
         : base(context)
        {

        }
    }
}
