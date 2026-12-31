using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Custom
{
    /// <summary>
    /// 转库单状态变更任务
    /// </summary>
    public class TransferStatusTaskRepository:ShoppingMallCustomBaseRep_Mongo<CustomTransferStatusTask, long>
    {

    }
}
