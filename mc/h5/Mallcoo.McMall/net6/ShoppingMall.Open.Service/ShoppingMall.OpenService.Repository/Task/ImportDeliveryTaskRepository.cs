using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.OpenService.Repository.Task
{
    /// <summary>
    /// 异步发货任务表 仓储
    /// </summary>
    public class ImportDeliveryTaskRepository : ShoppingMallBaseRepository_Mongo<ImportDeliveryTask, string>
    {
        /// <summary>
        /// 新增一条任务数据
        /// </summary>
        /// <param name="entity"></param>
        public void Add(ImportDeliveryTask entity)
        {
            Insert(entity);
        }
    }
}
