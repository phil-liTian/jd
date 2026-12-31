using Mc.HF.ContractModels;
using ShoppingMall.Code;
using ShoppingMall.Entity.JDVOP;
using ShoppingMall.Entity.McProduct;
using ShoppingMall.Enum.JDVOP;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.JDVOP.Msg;
using ShoppingMall.Task.Repository.JDVOP;
using ShoppingMall.Task.Repository.McProduct;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response;

namespace ShoppingMall.Task.OrderService.JDVOP
{
    /// <summary>
    /// JDVOP 消息处理service
    /// </summary>
    public class JDVOPMsgService
    {
        #region GetInstance
        private static Lazy<JDVOPMsgService> _instance = new Lazy<JDVOPMsgService>(() => new JDVOPMsgService());
        private JDVOPMsgService()
        {
            allTypeList.AddRange(productTypeList);
            allTypeList.AddRange(orderTypeList);
        }
        public static JDVOPMsgService GetInstance => _instance.Value;
        #endregion

        #region 变量
        /// <summary>
        /// VOP消息实体仓储
        /// </summary>
        private JDVOPMsgTaskRepository JDVOPMsgTaskRep => RepositoryContainer.Resolve<JDVOPMsgTaskRepository>();

        /// <summary>
        /// 商品中心 消息
        /// </summary>
        private ThirdMsgTaskRepository ThirdMsgTaskRep => RepositoryContainer.Resolve<ThirdMsgTaskRepository>();

        /// <summary>
        /// 需要处理的消息类型 - 商品模块
        /// </summary>
        private readonly List<JDVOPMsgType> productTypeList = new List<JDVOPMsgType>() {
            JDVOPMsgType.ProductPriceChange
            ,JDVOPMsgType.ProductSaleStatusChange
            ,JDVOPMsgType.ProductInfoChange // 需要同步 商品起售数量
            ,JDVOPMsgType.ProductPoolsAddOrDelProduct//商品移入移出商品库
        };

        /// <summary>
        /// 需要处理的消息类型 - 订单模块
        /// </summary>
        private readonly List<JDVOPMsgType> orderTypeList = new List<JDVOPMsgType>() {
             JDVOPMsgType.OrderSplit
            //,JDVOPMsgType.OrderCancel 目前用不到此节点
            ,JDVOPMsgType.PayFail
            ,JDVOPMsgType.DeliverOrderCreateOK
            //,JDVOPMsgType.OrderComplete 目前用不到此节点
            ,JDVOPMsgType.RequestNoteStepChange
            ,JDVOPMsgType.RequestNoteRefundComplete
        };

        /// <summary>
        /// 需要处理的消息类型 - 全部
        /// </summary>
        private readonly List<JDVOPMsgType> allTypeList = new List<JDVOPMsgType>();

        /// <summary>
        /// 每批次获取的待处理任务数量
        /// </summary>
        private const int TASK_GET_AWAIT_LIMIT = 10;

        /// <summary>
        /// 任务最大执行次数
        /// </summary>
        private const int TASK_HANDLE_MAX_COUNT = 4;
        #endregion

        #region 消息查询
        /// <summary>
        /// 消息查询
        /// </summary>
        /// <returns></returns>
        public JobResponse<string> QueryMsgList()
        {
            JDVOPRpcResult<List<VopBizTransMessageModel>> queryMsgResult = JDVOPService.GetInstance.QueryTransByVopNormal();
            if (!queryMsgResult.Success)
            {
                //经常接口报错，不做hangfire提醒了，直接看接口日志
                return JobResponse.Ok(null, $"{queryMsgResult.ResultMessage}【{queryMsgResult.ResultCode}】");
            }
            if (queryMsgResult.Result == null || queryMsgResult.Result.Count == 0)
            {
                return JobResponse.Ok(null, "未获取到任何消息");
            }

            //过滤掉不需要处理的类型
            List<VopBizTransMessageModel> bizMsgModelList = queryMsgResult.Result.Where(x => allTypeList.Contains((JDVOPMsgType)x.Type)).ToList();

            //将消息保存成本地任务
            List<JDVOPMsgTask> taskList = SaveTasks(bizMsgModelList);

            //将本次获取的消息从JDVOP中全部删除
            IEnumerable<string> msgIds = queryMsgResult.Result.Select(x => x.Id.ToString());
            JobResponse<string> msgDeleteResult = MsgDelete(msgIds);
            if (msgDeleteResult.Code != CodeEnum.Success.GetValue())
            {
                //将保存的任务回滚
                JDVOPMsgTaskRep.RollBackBatch(taskList);
                return msgDeleteResult;
            }

            return JobResponse.Ok(null, $"消息任务存储完成，本次共获取到 {queryMsgResult.Result.Count} 条消息，过滤后，共转化为 {taskList.Count} 条任务");
        }

        /// <summary>
        /// 将消息保存成任务
        /// </summary>
        /// <param name="bizMsgModelList"></param>
        /// <returns></returns>
        private List<JDVOPMsgTask> SaveTasks(List<VopBizTransMessageModel> bizMsgModelList)
        {
            List<JDVOPMsgTask> taskList = new List<JDVOPMsgTask>(bizMsgModelList.Count);

            if (bizMsgModelList.Count == 0)
            {
                return taskList;
            }
            List<third_msg_task> _taskList = new List<third_msg_task>(bizMsgModelList.Count);
            foreach (VopBizTransMessageModel bizMsgModel in bizMsgModelList)
            {
                JDVOPMsgTask task = new JDVOPMsgTask()
                {
                    MsgID = bizMsgModel.Id.ToString(),
                    ClientId = bizMsgModel.ClientId.ToString(),
                    Content = bizMsgModel.Content,
                    Type = (JDVOPMsgType)bizMsgModel.Type,
                    VOPCreated = bizMsgModel.Created,
                    VOPUpdated = bizMsgModel.Updated,
                    Yn = bizMsgModel.Yn,
                    CreateTime = DateTime.Now,
                    UpdateTime = DateTime.Now
                };
                taskList.Add(task);
                try
                {
                    _taskList.Add(ConvertMsg(bizMsgModel));
                }
                catch (Exception ex)
                {

                }
            
            }
            JDVOPMsgTaskRep.AddBatch(taskList);
            ThirdMsgTaskRep.InsertBatch(_taskList);
            return taskList;
        }



        /// <summary>
        /// 删除消息
        /// </summary>
        /// <param name="taskList"></param>
        /// <returns></returns>
        private JobResponse<string> MsgDelete(IEnumerable<string> msgIds)
        {
            JDVOPRpcResult<bool> deleteResult = JDVOPService.GetInstance.DeleteClientMsgByIdList(msgIds);
            if (!deleteResult.Success || !deleteResult.Result)
            {
                return JobResponse.Bad(null, $"删除消息失败：{deleteResult.ResultMessage}【{deleteResult.ResultCode}】");
            }

            return JobResponse.Ok(null);
        }
        #endregion



        #region 消息任务处理

        /// <summary>
        /// 商品模块分组的消息处理
        /// </summary>
        /// <returns></returns>
        public JobResponse<string> HandleProductMsg()
        {
            #region 获取待处理任务
            List<JDVOPMsgTask> taskList = JDVOPMsgTaskRep.GetWaitList(productTypeList, TASK_HANDLE_MAX_COUNT, TASK_GET_AWAIT_LIMIT);
            if (taskList.Count == 0)
            {
                return JobResponse.Ok(null, "未获取到任何需处理数据");
            }
            #endregion

            //批量消息处理
            return BatchMsgHandle(taskList);
        }

        /// <summary>
        /// 订单模块分组的消息处理
        /// </summary>
        /// <returns></returns>
        public JobResponse<string> HandleOrderMsg()
        {
            #region 获取待处理任务
            List<JDVOPMsgTask> taskList = JDVOPMsgTaskRep.GetWaitList(orderTypeList, TASK_HANDLE_MAX_COUNT, TASK_GET_AWAIT_LIMIT);
            if (taskList.Count == 0)
            {
                return JobResponse.Ok(null, "未获取到任何需处理数据");
            }
            #endregion

            //批量消息处理
            return BatchMsgHandle(taskList);
        }

        /// <summary>
        /// 批量消息处理
        /// </summary>
        /// <param name="taskList"></param>
        /// <returns></returns>
        private JobResponse<string> BatchMsgHandle(List<JDVOPMsgTask> taskList)
        {
            foreach (JDVOPMsgTask task in taskList)
            {
                //任务执行中
                JDVOPMsgTaskRep.Process(task.ID);

                IJDVOPMsgHandle msgHandle = JDVOPMsgFactory.Get(task.Type);
                if (msgHandle == null)
                {
                    JDVOPMsgTaskRep.Finish(task.ID, true, "未找到对应处理程序，直接置为成功");
                    continue;
                }

                //处理任务
                JobResponse<string> jobResponse = msgHandle.HandleMsg(task);

                //任务结束
                JDVOPMsgTaskRep.Finish(task.ID, jobResponse.Code == (int)CodeEnum.Success, jobResponse.Message);
            }

            return JobResponse.Ok(null, $"本次共处理 {taskList.Count} 条任务");
        }
        #endregion



        #region 商品中心 消息

        /// <summary>
        /// 测试数据库连通性
        /// </summary>
        /// <returns></returns>
        public long GetMsgCount() {
            return ThirdMsgTaskRep.Count(x=>x.Type!=0);
        }

        private third_msg_task ConvertMsg(VopBizTransMessageModel bizMsgModel)
        {
            var task = new third_msg_task();
            task.Type = GetType(bizMsgModel.Type);
            task.MsgId = bizMsgModel.Id.ToString();
            task.Yn = bizMsgModel.Yn;
            task.Content = bizMsgModel.Content;
            task.ClientId = bizMsgModel.ClientId.ToString();
            return task;
        }

        private int GetType(int type)
        {
            switch (type)
            {
                case 2:
                    return ThirdMessageType.Price_Change.GetValue();
                case 4:
                    return ThirdMessageType.Sale_Change.GetValue();
                case 6:
                    return ThirdMessageType.PoolsAddOrDelProduct.GetValue();
                case 16:
                    return ThirdMessageType.Product_Info.GetValue();
                case 1:
                    return ThirdMessageType.Split_Order.GetValue();
                case 14:
                    return ThirdMessageType.PayFail_Order.GetValue();
                case 12:
                    return ThirdMessageType.Send_Order.GetValue();
                case 104:
                    return ThirdMessageType.Apply_ASF.GetValue();
                case 119:
                    return ThirdMessageType.Complete_ASF.GetValue();
                default:
                    return 0;
            }
        }
        #endregion

    }


    public enum ThirdMessageType
    {
        Price_Change = 1,
        Sale_Change = 2,
        Product_Info = 3,
        PoolsAddOrDelProduct=4,
        Split_Order = 101,
        PayFail_Order = 102,
        Send_Order = 103,
        Apply_ASF = 201,
        Complete_ASF = 202
    }
}
