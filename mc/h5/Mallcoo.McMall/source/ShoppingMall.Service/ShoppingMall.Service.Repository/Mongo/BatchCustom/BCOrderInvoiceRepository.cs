using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo.BatchCustom
{
    /// <summary>
    /// 批量定制交易单发票信息表
    /// </summary>
    public class BCOrderInvoiceRepository : ShoppingMallCustomBaseRep_Mongo<BCOrderInvoice, long>
    {
    }
}
