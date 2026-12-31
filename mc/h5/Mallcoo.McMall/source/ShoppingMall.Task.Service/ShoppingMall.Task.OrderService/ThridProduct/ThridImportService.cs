using Mc.HF.ContractModels;
using ShoppingMall.Entity;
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
    public class ThridImportService
    {

        #region GetInstance

        private static Lazy<ThridImportService> _instance = new Lazy<ThridImportService>(() => new ThridImportService());
        public static ThridImportService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储
        private JDProductImportTaskRepository JDProductImportTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<JDProductImportTaskRepository>();
        #endregion


        /// <summary>
        /// 第三方商品导入【公共层】
        /// </summary>
        /// <param name="source3TP"></param>
        /// <returns></returns>
        public async Task<JobResponse<string>> ImportProductByPCL(int source3TP)
        {
            return await ImportProductBy(source3TP, 1);
        }

        /// <summary>
        /// 第三方商品导入【商场层】
        /// </summary>
        /// <param name="source3TP"></param>
        /// <returns></returns>
        public async Task<JobResponse<string>> ImportProductByMall(int source3TP)
        {
            return await ImportProductBy(source3TP, 2);
        }

        /// <summary>
        /// 第三方商品导入
        /// </summary>
        /// <param name="source3TP">第三方商品渠道类型</param>
        /// <param name="type">导入层级类型（1：公共层，2：商场层）</param>
        /// <returns></returns>
        private async Task<JobResponse<string>> ImportProductBy(int source3TP, int type = 1)
        {
            JDProductImportTask findOneImportTask = FindOneImportTask(source3TP, type);
            if (findOneImportTask == null) return JobResponse<string>.Ok("暂无可执行任务");
            var service = ThridImportFactory.GetInstance.GetService(findOneImportTask.ProductSource3TP);
            if (service == null)
            {
                JobResponse<string>.Bad("商品类型不支持");
            }
            JDProductImportTaskRep.UpdateTaskProcessing(findOneImportTask.ID);
            string tradeId = Loger.GetInstance.GetTraceId();
            try
            {
                return await service.Import(findOneImportTask, tradeId);
            }
            catch (Exception ex)
            {
                return JobResponse<string>.Bad(ex.Message);
            }
        }

        /// <summary>
        /// 获取一条待处理任务
        /// </summary>
        /// <param name="source3TP"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        private JDProductImportTask FindOneImportTask(int source3TP, int type)
        {
            JDProductImportTask findOneImportTask;
            if (type == 1)
            {
                //公共层
                findOneImportTask = JDProductImportTaskRep.GetOneToProcess((Enum.ProductSource3TP)source3TP);
            }
            else
            {
                //商场层
                findOneImportTask = JDProductImportTaskRep.GetOneToProcessByMall((Enum.ProductSource3TP)source3TP);
            }

            return findOneImportTask;
        }
    }
}
