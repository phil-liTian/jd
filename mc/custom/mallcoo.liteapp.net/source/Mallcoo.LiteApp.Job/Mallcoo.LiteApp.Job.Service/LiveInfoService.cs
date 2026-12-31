using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Job.Repository;
using Mallcoo.LiteApp.WechatEnity;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using System.Configuration;

namespace Mallcoo.LiteApp.Job.Service
{
    [DependencyIoc(typeof(LiveInfoService))]
    public class LiveInfoService : LiveInfoServiceBase
    {
        private LiveInfoRepository liveInfoRepo = GlobalAppContext.ServiceProvider.GetRequiredService<LiveInfoRepository>();
        private WxMiniAppRepository appRepo = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppRepository>();
        private LiveInfoJobRecordRepository liveInfoJobRecordRep = GlobalAppContext.ServiceProvider.GetRequiredService<LiveInfoJobRecordRepository>();
        private WxMiniAppRepository wxMiniAppRep = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppRepository>();
        private LiveInfoReplayTaskService liveInfoReplyTaskService = GlobalAppContext.ServiceProvider.GetRequiredService<LiveInfoReplayTaskService>();
        private LiveInfoExecuteTimesService executeTimesService = GlobalAppContext.ServiceProvider.GetRequiredService<LiveInfoExecuteTimesService>();

        /// <summary>
        /// 获取下个执行小程序
        /// </summary>
        /// <returns>bool 是否暂停执行，下次执行的小程序数据, record的id</returns>
        public async Task<Tuple<bool, WxMiniApp, long>> GetNextWxMiniApp()
        {
            Func<Task<Tuple<bool, WxMiniApp, long>>> beginFunc = async () =>
            {
                var newRecord = new LiveInfoJobRecord()
                {
                    BeginTime = DateTime.Now,
                    CurrentIndex = -1,
                    IsFinished = false
                };
                await liveInfoJobRecordRep.AddRecord(newRecord);
                var nextWxMiniApp = await wxMiniAppRep.GetNextLiveWxMiniApp(newRecord.CurrentIndex);
                return new Tuple<bool, WxMiniApp, long>(false, nextWxMiniApp, newRecord.ID);
            };
            var lastRecord = await liveInfoJobRecordRep.GetLastRecord();
            if (lastRecord == null)//如果没有数据，就加一条，说明是第一次开始执行
            {
                return await beginFunc();
            }
            else//有最后一条记录数据
            {
                if (!lastRecord.IsFinished)//没有完成，就取下一条数据
                {
                    var nextWxMiniApp = await wxMiniAppRep.GetNextLiveWxMiniApp(lastRecord.CurrentIndex);
                    return new Tuple<bool, WxMiniApp, long>(false, nextWxMiniApp, lastRecord.ID);
                }
                else//如果最后一条记录数据是完成的
                {
                    int interval = GetRefreshIntervalSeconds();
                    if (lastRecord.EndTime.Value.AddSeconds(interval) < DateTime.Now)//看结束时间到现在是否超过指定时间，超过的话，就重新开始下批次执行
                    {
                        return await beginFunc();
                    }
                    else//如果没超过就暂停执行
                    {
                        return new Tuple<bool, WxMiniApp, long>(true, null, 0);
                    }
                }
            }
        }

        private int GetRefreshIntervalSeconds()
        {
            var jobInterval = ConfigurationManager.AppSettings["JobLiveinfoInterval"] ?? "1";
            int jobIntervalValue = 1;
            int.TryParse(jobInterval, out jobIntervalValue);
            return jobIntervalValue;
        }

        /// <summary>
        /// 拉取直播数据
        /// </summary>
        /// <param name="wxMiniApp"></param>
        /// <returns></returns>
        public async Task GetLiveInfo(WxMiniApp wxMiniApp)
        {
            //var isReachedTimes = await executeTimesService.GetIsReachedTimes(wxMiniApp.AppID);//达到上限就直接结束任务，外层会把当前小程序直接结束掉，执行下个小程序，去掉了限制
            //if (isReachedTimes) return;
            //var appId = "wx4b967a22c172d061";测试数据
            var appId = wxMiniApp.AppID;
            var mallId = wxMiniApp.MallID;
            var allRooms = await GetAllLiveRooms(appId);
            await UpdateLocalLiveInfoData(allRooms, appId, mallId);
            await UpdateMcGoods(appId);
        }

        public async Task UpdateMcGoods(string appId)
        {
            var liveInfoList = await liveInfoRepo.GetAppLiveInfo(appId);
            if (liveInfoList.IsEmptyList()) return;
            foreach (var liveInfo in liveInfoList)
            {
                liveInfo.McGoods = GetMcGoods(liveInfo);
                await liveInfoRepo.UpdateMcGoods(liveInfo);
            }
        }

        private List<McGood> GetMcGoods(LiveInfo liveInfo)
        {
            var mcGoods = new List<McGood>();
            if (liveInfo.Goods.IsEmptyList()) return mcGoods;
            foreach (var goods in liveInfo.Goods)
            {
                var mcGood = AnalysisMcGood(goods);
                if (mcGood == null) continue;
                mcGoods.Add(mcGood);
            }
            return mcGoods;
        }

        private McGood AnalysisMcGood(Entity.Good goods)
        {
            var url = goods.Url;
            if (string.IsNullOrEmpty(url)) return null;
            var systemType = GetSytemType(url);
            if (systemType == SystemType.None) return null;
            var newMcGoods = new McGood();
            newMcGoods.SystemId = (int)systemType;
            newMcGoods.GoodsId = AnalysisGoodsId(url);
            return newMcGoods;
        }

        private int GetOrder(int liveStatus)
        {
            var order = 0;
            switch (liveStatus)
            {
                case 101:
                    order = 1;
                    break;
                case 105:
                    order = 2;
                    break;
                case 106:
                    order = 3;
                    break;
                case 102:
                    order = 4;
                    break;
                case 103:
                    order = 5;
                    break;
                case 107:
                    order = 6;
                    break;
            }
            return order;
        }

        /// <summary>
        /// 把拉取的数据更新到本地库
        /// </summary>
        /// <param name="allRooms"></param>
        /// <param name="appId"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        private async Task UpdateLocalLiveInfoData(List<Room> allRooms, string appId, long mallId)
        {
            Action<LiveInfo, Room> setDataAction = (liveInfoData, room) =>
            {
                liveInfoData.RoomName = room.name;
                liveInfoData.LiveSatus = (LiveStatus)room.live_status;
                liveInfoData.CoverImg = room.cover_img;
                liveInfoData.ShareImg = room.share_img;
                liveInfoData.FeedsImg = room.feeds_img;
                liveInfoData.StartTime = Util.UnixtimeStampToDateTime(room.start_time.ToString());
                liveInfoData.EndTime = Util.UnixtimeStampToDateTime(room.end_time.ToString());
                liveInfoData.Order = GetOrder(room.live_status);
                liveInfoData.AnchorName = room.anchor_name;
                var goods = new List<Entity.Good>();
                if (!room.goods.IsEmptyList())
                {
                    foreach (var good in room.goods)
                    {
                        var newGood = new Entity.Good()
                        {
                            CoverImg = good.cover_img,
                            Name = good.name,
                            Price = good.price,
                            Url = good.url
                        };
                        goods.Add(newGood);
                    }
                }
                liveInfoData.Goods = goods;
            };
            //先拉取本地已经存储的房间
            var liveInfoList = await liveInfoRepo.GetAppLiveInfo(appId);


            const int liveOverStatus = 103;
            const int relayCreateMinutes = 10;
            //本地库的room数据，如果不在线上room中，要把本地的room删除了
            if (allRooms.IsEmptyList())//为空的话，把原来的都删除
            {
                if (!liveInfoList.IsEmptyList())//把本地的数据全置为已经删除
                {
                    var deleteIds = liveInfoList.Select(x => x.ID).ToList();
                    await liveInfoRepo.UpdateIsDelBatch(deleteIds);
                }
                return;
            }
            else if (!liveInfoList.IsEmptyList())
            {
                var deleteIds = new List<long>();
                foreach (var liveInfo in liveInfoList)
                {
                    var existRoom = allRooms.FirstOrDefault(x => x.roomid == liveInfo.RoomId);
                    if (existRoom == null) //本地库里的room, 在获取到的最新room里已经不存在了,就需要把本地里的删除
                    {
                        deleteIds.Add(liveInfo.ID);
                    }
                }
                if (!deleteIds.IsEmptyList())//有数据，就删除（改状态）
                {
                    await liveInfoRepo.UpdateIsDelBatch(deleteIds);
                }
            }

            //获取小程序和商场对应关系
            var wxMiniApp = await wxMiniAppRep.GetWxMiniApp(appId);
            var count = wxMiniApp.Malls.Count; // 查看小程序和商场绑定数量
            var _mallId = count > 1 ? 0 : mallId;//如果该小程序绑定了多个商场，则mallid赋值0，否则为当前mallid

            //本地Room添加或更新
            foreach (var room in allRooms)//遍历拉取的最新房间
            {
                var exisitLiveInfo = liveInfoList.FirstOrDefault(x => x.RoomId == room.roomid);//拉取的房间是否在本地存储存在
                if (exisitLiveInfo == null)//不存在新增
                {
                    var newRoom = new LiveInfo()
                    {
                        MallId = _mallId,
                        AppId = appId,
                        RoomId = room.roomid,
                    };
                    setDataAction(newRoom, room);
                    await liveInfoRepo.AddLiveInfo(newRoom);
                    if (newRoom.LiveSatus == (LiveStatus)liveOverStatus)//新增房间时候，状态为已经结束的话，就添加个任务
                    {
                        await liveInfoReplyTaskService.AddTask(appId, newRoom.RoomId, newRoom.EndTime.AddMilliseconds(relayCreateMinutes));
                    }
                }
                else//存在修改
                {
                    var oldLiveStatus = exisitLiveInfo.LiveSatus;
                    setDataAction(exisitLiveInfo, room);
                    await liveInfoRepo.UpdateLiveInfo(exisitLiveInfo);
                    if (oldLiveStatus != (LiveStatus)liveOverStatus && room.live_status == liveOverStatus)//修改时候，原来不是结束状态变为结束状态需要新建任务
                    {
                        await liveInfoReplyTaskService.AddTask(appId, exisitLiveInfo.RoomId, exisitLiveInfo.EndTime.AddMilliseconds(relayCreateMinutes));
                    }
                }
            }
        }

        /// <summary>
        /// 分页获取所有直播间数据
        /// </summary>
        /// <param name="appId"></param>
        /// <returns></returns>
        private async Task<List<Room>> GetAllLiveRooms(string appId)
        {
            const int pageSize = 50;
            int pageIndex = 0;
            var allRooms = new List<Room>();
            List<Room> liveRooms = null;
            do
            {
                var start = pageIndex * pageSize;
                //添加执行次数
                await executeTimesService.AddTimes(appId);
                liveRooms = await GetLiveRooms(appId, start, pageSize);
                if (liveRooms.IsEmptyList()) break;
                allRooms.AddRange(liveRooms);
                pageIndex++;
            }
            while (liveRooms != null && pageSize == liveRooms.Count);
            return allRooms;
        }

        /// <summary>
        /// 单次获取直播间数据
        /// </summary>
        /// <param name="appId"></param>
        /// <param name="start"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        private async Task<List<Room>> GetLiveRooms(string appId, int start, int limit)
        {
            var liveInfoResponse = await GetLiveInfo(appId, start, limit);
            if (liveInfoResponse.errcode == 1 && liveInfoResponse.errmsg == "empty room list")
            {
                return null;
            }
            if (liveInfoResponse.errcode != 0)
            {
                throw new Exception("get live room exception:" + liveInfoResponse.errcode + ":" + liveInfoResponse.errmsg);

            }
            return liveInfoResponse.room_info;


            //var list = new List<Room>();
            //var room = new Room()
            //{
            //    roomid = 1,
            //    name = "线上商城直播1",
            //    cover_img = "http://mmbiz.qpic.cn/mmbiz_png/cXvmWAI26ic7RoSuSmXIaiaAAIZlUnd3WiaMyOtXDt8Ebia3xETg6vNl1oGjempBUSiahex5hRrtsgPVGIwgK5icibYfQ/0",
            //    live_status = 102,
            //    start_time = 1583492400,
            //    end_time = 1583510400,
            //    goods = new List<WechatEnity.Good>()
            //        {
            //             new WechatEnity.Good()
            //             {
            //                  cover_img="http://mmbiz.qpic.cn/mmbiz_png/FVribAGdErI2PmyST9ZM0JLbNM48I7TH2FlrwYOlnYqGaej8qKubG1EvK0QIkkwqvicrYTzVtjKmSZSeY5ianc3mw/0?wx_fmt=png",
            //                  url ="pages/index/index.html",
            //                  price=1100,
            //                  name="fdgfgf"
            //             }
            //        }
            //};
            //list.Add(room);
            //room = new Room()
            //{
            //    roomid = 17,
            //    name = "线上商城直播17",
            //    cover_img = "http://mmbiz.qpic.cn/mmbiz_png/cXvmWAI26ic7RoSuSmXIaiaAAIZlUnd3WiaMyOtXDt8Ebia3xETg6vNl1oGjempBUSiahex5hRrtsgPVGIwgK5icibYfQ/0",
            //    live_status = 102,
            //    start_time = 1583492400,
            //    end_time = 1583510400,
            //    goods = new List<WechatEnity.Good>()
            //        {
            //             new WechatEnity.Good()
            //             {
            //                  cover_img="http://mmbiz.qpic.cn/mmbiz_png/FVribAGdErI2PmyST9ZM0JLbNM48I7TH2FlrwYOlnYqGaej8qKubG1EvK0QIkkwqvicrYTzVtjKmSZSeY5ianc3mw/0?wx_fmt=png",
            //                  url ="pages/index/index.html",
            //                  price=1100,
            //                  name="fdgfgf"
            //             }
            //        }
            //};
            //list.Add(room);
            //return list;
        }

        /// <summary>
        /// 完成一个批次执行
        /// </summary>
        /// <param name="currentAppId"></param>
        /// <returns></returns>
        public async Task FinsihOneBatchExecute(long recordId)
        {
            await liveInfoJobRecordRep.UpdateRecord(recordId, isFinished: true);
        }

        /// <summary>
        /// 完成一次执行
        /// </summary>
        /// <param name="currentAppId"></param>
        /// <returns></returns>
        public async Task FinsihOneExecute(long recordId, long wxMiniAppId)
        {
            await liveInfoJobRecordRep.UpdateRecord(recordId, wxMiniAppId);
        }
    }
}
