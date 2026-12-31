using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.BatchCustom
{
    /// <summary>
    /// 分销发票信息生成任务
    /// </summary>
    public class DrpInvoiceCreateTaskRepository : ShoppingMallCustomBaseRep_Mongo<DrpInvoiceCreateTask, long>
    {
    }
}
