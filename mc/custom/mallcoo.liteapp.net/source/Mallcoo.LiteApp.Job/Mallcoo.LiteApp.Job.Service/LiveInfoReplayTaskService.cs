using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Job.Repository;
using Mallcoo.LiteApp.WechatEnity;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace Mallcoo.LiteApp.Job.Service
{
    [DependencyIoc(typeof(LiveInfoReplayTaskService))]
    public class LiveInfoReplayTaskService : LiveInfoServiceBase
    {
        private LiveInfoReplayTaskRepository liveInfoReplayTaskRepo = GlobalAppContext.ServiceProvider.GetRequiredService<LiveInfoReplayTaskRepository>();
        private LiveInfoRepository liveInfoRepo = GlobalAppContext.ServiceProvider.GetRequiredService<LiveInfoRepository>();
        private LiveInfoExecuteTimesService executeTimesService = GlobalAppContext.ServiceProvider.GetRequiredService<LiveInfoExecuteTimesService>();
        
        /// <summary>
        /// 获取一个要执行任务
        /// </summary>
        /// <returns></returns>
        public async Task<LiveInfoReplayTask> GetNextTask()
        {
            var nextTask = await liveInfoReplayTaskRepo.GetNextExecuteTask();
            return nextTask;
        }

        /// <summary>
        /// 执行具体任务
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public async Task ExecuteTask(LiveInfoReplayTask task)
        {
            if(task.RetryCount >=3)//任务已经重试了3次，直接结束并删除任务
            {
                await liveInfoReplayTaskRepo.DeleteTask(task.ID);
                return;
            }
            //看是否超出每小时接口执行次数，去掉了限制
            //var isReachedTimes = await executeTimesService.GetIsReachedTimes(task.AppId);
            //if (isReachedTimes)
            //{
            //    await UpdateNextExecuteTime(task);
            //    return;
            //}
            var liveInfo = await liveInfoRepo.GetAppRoomLiveInfo(task.AppId, task.RoomId);
            //没有任务对应的直播数据或者对应直播数据回放视频已经拉取了，就直接结束并删除任务
            if (liveInfo == null || !liveInfo.LiveReplay.IsEmptyList())
            {
                await liveInfoReplayTaskRepo.DeleteTask(task.ID);
                return;
            }
           //拉取最新的视频回放数据
            var replayInfos = await GetAllLiveReplays(task.AppId, task.RoomId);
            if (replayInfos.IsEmptyList()) //没有找到信息就重新设置下次执行时间，往后3分钟，进行重试
            {
                task.RetryCount = task.RetryCount + 1;
                await UpdateNextExecuteTime(task);
                return;
            }
            else//找到数据，就更新本地liveinfo，并删除任务
            {
                replayInfos = replayInfos.OrderBy(x => x.create_time).ToList();
                var replayList = new List<LiveReplay>();
                foreach (var replayInfo in replayInfos)
                {
                    var newReplay = new LiveReplay()
                    {
                        CreateTime = replayInfo.create_time,
                        ExpireTime = replayInfo.expire_time,
                        MediaUrl = replayInfo.media_url
                    };
                    replayList.Add(newReplay);
                }
                liveInfo.LiveReplay = replayList;
                //更新直播数据的回放视频数据
                await liveInfoRepo.UpdateLiveReplay(liveInfo);
                //删除任务
                await liveInfoReplayTaskRepo.DeleteTask(task.ID);
            }
         
        }

        /// <summary>
        /// 修改下次执行时间
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private async Task UpdateNextExecuteTime(LiveInfoReplayTask task)
        {
            task.NextExecuteTime = task.NextExecuteTime.AddMinutes(3);
            await liveInfoReplayTaskRepo.UpdateNextExecuteTime(task);
        }

        /// <summary>
        /// 分页获取所有直播间数据
        /// </summary>
        /// <param name="appId"></param>
        /// <returns></returns>
        private async Task<List<Replay>> GetAllLiveReplays(string appId, long roomId)
        {
            const int pageSize = 50;
            int pageIndex = 0;
            var allReplays = new List<Replay>();
            List<Replay> replays = null;
            do
            {
                var start = pageIndex * pageSize; 
                //添加一次执行次数
                await executeTimesService.AddTimes(appId);
                replays = await GetReplayInfo(appId, roomId, start, pageSize);
                if (replays.IsEmptyList()) break;
                allReplays.AddRange(replays);
                pageIndex++;
            }
            while (replays != null && pageSize == replays.Count);
            return allReplays;
        }

        /// <summary>
        /// 拉取视频回放数据
        /// </summary>
        /// <param name="appId"></param>
        /// <param name="roomId"></param>
        /// <returns></returns>
        private async Task<List<Replay>> GetReplayInfo(string appId, long roomId, int start, int limit)
        {
            var liveReplayResponse = await GetLiveInfo(appId, start, limit, "get_replay", roomId);
            if (liveReplayResponse.errcode == 0)
            {
                return liveReplayResponse.live_replay;
            }
            return null;

            //var list = new List<Replay>();
            //var replay = new Replay()
            //{
            //    create_time = DateTime.Now,
            //     expire_time = DateTime.Now,
            //     media_url = "http://xxxxx.vod2.myqcloud.com/xxxxx/xxxxx/f0.mp4"
            //};
            //list.Add(replay);
            //return list;
        }

        /// <summary>
        /// 添加一个回放视频任务
        /// </summary>
        /// <param name="appId"></param>
        /// <param name="roomId"></param>
        /// <param name="executeTime"></param>
        /// <returns></returns>
        public async Task AddTask(string appId, long roomId, DateTime executeTime)
        {
            var newTask = new LiveInfoReplayTask()
            {
                 AppId = appId,
                 RoomId = roomId,
                 NextExecuteTime = executeTime
            };
            await liveInfoReplayTaskRepo.AddTask(newTask);
        }

    }
}
