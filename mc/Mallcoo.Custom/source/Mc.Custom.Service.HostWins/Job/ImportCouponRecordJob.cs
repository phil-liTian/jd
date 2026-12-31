using Mc.Custom.Entity.Coupons;
using Mc.Custom.MP.Repository;
using MongoDB.Repository;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Service.HostWins.Job
{
    public class ImportCouponRecordJob : IJob
    {
        private static bool IsRunTask = false;
        private static ImportTempRecordRepository<BasicCouponInfo> importTempRecordRepository => RepositoryContainer.Resolve<ImportTempRecordRepository<BasicCouponInfo>>();
        private string updator = "定制站点服务";
        private long updatorID = 0;

        public void Execute(IJobExecutionContext context)
        {
            Action ac = async () =>
            {
                try
                {
                    await ExecuteAsync(context);
                }
                catch (Exception ex)
                {
                    Mc.Util.LocalLog.GetInstance.LogError(ex.Message, ex);
                }
            };
            ac.Invoke();
        }

        private async Task ExecuteAsync(IJobExecutionContext context)
        {
            if (IsRunTask == false)
            {
                IsRunTask = true;
                //获取待导入数据
                var importDatas = await importTempRecordRepository.GetTaskListAsync("XYTGHGiftCouponRecord_MallcooCoupon", 20);
                while (importDatas != null && importDatas.Count > 0)
                {
                    List<Task> tasks = new List<Task>();
                    try
                    {
                        foreach (var item in importDatas)
                        {
                            var task = Mc.Custom.Client.APIClient.GetInstance.CustomCouponRecordImport(new ClientApp.Service.ContractModel.Import.BaseImportRequest()
                            {
                                ID = item.ID
                            });
                            tasks.Add(task);
                        }
                        await Task.WhenAll(tasks.ToArray());
                    }
                    catch (Exception ex)
                    {
                        Mc.Util.LocalLog.GetInstance.LogError("兴业太古汇券记录导入: " + ex.Message, ex);
                    }
                    importDatas = await importTempRecordRepository.GetTaskListAsync("XYTGHGiftCouponRecord_MallcooCoupon", 20);
                }
                IsRunTask = false;
            }
        }
    }
}
