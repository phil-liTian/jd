using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Job.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace Mallcoo.LiteApp.Job.Service
{
    [DependencyIoc(typeof(LiveInfoExecuteTimesService))]
    public class LiveInfoExecuteTimesService
    {
        private LiveInfoAppIdExecuteTimesRepository liveInfoExecuteTimesRepo = GlobalAppContext.ServiceProvider.GetRequiredService<LiveInfoAppIdExecuteTimesRepository>();

        /// <summary>
        /// 获取小程序是否达到执行次数限制，每天和每小时的限制
        /// </summary>
        /// <param name="appId"></param>
        /// <returns></returns>
        public async Task<bool> GetIsReachedTimes(string appId)
        {
            const int maxDayExecuteTimes = 250;
            var liveInfoExecuteTimes = await liveInfoExecuteTimesRepo.GetByAppIdDate(appId, DateTime.Now.Date);
            if (liveInfoExecuteTimes == null) return false;//没有数据，直接返回false
            //当天已经存在次数
            //次数已经达到直接返回true
            if (liveInfoExecuteTimes.ExecuteTimes >= maxDayExecuteTimes) return true;
           // var hour = DateTime.Now.AddHours(3).Hour;测试数据
            var hour = DateTime.Now.Hour;
            var canTotalExecuteTimes = GetCanTotalExecuteTimes(hour);//当天到当前小时可以总共执行的次数
            if (liveInfoExecuteTimes.ExecuteTimes >= canTotalExecuteTimes) return true;
            return false;
        }

        private int GetCanTotalExecuteTimes(int hour)
        {
            const int specialTimeExecuteTimes = 1;//9点之前每小时最多执行1次
            const int specialTimeMaxHour = 8;//9点之前最大小时
            const int maxHourExecuteTimes = 16;//9点之后每小时最多执行次数
            if (hour <= specialTimeMaxHour)
            {
                return (hour + 1) * specialTimeExecuteTimes;
            }
            else
            {
                return (hour - specialTimeMaxHour) * maxHourExecuteTimes + specialTimeExecuteTimes* (specialTimeMaxHour + 1);
            }
        }

        /// <summary>
        /// 更新次数
        /// </summary>
        /// <param name="appId"></param>
        /// <returns></returns>
        public async Task AddTimes(string appId)
        {
            var liveInfoExecuteTimes = await liveInfoExecuteTimesRepo.GetByAppIdDate(appId,DateTime.Now.Date);
            if (liveInfoExecuteTimes == null)
            {
                await CreateOrUpdateTimes(appId, 1, DateTime.Now.Date,  DateTime.Now, DateTime.Now);
            }
            else
            {
               await CreateOrUpdateTimes(appId, liveInfoExecuteTimes.ExecuteTimes + 1, liveInfoExecuteTimes.ExecuteDate, liveInfoExecuteTimes.CreateTime, DateTime.Now);
            }
        }

        private async Task CreateOrUpdateTimes(string appId, int executeTimes, DateTime executeDate, DateTime createTime, DateTime lastUpdateTime)
        {
            var times = new LiveInfoAppIdExecuteTimes()
            {
                AppId = appId,
                ExecuteDate = executeDate,
                ExecuteTimes = executeTimes,
                CreateTime = createTime,
                LastUpdateTime = lastUpdateTime
            };
            await liveInfoExecuteTimesRepo.UpdateInfo(times);
        }
    }
}
