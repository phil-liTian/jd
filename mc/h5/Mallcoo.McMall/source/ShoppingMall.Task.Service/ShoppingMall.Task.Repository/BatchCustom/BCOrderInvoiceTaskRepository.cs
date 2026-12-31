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
    /// 批量下单开票任务
    /// </summary>
    public class BCOrderInvoiceTaskRepository : ShoppingMallCustomBaseRep_Mongo<BCOrderInvoiceTask, long>
    {
        public void SaveTask(BCOrderInvoiceTask entity)
        {
            try
            {
                this.Insert(entity);
            }
            catch (Exception ex)
            {

            }
        }

        /// <summary>
        /// 获取可执行任务
        /// </summary>
        /// <param name="count"></param>
        /// <returns></returns>
        public List<BCOrderInvoiceTask> GetTasks(int count,int maxExecuteCount) {
            var startTime = DateTime.Now.AddDays(-10);
            var filter = Filter.Where(x => x.Status == Mallcoo.Lib.Enum.Status.Normal&&x.ExecuteCount< maxExecuteCount && x.ExecuteTime>= startTime && x.ExecuteTime < DateTime.Now);
            var sort = Sort.Ascending(x => x.ExecuteTime);
            return this.GetList(filter: filter, sort: sort);
        }
    }
}
