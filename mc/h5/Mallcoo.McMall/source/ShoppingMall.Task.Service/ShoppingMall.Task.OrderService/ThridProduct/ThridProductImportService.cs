using Mc.HF.ContractModels;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ThridProduct
{
    /// <summary>
    /// 第三方商品导入
    /// </summary>
    public abstract class ThridProductImportService
    {
        private JDProductImportTaskRepository JDProductImportTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<JDProductImportTaskRepository>();


        /// <summary>
        /// 商品导入
        /// </summary>
        /// <param name="task"></param>
        /// <param name="tradeId"></param>
        /// <returns></returns>
        public abstract Task<JobResponse<string>> Import(JDProductImportTask task, string tradeId);

        /// <summary>
        /// 更细任务
        /// </summary>
        /// <param name="task"></param>
        /// <param name="isSucessed"></param>
        public void UpdateTask(JDProductImportTask task, bool isSucessed,string msg="")
        {
            JDProductImportTaskRep.UpdateOne(x => x.ID == task.ID, u => u
                .Set(x => x.ImportJDProductStatus, isSucessed ? ImportJDProductStatus.Completed : ImportJDProductStatus.Failed)
                .Inc(x => x.ExcuteCount, 1).Set(x=>x.Message,msg));
        }
    }
}
