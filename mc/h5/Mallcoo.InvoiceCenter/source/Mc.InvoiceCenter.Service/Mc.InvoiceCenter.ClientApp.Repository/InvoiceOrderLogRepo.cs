using Mc.InvoiceCenter.BaseRepository.Mongo;
using Mc.InvoiceCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.ClientApp.Repository
{
    /// <summary>
    /// 发票订单日志
    /// </summary>
    public class InvoiceOrderLogRepo : InvoiceCenterBaseRepository_Mongo<InvoiceOrderLog, long>
    {

    }
}
