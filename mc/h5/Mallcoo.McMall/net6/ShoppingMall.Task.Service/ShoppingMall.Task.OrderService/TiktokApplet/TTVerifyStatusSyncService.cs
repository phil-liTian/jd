using Mc.HF.ContractModels;
using Mc.HF.Staging;
using Mc.HF.Staging.Client.Factories;
using Mc.Mall.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Tiktok;
using ShoppingMall.General.GeneralRepository;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Tiktok;
using ShoppingMall.ThirdParty.Service.Impl.McOpenService.Service;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Service;

namespace ShoppingMall.Task.OrderService.DouYin
{
    /// <summary>
    /// 抖音核销状态同步
    /// </summary>
    public class TTVerifyStatusSyncService
    {
        #region GetInstance

        private static Lazy<TTVerifyStatusSyncService> _instance = new Lazy<TTVerifyStatusSyncService>(() => new TTVerifyStatusSyncService());

        public static TTVerifyStatusSyncService GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion


        #region 仓储
        /// <summary>
        /// 商场抖音小程序配置
        /// </summary>
        private TiktokAppletConfigRepository tiktokAppletConfigRep => RepositoryContainer.Resolve<TiktokAppletConfigRepository>();

        /// <summary>
        /// 抖音订单核销状态同步任务
        /// </summary>
        private TTVerifyStatusSyncTaskRepository tTVerifyStatusSyncTaskRep => RepositoryContainer.Resolve<TTVerifyStatusSyncTaskRepository>();

        private ShopShowConfigRepository showConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();

        private CouponOrderDetailRepository couponOrderDetailRep => RepositoryContainer.Resolve<CouponOrderDetailRepository>();

        private MallConfigRepository mallConfigRep => RepositoryContainer.Resolve<MallConfigRepository>();

        private TiktokAppletRefundAutoTaskRepository tiktokAppletRefundAutoTaskRep => RepositoryContainer.Resolve<TiktokAppletRefundAutoTaskRepository>();

        private TiktokAppletOrderRepository tiktokAppletOrderRep => RepositoryContainer.Resolve<TiktokAppletOrderRepository>();

        private TiktokAppletQueryTaskRepository tiktokAppletQueryTaskRep => RepositoryContainer.Resolve<TiktokAppletQueryTaskRepository>();
        #endregion


        /// <summary>
        /// 抖音券状态同步任务
        /// </summary>
        /// <param name="type">1 核销状态同步 2 撤销同步</param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<JobResponse<string>> VerifyTask(int type, int limit)
        {
            var tasks = tTVerifyStatusSyncTaskRep.GetList(type, limit,100);
            if (tasks.Count == 0)
            {
                return JobResponse<string>.Ok("暂无可执行任务");
            }
            var appID = WebConfig.TSPAppID;
            var traceId = Loger.GetInstance.GetTraceId();
            var taskIds = tasks.Select(x => x.ID).ToList();
            tTVerifyStatusSyncTaskRep.UpdateMany(x => taskIds.Contains(x.ID), x => x
                .Set(t => t.ExecuteStatus, Enum.Custom.ExecuteStatusEnum.Executing)
                .Inc(t => t.ExecuteCount, 1)
                .Set(t => t.ExecuteTime, DateTime.Now));
            var request = tasks.Select(x => new StagingRequestString
            {
                AppID = appID,
                MallID = x.MallID,
                Data = x.ID,
                RouteUrl = "/TiktokApplet/VerifySync/item",
                Suffix = "TiktokApplet_VerifySync",
                TraceID = traceId,
            }).ToList();
            try
            {
                if (type == 2)
                {
                    request = tasks.Select(x => new StagingRequestString
                    {
                        AppID = appID,
                        MallID = x.MallID,
                        Data = x.ID,
                        RouteUrl = "/TiktokApplet/CancelVerifySync/item",
                        Suffix = "TiktokApplet_CancelVerifySync",
                        TraceID = traceId,
                    }).ToList();
                }
                var result = StagingServiceFactory.Instance.SendBatch(request);
                if (!result.IsSuccess)
                {
                    tTVerifyStatusSyncTaskRep.UpdateMany(x => taskIds.Contains(x.ID), x => x
                        .Set(t => t.ExecuteStatus, Enum.Custom.ExecuteStatusEnum.WaitExecute)
                        .Inc(t => t.ExecuteCount, -1)
                        .Set(t => t.ExecuteTime, DateTime.Now));
                    return JobResponse<string>.Bad($"执行错误");
                }
            }
            catch (Exception ex)
            {
                tTVerifyStatusSyncTaskRep.UpdateMany(x => taskIds.Contains(x.ID), x => x
                    .Set(t => t.ExecuteStatus, Enum.Custom.ExecuteStatusEnum.WaitExecute)
                    .Inc(t => t.ExecuteCount, -1)
                    .Set(t => t.ExecuteTime, DateTime.Now));
                return JobResponse<string>.Bad($"执行错误:{ex.Message}");
            }

            return JobResponse<string>.Ok("执行成功");
        }

        /// <summary>
        /// 核销状态同步
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<JobResponse<string>> VerifySync(JobRequestString request)
        {
            var task = tTVerifyStatusSyncTaskRep.Get(x => x.ID == request.Data && x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.Executing, readPreference: ReadPreference.PrimaryPreferred);
            if (task == null)
            {
                return JobResponse<string>.Ok("未查询到指定任务");
            }

            Entity.Order order = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.Get(x => x.ID == task.OrderID);
            }
            if (order == null || order.DataSource != DataSource.TiktokApplet)
            {
                tTVerifyStatusSyncTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, $"非抖音订单无需处理", 1);
                return JobResponse<string>.Ok("无需求处理");
            }

            var config = tiktokAppletConfigRep.Get(x => x.MallID == task.MallID && x.Status == Status.Normal);
            if (config == null)
            {
                tTVerifyStatusSyncTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, $"商场未配置抖音AppID：{task.MallID};", 1);
                return JobResponse<string>.Ok($"商场未配置抖音AppID：{task.MallID};");
            }
            string poiId = "";
            if (task.Verification != 3 || !config.OpenSubAccount)
            {
                poiId = config.ThirdShopID;
            }
            else
            {
                var res = await GetThirdCodeByShopIDService.GetInstance.Execute(new ThirdParty.Service.Impl.McOpenService.Request.GetThirdCodeByShopIDRequest(task.MallID, task.OperatorShopID, "tiktokads", 2), task.MallID);
                // 商户核销 需要接口获取
                if (res.Code != 1)
                {
                    tTVerifyStatusSyncTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, GetNextExecuteTime(task), $"获取商户门店ID失败：{res.Message};", 1);
                    return JobResponse<string>.Bad($"获取商户门店ID失败：{res.Message};");
                }
                poiId = res.Data?.FirstOrDefault(x => x.ShopID == task.OperatorShopID)?.ShopCode ?? config.ThirdShopID;
            }
            var couponDetail = couponOrderDetailRep.Get(x => x.ID == task.CouponOrderDetailID);

            string shopName = "";
            long shopId = 0;
            if (task.OperatorShopID > 0)
            {
                var response = Mc.MallService.Client.APIClient.GetInstance.GetShopFlxList(new Mc.MallService.ContractModel.Request.GetShopFlxListRequest { MallID = config.MallID, PageIndex = 1, PageSize = 1, ShopIDList = new List<long> { task.OperatorShopID } });
                var data = response.Data?.Data?.Data ?? null;
                if (data == null || data.Count == 0)
                {
                    tTVerifyStatusSyncTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, GetNextExecuteTime(task), $"获取商户信息失败：{response.Data?.Message ?? ""};", 1);
                    return JobResponse<string>.Bad($"获取商户信息失败：{response.Data?.Message ?? ""};");
                }
                var shop = data.FirstOrDefault(o => o.ID == task.OperatorShopID);
                if (shop == null)
                {
                    tTVerifyStatusSyncTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, GetNextExecuteTime(task), $"获取商户信息失败：{response.Data?.Message ?? ""};", 1);
                    return JobResponse<string>.Bad($"获取商户信息失败：{response.Data?.Message ?? ""};");
                }
                shopName = shop?.Name ?? "";
                //var shopRes = Mc.MallService.Client.APIClient.GetInstance.GetShopInfo(new Mc.MallService.ContractModel.Request.GetShopInfoRequest { MallID = config.MallID, ShopId = task.OperatorShopID, IsIgoredStatus = true });
                //if (shopRes.Code != 1)
                //{
                //    tTVerifyStatusSyncTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now.AddSeconds(5), $"获取商户信息失败：{shopRes.Message};", 1);
                //    return JobResponse<string>.Bad($"获取商户信息失败：{shopRes.Message};");
                //}
                //shopName = shopRes.Data?.Data?.Name ?? "";
                shopId = task.OperatorShopID;
            }
            else
            {
                var mallRes = Mc.MallService.Client.APIClient.GetInstance.GetMallInfo(new Mc.MallService.ContractModel.Request.GetMallInfoRequest { MallID = task.OperatorMalllID });
                if (mallRes.Code != 1)
                {
                    tTVerifyStatusSyncTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, GetNextExecuteTime(task), $"获取商场信息失败：{mallRes.Message};", 1);
                    return JobResponse<string>.Bad($"获取商户信息失败：{mallRes.Message};");
                }
                shopName = mallRes.Data?.Data?.Name ?? "";
                shopId = task.OperatorMalllID;
            }

            var verifyRes = await VerifyStatusSyncService.GetInstance.Execute(new VerifyStatusSyncRequest
            {
                OutOrderNo = order.OrderTradeNo,
                UseAll = false,
                PoiInfo = "{\"shop_name\":\"" + shopName + "\",\"ext_valid_shop_id\":\"" + shopId + "\",\"valid_poi_id_str\":\"" + poiId + "\"}",
                ItemOrderList = new List<ItemOrder> {
                            new ItemOrder{
                                ItemOrderId=couponDetail.ThirdItemOrderID
                            }
                        }
            }, config.MallID, config.ClientToken, couponDetail.VCode);
            if (!verifyRes.Data.IsSuccess())
            {
                if (task.ExecuteCount > 5)
                {
                    Loger.GetInstance.LogError($"抖音券核销状态报错：{couponDetail.VCode}");
                }
                tTVerifyStatusSyncTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, GetNextExecuteTime(task), $"核销状态同步失败：{couponDetail.OrderID}：{couponDetail.VCode}-{verifyRes.Data.Description};", 0);
                return JobResponse<string>.Bad($"核销状态同步失败：{couponDetail.OrderID}：{couponDetail.VCode}-{verifyRes.Data.Description};");
            }
            string verifyId = verifyRes.Data.verify_results.FirstOrDefault().verify_id;
            string certificateId = verifyRes.Data.verify_results.FirstOrDefault().certificate_id;
            couponOrderDetailRep.UpdateOne(x => x.ID == couponDetail.ID, x => x.Set(t => t.ThirdVerifyID, verifyId).Set(t => t.CertificateID, certificateId));
            tTVerifyStatusSyncTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, $"执行完成", 0);

            return JobResponse<string>.Ok("执行成功");
        }

        /// <summary>
        /// 获取下次执行时间
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private DateTime GetNextExecuteTime(TiktokVerifyStatusSyncTask task)
        {
            int seconds = 10;
            Random random = new Random();
            if (task.ExecuteCount < 5)
            {
                seconds = random.Next(10, 30);
            }
            else if (task.ExecuteCount < 10)
            {
                seconds = random.Next(30, 60);
            }
            else
            {
                seconds = random.Next(60, 300);
            }
            return DateTime.Now.AddSeconds(seconds);
        }

        /// <summary>
        /// 撤销核销状态同步
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<JobResponse<string>> CancelVerifySync(JobRequestString request)
        {
            var task = tTVerifyStatusSyncTaskRep.Get(x => x.ID == request.Data && x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.Executing, readPreference: ReadPreference.PrimaryPreferred);
            if (task == null)
            {
                return JobResponse<string>.Bad("未查询到指定任务");
            }
            var couponDetail = couponOrderDetailRep.Get(x => x.ID == task.CouponOrderDetailID);
            using (UnitOfWork work = new UnitOfWork())
            {
                var order = work.OrderRep.Get(x => x.ID == task.OrderID);
                if (order == null || order.DataSource != DataSource.TiktokApplet)
                {
                    tTVerifyStatusSyncTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, $"非抖音订单无需处理", 1);
                    return JobResponse<string>.Ok("无需求处理");
                }
                var config = tiktokAppletConfigRep.Get(x => x.MallID == task.MallID && x.Status == Status.Normal);
                if (config == null)
                {
                    tTVerifyStatusSyncTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, $"商场未配置抖音AppID：{task.MallID};", 1);
                    return JobResponse<string>.Ok($"商场未配置抖音AppID：{task.MallID};");
                }
                var ttOrder = tiktokAppletOrderRep.Get(x => x.OrderID == order.ID);
                tTVerifyStatusSyncTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.Executing, DateTime.Now, $"执行中", 1);
                var res = await VerifyCancelService.GetInstance.Execute(new VerifyCancelRequest
                {
                    OrderId = ttOrder.TiktokOrderID,
                    CertificateId = couponDetail.CertificateID,
                    VerifyId = couponDetail.ThirdVerifyID
                }, config.MallID, config.ClientToken, couponDetail.VCode);
                if (!res.Data.IsSuccess())
                {
                    tTVerifyStatusSyncTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now.AddMinutes(1), $"撤销核销状态同步失败：{couponDetail.OrderID}：{couponDetail.VCode}-{res.Data.Description};", 0);
                    return JobResponse<string>.Bad($"撤销核销状态同步失败：{couponDetail.OrderID}：{couponDetail.VCode}-{res.Data.Description};");
                }
                tTVerifyStatusSyncTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, $"执行完成", 0);
            }
            return JobResponse<string>.Ok("执行成功");
        }


        /// <summary>
        /// 抖音退单自动驳回任务
        /// </summary>
        /// <param name="type">1 过期自动退 2 自动驳回</param>
        /// <param name="limit"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<JobResponse<string>> AutoRejcetJob(int type, int limit)
        {
            var tasks = tiktokAppletRefundAutoTaskRep.GetList(type, limit, 10);
            if (tasks.Count == 0)
            {
                return JobResponse<string>.Ok("暂无可执行任务");
            }
            var mallIds = tasks.Select(x => x.MallID).Distinct().ToList();
            var configs = tiktokAppletConfigRep.GetList(x => mallIds.Contains(x.MallID));
            foreach (var task in tasks)
            {
                var config = configs.FirstOrDefault(x => x.MallID == task.MallID);
                if (type == 1)
                {
                    ReturnOrder returnOrder = null;
                    using (UnitOfWork work = new UnitOfWork())
                    {
                        returnOrder = work.ReturnOrderRep.Get(x => x.MallID == task.MallID && x.RefundNo == task.RefundNo);
                    }
                    if (returnOrder == null)
                    {
                        tiktokAppletRefundAutoTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now.AddMinutes(5), $"未获取到对应的退款单:-{task.RefundNo};", 1);
                        return JobResponse<string>.Bad($"未获取到对应的退款单:-{task.RefundNo};");
                    }
                    var adRes = ShoppingMall.Service.Client.APIClient.GetInstance.AutoApproveAndDelivered(new ContractModel.ReturnOrder.Request.AutoApproveAndDeliveredRequest
                    {
                        OrderReturnID = returnOrder.ID,
                    });
                    if (adRes.Code != 1)
                    {
                        tiktokAppletRefundAutoTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now.AddMinutes(5), $"自动审批失败:-{adRes.Message};", 1);
                        return JobResponse<string>.Bad($"自动审批失败:-{adRes.Message};");
                    }
                    var auditRes = await RefundAuditSyncService.GetInstance.Execute(new RefundAuditSyncRequest
                    {
                        OutRefundNo = task.RefundNo,
                        RefundAuditStatus = 1,
                    }, config.MallID, config.ClientToken, task.RefundNo);
                    if (!auditRes.Data.IsSuccess())
                    {
                        tiktokAppletRefundAutoTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now.AddMinutes(5), $"同步退款审核状态失败:-{auditRes.Data.Description};", 1);
                        Loger.GetInstance.LogError($"退款单同步审核状态失败:{task.RefundNo}");
                        return JobResponse<string>.Bad($"同步退款审核状态失败:-{auditRes.Data.Description};");
                    }
                    tiktokAppletRefundAutoTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, $"执行完成", 1);
                    //插入查询任务
                    //tiktokAppletQueryTaskRep.Insert(new TiktokAppletQueryTask(returnOrder.MallID, 2, returnOrder.RefundNo));
                    continue;
                }

                var res = await RefundAuditSyncService.GetInstance.Execute(new RefundAuditSyncRequest
                {
                    OutRefundNo = task.RefundNo,
                    DenyMessage = task.RejectReson,
                    RefundAuditStatus = 2
                }, task.MallID, config.ClientToken, "");
                if (!res.Data.IsSuccess())
                {
                    Loger.GetInstance.LogError($"退款单自动驳回失败:{task.RefundNo}");
                    tiktokAppletRefundAutoTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now.AddMinutes(5), $"驳回失败:-{res.Data.Description};", 1);
                    return JobResponse<string>.Bad($"驳回失败:-{res.Data.Description};");
                }
                tiktokAppletRefundAutoTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, $"执行完成", 1);
            }
            return JobResponse<string>.Ok("执行完成");
        }
    }
}
