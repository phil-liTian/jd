using Mc.Tuan.TaskLib;
using Mc.Tuan.TaskLib.Storage;
using Mc.Tuan.Util;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace Mc.Tuan.Job
{
    [DisallowConcurrentExecution]
    [DependencyIoc(typeof(MongoTaskJob))]
    public class MongoTaskJob : TaskJobBase
    {
        MongoTaskStorage _storage;
        int _count = 50;//每次拉取数据量
        public string _collectionName = null;
        static DateTime DefaultCutTime = new DateTime(2016, 9, 23);

        public MongoTaskJob()
        {
            _storage = GlobalAppContext.ServiceProvider.GetRequiredService<MongoTaskStorage>();
        }

        protected override async Task<Tuple<bool, List<TaskRunInfo>>> GetRunInfosAsync(TaskRunInfo lastRunInfo)
        {
            DateTime cutTime;
            //if (lastRunInfo != null)
            //    cutTime = lastRunInfo.RunTime;
            //else
                cutTime = DefaultCutTime;
            List<TaskRunInfo> runInfoList = await _storage.GetPreparedTasksAsync(cutTime, _count, _collectionName);
            if (runInfoList == null || runInfoList.Count == 0)
                return new Tuple<bool, List<TaskRunInfo>>(true, null);
            return new Tuple<bool, List<TaskRunInfo>>(runInfoList.Count < _count, runInfoList);
        }
    }
}
