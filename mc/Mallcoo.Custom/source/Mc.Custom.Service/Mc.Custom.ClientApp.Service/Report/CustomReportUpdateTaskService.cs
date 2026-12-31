using Mc.Custom.Entity.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.Report
{
    /// <summary>
    /// 定制报表更新任务
    /// </summary>
    public class CustomReportUpdateTaskService
    {
        Repository.Report.CustomReportUpdateTaskRepo customReportUpdateTaskRepo => MongoDB.Repository.RepositoryContainer.Resolve<Repository.Report.CustomReportUpdateTaskRepo>();

        /// <summary>
        /// 处理报表任务
        /// </summary>
        /// <returns></returns>
        public async Task RunReportTask(Func<CustomReportUpdateTask, Task<bool>> taskFunc)
        {
            //循环获取任务列表然后处理。
            int size = 10;
            int getSize = 0;
            do
            {
                //获取任务列表
                var taskList = await customReportUpdateTaskRepo.GetListAsync(filterExp: o => o.IsFail == false, sortExp: o => o.ID, limit: size);
                if (taskList == null)
                {
                    getSize = 0;
                }
                else
                {
                    getSize = taskList.Count;

                    //根据类型处理报表任务
                    foreach (var item in taskList)
                    {
                        var taskRes = await taskFunc(item);
                        if (taskRes)
                        {
                            await RemoveTask(item.ID);
                        }
                        else
                        {
                            await FailTask(item.ID);
                        }
                    }
                }
            }
            while (getSize == size);
        }

        public async Task<string> RunFirstReportTask(Func<CustomReportUpdateTask, Task<bool>> taskFunc)
        {
            //获取任务列表
            var taskList = await customReportUpdateTaskRepo.GetListAsync(filterExp: o => o.IsFail == false, sortExp: o => o.ID, limit: 1);
            if (taskList?.Count > 0)
            {
                var item = taskList.First();
                var taskRes = await taskFunc(item);
                if (taskRes)
                {
                    await RemoveTask(item.ID);
                    return "Success";
                }
                else
                {
                    await FailTask(item.ID);
                    return "Fail";
                }
            }
            else
            {
                return "NoTask";
            }
        }

        /// <summary>
        /// 新任务
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="mallId"></param>
        /// <param name="type"></param>
        /// <param name="reportParam"></param>
        /// <returns></returns>
        public async Task NewTask<T>(long mallId, string type, T reportParam)
        {
            var entity = new Entity.Report.CustomReportUpdateTask()
            {
                MallID = mallId,
                Type = type,
                CreateTime = DateTime.Now,
            };
            entity.ReportParam = Newtonsoft.Json.JsonConvert.SerializeObject(reportParam);

            await customReportUpdateTaskRepo.InsertAsync(entity);
        }
        private async Task FailTask(long id)
        {
            await customReportUpdateTaskRepo.FailTask(id);
        }


        /// <summary>
        /// 删除任务
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="Type"></param>
        /// <returns></returns>
        private async Task RemoveTask(long mallId, string Type)
        {
            await customReportUpdateTaskRepo.DeleteManyAsync(o => o.MallID == mallId && o.Type == Type);
        }

        /// <summary>
        /// 删除任务
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task RemoveTask(long id)
        {
            await customReportUpdateTaskRepo.DeleteOneAsync(id);
        }
    }
}
