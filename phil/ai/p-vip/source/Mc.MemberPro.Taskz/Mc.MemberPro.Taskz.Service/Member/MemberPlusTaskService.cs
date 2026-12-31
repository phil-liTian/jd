using Mc.HF.ContractModels;
using Mc.MemberPro.Code;
using Mc.MemberPro.ContractModel.Task.MemberPlus;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Entity.Taskz;
using Mc.MemberPro.Taskz.Repository;
using Mc.MemberPro.Taskz.Repository.Orders;
using Mc.MessageCenter.Protocol.Std;
using Newtonsoft.Json;
using Raven.Message.RabbitMQ.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.MemberPro.Taskz.Service
{
    /// <summary>
    /// 会员相关
    /// </summary>
    public class MemberPlusTaskService
    {
        #region 仓储
        private readonly Redis_MemberProRepository redisRep;

        /// <summary>
        /// 驳回退款审核任务表 仓储
        /// </summary>
        private readonly RejectAwaitRefundTaskRepository rejectAwaitRefundTaskRep;

        private readonly MemberPlusService memberPlusService;

        private readonly OrderService orderService;

        private readonly PriceSpecService priceSpecService;

        private readonly CardLevelService cardLevelService;

        private readonly MemberPlusNotifyDelayTaskRepositoryAsync mpnDelayTaskRep;
        /// <summary>
        /// 付费会员通知任务表 - 异步仓储
        /// </summary>
        private readonly MemberPlusNotifyTaskRepositoryAsync memberPlusNotifyTaskRep;

        public MemberPlusTaskService(Redis_MemberProRepository memberProRepository_Redis, RejectAwaitRefundTaskRepository rejectAwaitRefundTaskRepository
            , MemberPlusService memberPlusService, OrderService orderService, PriceSpecService priceSpecService, CardLevelService cardLevelService
            , MemberPlusNotifyDelayTaskRepositoryAsync mpnDelayTaskRep, MemberPlusNotifyTaskRepositoryAsync memberPlusNotifyTaskRep)
        {
            this.redisRep = memberProRepository_Redis;
            this.rejectAwaitRefundTaskRep = rejectAwaitRefundTaskRepository;
            this.memberPlusService = memberPlusService;
            this.orderService = orderService;
            this.priceSpecService = priceSpecService;
            this.cardLevelService = cardLevelService;
            this.mpnDelayTaskRep = mpnDelayTaskRep;
            this.memberPlusNotifyTaskRep = memberPlusNotifyTaskRep;
        }

        #endregion

        /// <summary>
        /// redis 前缀
        /// </summary>
        private readonly string LOCKKEY_PREFIX = "MemberPlus";

        #region 付费会员过期前提醒任务

        #region 消息中心配置的付费会员即将过期推送配置
        /// <summary>
        /// 付费会员过期前推送的消息中心配置
        /// </summary>
        private List<SendConfig> sendConfigList;

        /// <summary>
        /// 付费会员过期前推送的消息中心配置 上次更新时间
        /// </summary>
        private DateTime sendConfigLastUpdateTime = DateTime.Now;

        /// <summary>
        /// 付费会员过期前推送的消息中心配置 更新间隔（单位：秒）
        /// </summary>
        private const int SENDCONFIG_LAST_UPDATE_INTERVAL = 600;

        #region 发送配置ID
        //消息模块ID
        private const string BUSINESSMODULE_ID = "vip";
        //消息节点ID
        private const string BUSINESSNODE_ID = "vip_inviterenewal";
        #endregion
        #endregion

        /// <summary>
        /// 每页获取条数
        /// </summary>
        private const int PAGE_SIZE = 2000;

        /// <summary>
        /// redis 锁值
        /// </summary>
        private readonly string BEABOUTTOEXPIRE_LOCKKEY = "BeAboutToExpirePush";

        #region 定时更新发送消息配置
        /// <summary>
        /// 定时更新发送消息配置
        /// </summary>
        /// <returns></returns>
        private async Task GetConfig()
        {
            sendConfigList = (await MessageCenter.Client.Std.TemplateMessageService.Instance.GetSendConfigsAsync(BUSINESSMODULE_ID, BUSINESSNODE_ID)).Data;
            //#region 获取/更新 付费会员过期前推送的消息中心配置
            //if (sendConfigList == null || sendConfigList.Count == 0 || sendConfigLastUpdateTime.AddSeconds(SENDCONFIG_LAST_UPDATE_INTERVAL) <= DateTime.Now)
            //{
            //    var sendConfigResponse = await MessageCenter.Client.TemplateMessageService.Instance.GetSendConfigsAsync(BUSINESSMODULE_ID, BUSINESSNODE_ID);
            //    sendConfigList = sendConfigResponse.Data;
            //}
            //if (sendConfigList == null || sendConfigList.Count == 0) { return; }
            //#endregion
        }
        #endregion

        /// <summary>
        /// 即将过期推送任务处理
        /// </summary>
        /// <param name="intervalSeconds">任务执行间隔</param>
        /// <returns></returns>
        public async Task<JobResponse> BeAboutToExpirePush(double intervalSeconds)
        {
            var result = new JobResponse();

            try
            {
                bool isLocked = redisRep.LockeTake(BEABOUTTOEXPIRE_LOCKKEY, LOCKKEY_PREFIX, 60 * 60);
                if (!isLocked)
                {
                    result.Message = "正在执行中...";
                    LogUtil.GetInstance.LogInfo($"即将过期推送任务处理[BeAboutToExpirePush]:redis锁中");
                    return result;
                }
                var nowTime = DateTime.Now;

                //定时更新发送消息配置
                await GetConfig();
                var traceId = LogUtil.GetInstance.GetTraceId();
                if (sendConfigList == null || sendConfigList.Count == 0)
                {
                    redisRep.LockRelease(BEABOUTTOEXPIRE_LOCKKEY, LOCKKEY_PREFIX);
                    LogUtil.GetInstance.LogInfo($"即将过期推送任务处理[BeAboutToExpirePush]:未获取到消息模板配置", traceId);
                    return result;
                }

                #region 循环处理单个商场的发放配置
                foreach (var sendConfig in sendConfigList)
                {
                    if (!sendConfig.Enabled) { continue; }

                    string pushTime = sendConfig.Options["PushTime"].ToString();
                    int pushDays = Convert.ToInt32(sendConfig.Options["PushDays"]);
                    DateTime configTime = Convert.ToDateTime(nowTime.ToString("yyyy-MM-dd") + " " + pushTime);
                    double nowSubtractSeconds = nowTime.Subtract(configTime).TotalSeconds;//当前时间减去今天实际要推送的时间的总秒数
                    LogUtil.GetInstance.LogInfo($"即将过期推送任务处理[BeAboutToExpirePush]:获取到消息模板配置——{JsonConvert.SerializeObject(sendConfig)}", traceId);
                    //卡在间隔的“intervalSeconds”时间之内推送
                    if (nowSubtractSeconds >= 0 && nowSubtractSeconds < intervalSeconds)
                    {
                        var expireStartTime = Convert.ToDateTime(nowTime.AddDays(pushDays).ToShortDateString() + " 00:00:01");
                        var expireEndTime = expireStartTime.AddDays(1);

                        var memberConfig = await memberPlusService.GetConfigByMallID(sendConfig.MallBizNode.MallId);
                        if (memberConfig == null) { continue; }

                        //保存即将过期的付费会员到推送任务表中
                        await SavePushTask(sendConfig.MallBizNode.MallId, memberConfig.Title, expireStartTime, expireEndTime, 1, nowTime, traceId);
                    }
                }
                #endregion
                redisRep.LockRelease(BEABOUTTOEXPIRE_LOCKKEY, LOCKKEY_PREFIX);
                return result;

            }
            catch (Exception ex)
            {
                redisRep.LockRelease(BEABOUTTOEXPIRE_LOCKKEY, LOCKKEY_PREFIX);
                LogUtil.GetInstance.LogError($"即将过期推送任务处理[BeAboutToExpirePush]:未获取到消息模板配置", ex);
                result.Code = (int)CodeEnum.Error;
                result.Message = ex.Message;
                return result;
            }
        }

        #region 保存即将过期的付费会员到推送任务表中
        /// <summary>
        /// 保存即将过期的付费会员到推送任务表中
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="name">付费会员名称</param>
        /// <param name="expireStartTime">付费会员即将到期开始时间</param>
        /// <param name="expireEndTime">付费会员即将到期结束时间</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="nowTime">当前时间</param>
        /// <returns></returns>
        private async Task SavePushTask(long mallID, string name, DateTime expireStartTime, DateTime expireEndTime, int pageIndex, DateTime nowTime, string traceId)
        {
            //分页获取即将到期的付费会员信息
            var memberPlusList = await memberPlusService.GetMemberPlusListByBeAboutToExpire(mallID, expireStartTime, expireEndTime, pageIndex, PAGE_SIZE);
            if (memberPlusList == null || memberPlusList.Count == 0)
            {
                LogUtil.GetInstance.LogInfo($"即将过期推送任务处理[BeAboutToExpirePush]:未获取到即将到期的付费会员信息", traceId);
                return;
            }
            LogUtil.GetInstance.LogInfo($"即将过期推送任务处理[BeAboutToExpirePush]:获取到即将到期的付费会员信息——{JsonConvert.SerializeObject(memberPlusList)}", traceId);
            var existMessageList = await memberPlusService.GetMessageListByMPlusIDAndDay(mallID, memberPlusList.Select(x => x.ID));

            #region 将数据保存到消息推送任务表中
            List<MemberPlusMessageTask> memberPlusMessageTaskList = new List<MemberPlusMessageTask>();
            foreach (var memberPlus in memberPlusList)
            {
                //如果今天已经加过即将过期的消息推送记录，则今天不再加了
                if (existMessageList != null && existMessageList.Count > 0)
                {
                    if (existMessageList.FirstOrDefault(x => x.MallID == mallID && x.MemberPlusID == memberPlus.ID) != null) { continue; }
                }
                memberPlusMessageTaskList.Add(new MemberPlusMessageTask()
                {
                    MemberPlusID = memberPlus.ID,
                    MallID = mallID,
                    UserID = memberPlus.UserID,
                    MemberPlusName = name,
                    OperateType = Enum.MemberPlusOperateType.BeAboutToExpire,
                    MemberPlusExpireTime = memberPlus.ExpireTime,
                    MemberPlusDaysRemaining = (int)Math.Round(memberPlus.ExpireTime.Subtract(nowTime).TotalDays + 0.5)
                });
            }
            if (memberPlusMessageTaskList.Count > 0)
            {
                await memberPlusService.AddMessageTaskBatch(memberPlusMessageTaskList);
            }
            LogUtil.GetInstance.LogInfo($"即将过期推送任务处理[BeAboutToExpirePush]:插入到任务数据——{JsonConvert.SerializeObject(memberPlusMessageTaskList)}", traceId);

            #endregion

            #region 开始执行下一批
            if (memberPlusList.Count >= PAGE_SIZE)
            {
                Thread.Sleep(20);
                pageIndex++;
                await SavePushTask(mallID, name, expireStartTime, expireEndTime, pageIndex, nowTime, traceId);
            }
            #endregion
        }
        #endregion

        #endregion

        #region 付费会员自动过期任务

        /// <summary>
        /// 每次获取数据条数
        /// </summary>
        private const int _expireLimit = 2000;

        /// <summary>
        /// redis 锁值
        /// </summary>
        private readonly string MEMBERPLUSEXPIRE_LOCKKEY = "MemberPlusExpire";

        /// <summary>
        /// 付费会员自动过期
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse> MemberPlusExpire()
        {
            var result = new JobResponse();
            try
            {

                bool isLocked = redisRep.LockeTake(MEMBERPLUSEXPIRE_LOCKKEY, LOCKKEY_PREFIX, 60);
                if (!isLocked)
                {
                    result.Message = "正在执行中...";
                    LogUtil.GetInstance.LogInfo($"付费会员自动过期[MemberPlusExpire]:redis锁中");
                    return result;
                }
                DateTime expireTime = DateTime.Now;

                //获取所有的MallID
                var traceId = LogUtil.GetInstance.GetTraceId();
                var mallIDList = await memberPlusService.GetMemberPlusAllMallID();
                if (mallIDList == null || mallIDList.Count == 0)
                {
                    redisRep.LockRelease(MEMBERPLUSEXPIRE_LOCKKEY, LOCKKEY_PREFIX);
                    LogUtil.GetInstance.LogInfo($"付费会员自动过期[MemberPlusExpire]:未获取到付费会员商场", traceId);
                    return result;
                }
                LogUtil.GetInstance.LogInfo($"付费会员自动过期[MemberPlusExpire]:获取到付费会员商场——{JsonConvert.SerializeObject(mallIDList)}", traceId);
                await Expire(expireTime, mallIDList, traceId);
                redisRep.LockRelease(MEMBERPLUSEXPIRE_LOCKKEY, LOCKKEY_PREFIX);
                return result;

            }
            catch (Exception ex)
            {
                redisRep.LockRelease(MEMBERPLUSEXPIRE_LOCKKEY, LOCKKEY_PREFIX);
                LogUtil.GetInstance.LogError($"付费会员自动过期[MemberPlusExpire]:获取到付费会员商场", ex);
                result.Code = (int)CodeEnum.Error;
                result.Message = ex.Message;
                return result;
            }
        }

        /// <summary>
        /// 循环批量过期付费会员
        /// </summary>
        /// <param name="expireTime">过期时间（小于或等于此时间的会全部过期）</param>
        /// <param name="mallIDList">所有的MallID集合</param>
        /// <returns></returns>
        private async Task Expire(DateTime expireTime, List<long> mallIDList, string traceId)
        {
            //获取指定数量要过期的付费会员集合
            var memberPlusExpireList = await memberPlusService.GetExpireByTime(mallIDList, expireTime, _expireLimit);
            if (memberPlusExpireList == null || memberPlusExpireList.Count == 0)
            {
                LogUtil.GetInstance.LogInfo($"付费会员自动过期[MemberPlusExpire]:未获取到过期的付费会员", traceId);
                return;
            }
            LogUtil.GetInstance.LogInfo($"付费会员自动过期[MemberPlusExpire]:获取到过期的付费会员——{JsonConvert.SerializeObject(memberPlusExpireList)}", traceId);
            //将其改为 已过期
            var memberPlusIDs = memberPlusExpireList.Select(x => x.ID).ToList();
            await memberPlusService.ExpireByIDs(memberPlusIDs, expireTime);

            //将已过期的数据保存到 付费会员生命周期 中
            await MemberPlusLifeCycleAdd(memberPlusExpireList);

            //将已过期的数据保存到付费会员状态变更通知任务表中
            await MemberPlusNotifyAdd(memberPlusExpireList);

            //将已过期的数据保存到 付费会员消息推送任务表中
            await MemberPlusMessageAdd(memberPlusExpireList);

            //驳回对应待审核的退单
            await RejectAwaitRefundAdd(memberPlusExpireList);
        }

        #region 驳回对应待审核的退单
        /// <summary>
        /// 驳回对应待审核的退单
        /// </summary>
        /// <param name="memberPlusExpireList">付费会员实体集合</param>
        /// <returns></returns>
        private async Task RejectAwaitRefundAdd(List<MemberPlus> memberPlusExpireList)
        {
            List<RejectAwaitRefundTask> taskList = new List<RejectAwaitRefundTask>(memberPlusExpireList.Count);
            foreach (MemberPlus member in memberPlusExpireList)
            {
                taskList.Add(new RejectAwaitRefundTask()
                {
                    MallID = member.MallID,
                    UserID = member.UserID,
                    ExecuteStatus = Enum.TaskExecuteStatus.Waiting,
                    Desc = "任务创建",
                    CreateTime = DateTime.Now,
                    UpdateTime = DateTime.Now
                });
            }

            await rejectAwaitRefundTaskRep.AddBatch(taskList);
        }
        #endregion

        #region 批量新增付费会员生命周期数据
        /// <summary>
        /// 批量新增付费会员生命周期数据
        /// </summary>
        /// <param name="memberPluList">付费会员实体集合</param>
        /// <returns></returns>
        private async Task MemberPlusLifeCycleAdd(List<MemberPlus> memberPluList)
        {
            List<MemberPlusLifeCycle> memberPlusLifeCycleList = new List<MemberPlusLifeCycle>();
            foreach (var memberPlus in memberPluList)
            {
                memberPlusLifeCycleList.Add(new MemberPlusLifeCycle()
                {
                    MallID = memberPlus.MallID,
                    MemberPlusID = memberPlus.ID,
                    MemberPlusOperateType = Enum.MemberPlusOperateType.Expire,
                    OperateTime = DateTime.Now
                });
            }

            await memberPlusService.AddLifeCycleBatch(memberPlusLifeCycleList);
        }
        #endregion

        #region 批量新增付费会员状态变更通知任务
        /// <summary>
        /// 批量新增付费会员状态变更通知任务
        /// </summary>
        /// <param name="memberPlusList">付费会员实体集合</param>
        /// <returns></returns>
        private async Task MemberPlusNotifyAdd(List<MemberPlus> memberPlusList)
        {
            List<MemberPlusNotifyTask> memberPlussNotifyList = new List<MemberPlusNotifyTask>();
            foreach (var memberPlus in memberPlusList)
            {
                memberPlussNotifyList.Add(new MemberPlusNotifyTask()
                {
                    MallID = memberPlus.MallID,
                    MemberPlusID = memberPlus.ID,
                    OperateType = Enum.MemberPlusOperateType.Expire,
                    Desc = Enum.MemberPlusOperateType.Expire.GetDesc()
                });
            }

            await memberPlusService.AddNotifyTaskBatch(memberPlussNotifyList);
        }
        #endregion

        #region 批量新增付费会员消息通知任务
        /// <summary>
        /// 批量新增付费会员消息通知任务
        /// </summary>
        /// <param name="memberPlusList">付费会员实体集合</param>
        /// <returns></returns>
        private async Task MemberPlusMessageAdd(List<MemberPlus> memberPlusList)
        {
            //获取其对应的付费会员配置并验证
            var memberConfigList = await memberPlusService.GetConfigListByMallIDs(memberPlusList.Select(x => x.MallID));
            if (memberConfigList == null || memberPlusList.Count == 0) { return; }

            var memberConfigDic = memberConfigList.ToDictionary(x => x.MallID);

            List<MemberPlusMessageTask> memberPlusMessageTaskList = new List<MemberPlusMessageTask>();
            foreach (var memberPlus in memberPlusList)
            {
                if (!memberConfigDic.ContainsKey(memberPlus.MallID)) { break; }
                var memberConfig = memberConfigDic[memberPlus.MallID];

                memberPlusMessageTaskList.Add(new MemberPlusMessageTask()
                {
                    MemberPlusID = memberPlus.ID,
                    MallID = memberPlus.MallID,
                    UserID = memberPlus.UserID,
                    MemberPlusName = memberConfig.Title,
                    MemberPlusExpireTime = memberPlus.ExpireTime,
                    OperateType = Enum.MemberPlusOperateType.Expire
                });
            }

            await memberPlusService.AddMessageTaskBatch(memberPlusMessageTaskList);
        }
        #endregion

        #endregion

        #region  付费会员 状态变更通知任务
        /// <summary>
        /// 每次获取任务条数
        /// </summary>
        private const int _pushNotifyLimit = 200;

        /// <summary>
        /// 任务失败时的重新执行次数
        /// </summary>
        private const int _excuteCount = 3;

        /// <summary>
        /// 获取消息队列客户端
        /// </summary>
        private readonly IRabbitClient rabbitClient = MQClient.GetClient();


        /// <summary>
        /// redis 锁值
        /// </summary>
        private readonly string PUSHSTATISNOTIFY_LOCKKEY = "PushStatusChangeNotify";

        /// <summary>
        /// 付费会员 状态变更通知任务
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse> PushStatusChangeNotify()
        {
            var result = new JobResponse();
            try
            {

                bool isLocked = redisRep.LockeTake(PUSHSTATISNOTIFY_LOCKKEY, LOCKKEY_PREFIX, 30);
                if (!isLocked)
                {
                    result.Message = "正在执行中...";
                    LogUtil.GetInstance.LogInfo($"付费会员状态变更通知任务[PushStatusChangeNotify]:redis锁中");
                    return result;
                }

                var traceId = LogUtil.GetInstance.GetTraceId();
                await PushTask(traceId);
                redisRep.LockRelease(PUSHSTATISNOTIFY_LOCKKEY, LOCKKEY_PREFIX);
                return result;
            }
            catch (Exception ex)
            {
                redisRep.LockRelease(PUSHSTATISNOTIFY_LOCKKEY, LOCKKEY_PREFIX);
                LogUtil.GetInstance.LogError($"付费会员状态变更通知任务[PushStatusChangeNotify]", ex);
                result.Code = (int)CodeEnum.Error;
                result.Message = ex.Message;
                return result;
            }
        }

        /// <summary>
        /// 付费会员状态变更通知
        /// </summary>
        /// <param name="traceId">追踪ID</param>
        /// <returns></returns>
        private async Task PushTask(string traceId)
        {
            #region 基本数据获取
            //获取待处理的任务
            var mPlusNotifyList = await memberPlusService.GetListByWait(_pushNotifyLimit, _excuteCount);
            if (mPlusNotifyList == null || mPlusNotifyList.Count == 0)
            {
                LogUtil.GetInstance.LogInfo($"付费会员状态变更通知任务[PushStatusChangeNotify]:未获取到待处理的任务", traceId);
                return;
            }
            LogUtil.GetInstance.LogInfo($"付费会员状态变更通知任务[PushStatusChangeNotify]:获取到待处理的任务——{JsonConvert.SerializeObject(mPlusNotifyList)}", traceId);
            //获取其对应的付费会员信息
            var mPlusIDs = mPlusNotifyList.Select(x => x.MemberPlusID).ToList();
            var mPlusList = await memberPlusService.GetMemberPlusListByIDs(mPlusIDs);
            if (mPlusList == null || mPlusList.Count == 0)
            {
                return;
            }
            #endregion
            LogUtil.GetInstance.LogInfo($"付费会员状态变更通知任务[PushStatusChangeNotify]:获取到付费会员信息——{JsonConvert.SerializeObject(mPlusList)}", traceId);

            var nowTime = DateTime.Now;

            #region 发送到消息队列
            foreach (var notify in mPlusNotifyList)
            {
                bool publishResult = false;

                var memberPlus = mPlusList.FirstOrDefault(x => x.ID == notify.MemberPlusID);

                if (memberPlus == null)
                {
                    SetFail(notify, nowTime, "未查询到该付费会员信息");
                    LogUtil.GetInstance.LogError($"付费会员状态变更通知任务[PushStatusChangeNotify]:未查询到该付费会员信息——{JsonConvert.SerializeObject(notify)}", traceId);
                    continue;
                }

                //根据用户最后两条订单,根据创建时间倒叙        
                var LastOrder = await orderService.GetLastOrder(notify.MallID, memberPlus.UserID, notify.OperateType);

                if (LastOrder == null)
                {
                    LogUtil.GetInstance.LogError($"付费会员状态变更通知任务[PushStatusChangeNotify]:未查询订单信息——{JsonConvert.SerializeObject(notify)}", traceId);
                    SetFail(notify, nowTime, "未查询订单信息");
                    continue;
                }

                var priceSpec = await priceSpecService.GetByID(notify.MallID, LastOrder.SkuID);//获取价格规格信息

                var OldOrder = LastOrder;
                if (LastOrder.OperateType == Enum.MemberPlusOperateType.ExchangeCardLevel)
                {
                    OldOrder = await orderService.GetInvalidOrder(notify.MallID, memberPlus.UserID);
                }

                #region 生成通知DTO实体
                PushStatusChangeModel pushStatusChangeModel = new PushStatusChangeModel()
                {
                    RequestID = notify.ID.ToString(),
                    MallID = notify.MallID,
                    ChangeType = notify.OperateType,
                    BeforeCardLevelID = OldOrder.CardLevelID,
                    AfterCardLevelID = LastOrder.CardLevelID,
                    UserID = memberPlus.UserID,
                    FirstBuyTime = memberPlus.FirstBuyTime,
                    EventTime = notify.CreateTime,
                    ExpireTime = memberPlus.ExpireTime,
                    Desc = notify.Desc,
                    SkuID = LastOrder.SkuID,
                    SkuName = priceSpec == null ? "" : priceSpec.PriceSpecName
                };

                #endregion

                try
                {
                    string BeforeCardLevelName = await cardLevelService.GetCardLevelNameByID(pushStatusChangeModel.BeforeCardLevelID);
                    string AfterCardLevelName = await cardLevelService.GetCardLevelNameByID(pushStatusChangeModel.AfterCardLevelID);

                    pushStatusChangeModel.BeforeCardLevelName = BeforeCardLevelName;
                    pushStatusChangeModel.AfterCardLevelName = AfterCardLevelName;

                    publishResult = rabbitClient.Publish<PushStatusChangeModel>(pushStatusChangeModel, ConfigHelper.RabbitMq_MemberPlus_ChangeStatus_RouteKey, ConfigHelper.RabbitMq_MemberPro_Exchange);
                    notify.Response = publishResult ? "成功" : "失败";
                    LogUtil.GetInstance.LogInfo($"付费会员状态变更通知任务[PushStatusChangeNotify]:推送结果——{JsonConvert.SerializeObject(pushStatusChangeModel)}:{publishResult}", traceId);
                }
                catch (Exception ex)
                {
                    notify.Response = ex.ToString();
                    LogUtil.GetInstance.LogError($"付费会员状态变更通知任务[PushStatusChangeNotify]:消息推送出错——{ex.Message}", ex, traceId);
                }

                #region 处理任务执行结果
                notify.Request = Newtonsoft.Json.JsonConvert.SerializeObject(pushStatusChangeModel);
                notify.IsSuccess = publishResult;
                notify.UpdateTime = nowTime;
                notify.ExcuteCount += 1;
                await memberPlusService.FinishNotifyTask(notify);
                #endregion
            }
            #endregion

            //#region 开始执行下一批
            //if (mPlusNotifyList.Count >= _pushNotifyLimit)
            //{
            //    System.Threading.Thread.Sleep(20);
            //    await PushTask(mallIDList,traceId);
            //}
            //#endregion
        }

        /// <summary>
        /// 设置失败
        /// </summary>
        /// <param name="notify"></param>
        private async void SetFail(MemberPlusNotifyTask notify, DateTime nowTime, string message)
        {
            notify.Request = "";
            notify.Response = message;
            notify.IsSuccess = false;
            notify.UpdateTime = nowTime;
            notify.ExcuteCount += 1;
            await memberPlusService.FinishNotifyTask(notify);
        }
        #endregion

        #region 付费会员 状态变更 延迟通知任务
        /// <summary>
        /// 每次获取任务条数
        /// </summary>
        private const int DELAY_NOTIFY_TASK_LIMIT = 100;

        /// <summary>
        /// 延迟通知状态变更任务处理
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> DelayPushStatusNotify()
        {
            #region 获取一批待处理任务
            List<MemberPlusNotifyDelayTask> taskList = await mpnDelayTaskRep.GetListByWait(DELAY_NOTIFY_TASK_LIMIT);
            if (taskList.Count == 0)
            {
                return JobResponse.Ok(null, "未获取到需处理任务");
            }
            #endregion

            //获取其对应的订单信息（订单状态正常才需要发通知，否则就不用发通知了）
            List<Order> orderList = await orderService.GetOrderListByIDs(taskList.Select(x => x.OrderID).ToList());

            int successCount = 0;
            foreach (MemberPlusNotifyDelayTask task in taskList)
            {
                Order order = orderList.FirstOrDefault(x => x.ID == task.OrderID);
                if (order == null)
                {
                    await mpnDelayTaskRep.Finish(task.ID, "未获取到对应订单信息，直接完成任务");
                    continue;
                }
                //可能在真实续费时间生效前，该笔对应订单被退款或者因为其它原因失效了，所以一定要有此判断
                if (order.OrderStatus != Enum.OrderStatus.Payed)
                {
                    await mpnDelayTaskRep.Finish(task.ID, $"当前订单不处于“订单完成”状态（订单当前状态：{order.OrderStatus.GetDesc()}），直接完成任务");
                    continue;
                }

                //增加付费会员状态通知任务
                await memberPlusNotifyTaskRep.Add(task.NotifyTask);

                await mpnDelayTaskRep.Finish(task.ID, "任务执行成功");
                successCount++;
            }

            return JobResponse.Ok(null, $"任务处理结束，本次共获取到 {taskList.Count} 条任务，实际有 {successCount} 条任务执行成功");
        }
        #endregion
    }
}
