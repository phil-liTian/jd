using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General.Respository
{
    /// <summary>
    /// 开票任务
    /// </summary>
    public class InvoiceTaskCommonRepository : ShoppingMallBaseRepository_Mongo<InvoiceTask, long>
    {
    }
}
