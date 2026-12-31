using EntityFramework.Repository;
using Mallcoo.Lib.Enum;
using ShoppingMall.Entity;
using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository
{
    /// <summary>
    /// 批量定制订单明细
    /// </summary>
    public class BatchCustomOrderDetailRepository : EFRepository<BatchCustomOrderDetail, long>
    {
        public BatchCustomOrderDetailRepository(DbContext context) : base(context)
        { }

    }
}
