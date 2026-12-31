using Mc.CatCoupon.Job.Repository;
using Mc.CatCoupon.Util;
using Mc.Mall.Enum;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.CatCoupon.Job
{
    /// <summary>
    /// 统一导出服务 Service
    /// </summary>
    public class ExportUnificationService
    {
        #region GetInstance
        private static Lazy<ExportUnificationService> _lazy = new Lazy<ExportUnificationService>(() => { return new ExportUnificationService(); });
        public static ExportUnificationService GetInstance
        {
            get { return _lazy.Value; }
        }
        private ExportUnificationService() { }
        #endregion

        #region Repository Init
        /// <summary>
        /// 用户导出任务表仓储
        /// </summary>
        private ExportExcelRespository ExportTaskRep
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<ExportExcelRespository>(); }
        }
        #endregion

        //多线程处理配置
        readonly ParallelOptions parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = 2 };


        /// <summary>
        /// 需要调用的业务集合
        /// </summary>
        private readonly static List<IExportService> callList = ObjectFactory.GetInsByInterface<IExportService>();

        /// <summary>
        /// 处理任务
        /// </summary>
        /// <returns></returns>
        public async Task HandleTask()
        {
            //查询出排队中的记录导出任务
            var uetTaskList = await ExportTaskRep.GetListAsync(p => (p.ExportExcelType == Mall.Enum.ExportExcelType.CatSendVoucherList || p.ExportExcelType == Mall.Enum.ExportExcelType.OpRecordList || p.ExportExcelType == Mall.Enum.ExportExcelType.RecordList) && p.ExportExcelStatus == ExportExcelStatus.Queue);
            if (uetTaskList == null || uetTaskList.Count == 0) { return; }

            foreach (var task in uetTaskList)
            {
                //调用对应业务去处理导出
                Parallel.ForEach(callList, parallelOptions, async call =>
                {
                    await call.Export(task);
                });
            }
        }
    }
}
