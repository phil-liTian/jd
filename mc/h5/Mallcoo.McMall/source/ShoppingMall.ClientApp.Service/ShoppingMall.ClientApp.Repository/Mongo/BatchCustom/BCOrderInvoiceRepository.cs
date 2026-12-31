using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.BatchCustom
{
    /// <summary>
    /// 批量定制交易单拓展表
    /// </summary>
    public class BCOrderInvoiceRepository : ShoppingMallCustomBaseRep_Mongo<BCOrderInvoice, long>
    {
    }
}
