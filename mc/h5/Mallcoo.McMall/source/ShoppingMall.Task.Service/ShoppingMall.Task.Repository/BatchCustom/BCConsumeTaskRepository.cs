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
    /// 批量定制 消费积分任务
    /// </summary>
    public class BCConsumeTaskRepository : ShoppingMallCustomBaseRep_Mongo<BatchCustomConsumeTask, long>
    {
    }
}
