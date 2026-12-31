using Mc.Tuan.TaskLib;
using Mc.Tuan.TaskLib.Storage.Mongo;
using Mc.Tuan.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.Tuan.Job.DbJobs
{
    public class MongoDbJob:DbJobBase<TaskEntity>
    {
        readonly TaskRepository _taskRep;
        readonly TaskCenter _taskCenter;
        readonly string _collName;
        public MongoDbJob(string collName=null,int current=20):base(current)
        {
            _taskRep = GlobalAppContext.ServiceProvider.GetRequiredService<TaskRepository>();
            _taskCenter = GlobalAppContext.ServiceProvider.GetRequiredService<TaskCenter>();
            _collName = collName;
        }

        protected override Task<TaskEntity> GetJobTask()
        {
            return _taskRep.GetOneTask(_collName);
        }

        protected override async Task<bool> RunTask(TaskEntity task, CancellationTokenSource token)
        {
            await Task.Factory.StartNew(() => { _taskCenter.RunTask(task); }, token.Token);
            return true;
        }
    }
}
