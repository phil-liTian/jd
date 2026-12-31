using MongoDB.Driver;
using ShoppingMall.Entity.Custom.CustomTask;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB.Custom
{
    /// <summary>
    /// 定制订单来源任务
    /// </summary>
    public class CustomOrderSourceTaskRepository : ShoppingMallCustomBaseRep_Mongo<CustomOrderSourceTask, long>
    {
        public void UpdateTask(long mallId,long id) {
            UpdateMany(x => x.MallID == mallId&&x.ID>=id, x => x.Set(t => t.ExecuteTime, DateTime.Now).Set(t=>t.ExecuteStatus,Enum.Custom.ExecuteStatusEnum.WaitExecute));
        }
    }
}
