using Quartz;

namespace Mallcoo.LiteApp.Job
{
    /// <summary>
    /// 进行小程序计划任务记录的数据，判断小程序是否正在运营中
    /// </summary>
    [DisallowConcurrentExecution]
    public class ScheduleMonitor : IJob
    {
        private int a = 1;
        const string url= "http://www.baidu.com";
        //计算的方式是统计服务计划数据
        private void TestSchedule()
        {
            Console.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:dd:ss"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        public async Task Execute(IJobExecutionContext context)
        {
            TestSchedule();
        }
    }
}
