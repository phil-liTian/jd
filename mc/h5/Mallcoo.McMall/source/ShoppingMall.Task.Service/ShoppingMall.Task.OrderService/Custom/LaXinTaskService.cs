using Mc.HF.ContractModels;
using MongoDB.Driver;
using Raven.Message.RabbitMQ.Abstract;
using ShoppingMall.Entity.Custom.JDAct;
using ShoppingMall.Entity.Custom.LaXin;
using ShoppingMall.Entity.Custom.YOD;
using ShoppingMall.Enum.Custom;
using ShoppingMall.General;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.Core;
using ShoppingMall.Task.OrderService.Model.Custom;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Custom;
using ShoppingMall.Task.Repository.Custom.LaXin;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Service;
using ShoppingMall.Web.Util.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Custom
{
    /// <summary>
    /// 拉新活动任务
    /// </summary>
    public class LaXinTaskService
    {
        #region GetInstance
        private static Lazy<LaXinTaskService> _instance = new Lazy<LaXinTaskService>(() => new LaXinTaskService());
        public static LaXinTaskService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        /// <summary>
        /// 员工拉新活动任务
        /// </summary>
        private StaffLaXinTaskRepository laXinTaskRep => RepositoryContainer.Resolve<StaffLaXinTaskRepository>();


        /// <summary>
        /// 员工拉新活动
        /// </summary>
        private StaffLaXinActivityRepository laXinActivityRep => RepositoryContainer.Resolve<StaffLaXinActivityRepository>();

        /// <summary>
        /// 拉新活动配置
        /// </summary>
        private StaffLaXinActConfigRepository laXinActConfigRep => RepositoryContainer.Resolve<StaffLaXinActConfigRepository>();

        private StaffLaXinReceiveAwardTaskRepository staffLaXinReceiveAwardTaskRep => RepositoryContainer.Resolve<StaffLaXinReceiveAwardTaskRepository>();

        /// <summary>
        /// 用户来源（仅酉无忌）
        /// </summary>
        private CustomUserSourceRepository customUserSourceRep => RepositoryContainer.Resolve<CustomUserSourceRepository>();

        /// <summary>
        /// 获取消息队列客户端
        /// </summary>
        private static readonly IRabbitClient rabbitClient = MQClient.GetClient();

        #endregion

        private int limit = 10;
        private int maxExecuteCount = 3;

        /// <summary>
        /// 生成员工拉新活动数据
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> Job()
        {
            var tasks = laXinTaskRep.GetList(limit, maxExecuteCount);
            if (tasks.Count == 0)
            {
                return JobResponse<string>.Ok("暂无任务数据");
            }
            using (UnitOfWork work = new UnitOfWork())
            {
                foreach (var task in tasks)
                {
                    var config = laXinActConfigRep.GetOne(task.MallID);
                    if (config == null)
                    {
                        UpdateTaskStatus(task.ID, ExecuteStatusEnum.ExecuteSuccess, "无活动配置");
                        continue;
                    }
                    if (config.EndTime < DateTime.Now)
                    {
                        UpdateTaskStatus(task.ID, ExecuteStatusEnum.ExecuteSuccess, "活动时间结束");
                        continue;
                    }
                    var drpUser = work.DrpUserRep.Get(x => x.UID == task.UID && x.Status == 1);
                    long userId = CheckUserIdentity(work, drpUser, task.UID);
                    if (userId == 0)
                    {
                        UpdateTaskStatus(task.ID, ExecuteStatusEnum.ExecuteSuccess, "不满足分享官条件");
                        continue;
                    }
                    //判断用户已经创建
                    var laxin = laXinActivityRep.GetOne(task.MallID, userId);
                    if (laxin != null)
                    {
                        UpdateTaskStatus(task.ID, ExecuteStatusEnum.ExecuteSuccess, "已创建");
                        continue;
                    }
                    Mall.Entity.User user = null;
                    try
                    {
                        //获取用户信息
                        user = CommonHelper.GetUserByID(task.MallID, userId);
                        //判断用户是否满足 excel 名单
                        var res = await CheckDistributionListService.GetInstance.Execute(new ThirdParty.Service.Impl.ShoppingDistribute.Request.CheckDistributionListRequest
                        {
                            Mobile = user.Mobile,
                            ProjectID = task.MallID
                        }, task.MallID, user.Mobile);
                        if (res.BizCode != 1)
                        {
                            UpdateTaskStatus(task.ID, ExecuteStatusEnum.ExecuteSuccess, "不在名单中");
                            continue;
                        }
                    }
                    catch (Exception)
                    {
                        UpdateTaskStatus(task.ID, ExecuteStatusEnum.ExecuteFail, "获取用户信息失败");
                        continue;
                    }
                    if (user == null)
                    {
                        UpdateTaskStatus(task.ID, ExecuteStatusEnum.ExecuteFail, "获取用户信息失败");
                        continue;
                    }

                    var newConfig = laXinActConfigRep.FindOneAndUpdate(x => x.MallID == task.MallID
                    && x.Status == Mallcoo.Lib.Enum.Status.Normal
                     && x.RemainQty > 0, x => x.Inc(t => t.RemainQty, -1).Set(t => t.UpdateTime, DateTime.Now));
                    var entity = new StaffLaXinActivity();
                    if (newConfig != null)
                    {
                        config = newConfig;
                    }
                    else
                    {
                        entity.NoCertifcate = true;
                    }
                    entity.ShareTotalQty = config.ShareQty;
                    entity.RemainShareQty = config.ShareQty;
                    entity.ActConfigID = config.ID;
                    entity.Batch = config.Batch;
                    entity.StartTime = config.StartTime;
                    entity.EndTime = config.EndTime;
                    entity.MallID = task.MallID;
                    entity.UID = userId;
                    entity.Mobile = user.Mobile;
                    entity.NickName = user.NickName;

                    laXinActivityRep.Insert(entity);
                    UpdateTaskStatus(task.ID, ExecuteStatusEnum.ExecuteSuccess, "创建成功");
                    
                    //保存用户来源
                    SaveUserSource(task, userId, entity);
                    continue;
                }
            }

            return JobResponse<string>.Ok("执行成功");
        }

        /// <summary>
        /// 保存用户来源
        /// </summary>
        /// <param name="task"></param>
        /// <param name="userId"></param>
        /// <param name="entity"></param>
        private void SaveUserSource(StaffLaXinTask task, long userId, StaffLaXinActivity entity)
        {
            if (!entity.NoCertifcate)
            {
                customUserSourceRep.Insert(new Entity.Custom.CustomUserSource(task.MallID, userId, 0, CustomSourceType.StaffOrder));
            }
        }

        /// <summary>
        /// 判断用户是否为分享官
        /// </summary>
        /// <param name="work"></param>
        /// <param name="drpUser"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        private long CheckUserIdentity(UnitOfWork work, DrpUser drpUser, long uid)
        {
            //当前用户是员工分享官
            if (drpUser != null && drpUser.Type == DrpUserType.Staff && drpUser.SecType == DrpUserType.Distributor)
            {
                return drpUser.UID;
            }
            //当前用户是分享官
            if (drpUser != null && drpUser.Type == DrpUserType.Distributor)
            {
                return drpUser.UID;
            }
            //查看绑定上级
            var drpBind = work.DrpCustomerBindRep.Get(x => x.CustomerID == uid && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (drpBind == null)
            {
                return 0;
            }
            drpUser = work.DrpUserRep.Get(x => x.UID == drpBind.UserID && x.Status == 1);
            //上级是员工分享官
            if (drpUser != null && drpUser.Type == DrpUserType.Staff && drpUser.SecType == Enum.Custom.DrpUserType.Distributor)
            {
                return drpUser.UID;
            }
            //上级是分享官
            if (drpUser != null && drpUser.Type == DrpUserType.Distributor)
            {
                return drpUser.UID;
            }
            return 0;
        }

        private void UpdateTaskStatus(long id, ExecuteStatusEnum executeSuccess, string msg)
        {
            laXinTaskRep.UpdateOne(x => x.ID == id, x => x.Set(t => t.ExecuteStatus, executeSuccess).Set(t => t.ExecuteTime, DateTime.Now).Inc(t => t.ExecuteCount, 1)
            .Set(t => t.Msg, msg));
        }


        #region 拉新奖励
        /// <summary>
        /// 获取的待处理任务的数量
        /// </summary>
        private const int GET_BATCH_WAIT_LIMIT = 100;

        /// <summary>
        /// 任务最大执行次数
        /// </summary>
        private const int HANDLE_MAX_COUNT = 3;
        public JobResponse<string> PushAwardJob()
        {

            //获取一批待处理任务
            List<StaffLaXinReceiveAwardTask> taskList = staffLaXinReceiveAwardTaskRep.GetBatchWait(GET_BATCH_WAIT_LIMIT, HANDLE_MAX_COUNT);
            if (taskList.Count == 0)
            {
                return JobResponse.Ok(null, "未获取到任何需处理任务");
            }
            //循环处理任务
            foreach (StaffLaXinReceiveAwardTask task in taskList)
            {
                //发送到MQ
                JobResponse<bool> response = SendMQ(task);

                //结束任务
                staffLaXinReceiveAwardTaskRep.Finish(task.ID, response.Data ? Enum.Custom.ExecuteStatusEnum.ExecuteSuccess : Enum.Custom.ExecuteStatusEnum.WaitExecute, response.Message);
            }

            return JobResponse.Ok(null, $"处理完成，本次共获取 {taskList.Count} 条任务");
        }

        private JobResponse<bool> SendMQ(StaffLaXinReceiveAwardTask task)
        {
            //生成消息体Model
            WeChatActNotifyModel model = new WeChatActNotifyModel()
            {
                MallID = task.MallID,
                UID = task.UID,
                NickName = task.NickName,
                NotifyTime = task.CreateTime
            };

            bool publishResult = rabbitClient.Publish<WeChatActNotifyModel>(model, WebConfig.RabbitMq_ShoppingMall_YOS_StaffLaXinActivity, WebConfig.RabbitMq_ShoppingMall_Exchange);
            return JobResponse<bool>.Ok(publishResult, "推送消息");
        }
        #endregion

    }
}
