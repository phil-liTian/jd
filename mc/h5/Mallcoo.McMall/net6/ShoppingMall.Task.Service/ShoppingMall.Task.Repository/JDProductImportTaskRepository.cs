using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    public class JDProductImportTaskRepository : ShoppingMallBaseRepository_Mongo<JDProductImportTask, string>
    {

        /// <summary>
        /// 获取一条任务去执行（公共层）
        /// </summary>
        /// <returns></returns>
        public JDProductImportTask GetOneToProcess(ProductSource3TP productSource3TP)
        {
            //var task = base.Get("60ed035ad7ab62162cb1a338");

            var task = base.Get(x => x.ProductSource3TP == productSource3TP && x.MallID == 0 && (x.ImportJDProductStatus == Enum.ImportJDProductStatus.Created || (x.ImportJDProductStatus == Enum.ImportJDProductStatus.Failed && x.ExcuteCount < 3)));
            return task;
        }

        /// <summary>
        /// 获取一条任务去执行（商场层，比如福禄商品）
        /// </summary>
        /// <param name="productSource3TP"></param>
        /// <returns></returns>
        public JDProductImportTask GetOneToProcessByMall(ProductSource3TP productSource3TP)
        {
            var task = base.Get(x => x.ProductSource3TP == productSource3TP && x.MallID > 0 && (x.ImportJDProductStatus == Enum.ImportJDProductStatus.Created
            || (x.ImportJDProductStatus == Enum.ImportJDProductStatus.Failed && x.ExcuteCount < 3)));
            return task;
        }

        /// <summary>
        /// 任务改为执行中
        /// </summary>
        /// <param name="id"></param>
        public void UpdateTaskProcessing(string id)
        {
            UpdateOne(x => x.ID == id, u => u.Set(x => x.ImportJDProductStatus, Enum.ImportJDProductStatus.Processing));
        }

        /// <summary>
        ///设置任务状态
        ///执行次数+1
        /// </summary>
        /// <param name="id"></param>
        public void SetImportStatus(string id, List<FailedSku> failedSkuList, string msg = "")
        {
            var task = base.Get(id);
            Enum.ImportJDProductStatus importStatus = Enum.ImportJDProductStatus.Completed;

            if (failedSkuList != null && failedSkuList.Count > 0)
            {
                importStatus = Enum.ImportJDProductStatus.Failed;
            }

            base.UpdateOne(x => x.ID == task.ID, u => u
                .Set(x => x.ImportJDProductStatus, importStatus)
                .Set(x => x.ExcuteCount, task.ExcuteCount + 1)
                .Set(x => x.Message, msg)
                .Set(x => x.FailedSkuList, failedSkuList));
        }

        /// <summary>
        /// 每次开始任务前，清空掉skuID为0的异常信息
        /// </summary>
        /// <param name="id"></param>
        public void ClearSpecfiedFailedSkuList(string id)
        {
            var task = base.Get(id);

            var failedSkuListWhereID0 = task.FailedSkuList.Where(x => x.SkuID != "").ToList();

            base.UpdateOne(x => x.ID == task.ID, u => u.Set(x => x.FailedSkuList, failedSkuListWhereID0));
        }

    }
}
