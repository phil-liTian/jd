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
    /// 发票基础配置
    /// </summary>
    public class InvoiceConfigRepo : InvoiceCenterBaseRepository_Mongo<InvoiceConfig, long>
    {

    }
}
