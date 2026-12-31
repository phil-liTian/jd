using Mallcoo.Lib.Enum;
using Mc.HF.ContractModels;
using ShoppingMall.Enum.BatchCustom;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.BatchCustom.Event;
using ShoppingMall.Task.OrderService.BatchCustom.Event.Model;
using ShoppingMall.Task.Repository.BatchCustom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.BatchCustom
{
    /// <summary>
    /// 团单相关推送事件
    /// </summary>
    public class BatchCustomOrderEventService
    {
        #region GetInstance
        private static Lazy<BatchCustomOrderEventService> _instance = new Lazy<BatchCustomOrderEventService>(() => new BatchCustomOrderEventService());
        public static BatchCustomOrderEventService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储
        private BatchCustomOrderEventRepository bCCustomOrderEventRep => RepositoryContainer.Resolve<BatchCustomOrderEventRepository>();
        #endregion


        /// <summary>
        /// 每次最多获取数据
        /// </summary>
        private int _LIMIT = 50;

        /// <summary>
        /// 每条最多处理次数
        /// </summary>
        private int _MAX_EXECUTE = 3;

        /// <summary>
        /// 任务执行
        /// </summary>
        /// <returns></returns>
        public JobResponse<string> Job() { 
        
            var tasks= bCCustomOrderEventRep.GetList(_LIMIT, _MAX_EXECUTE);
            if (tasks.Count == 0) {
                return JobResponse<string>.Ok("暂无可执行数据");
            }
            foreach (var task in tasks)
            {
                BCOrderEventBasicService service = GetSerivce(task.EventType);
                if (service == null) {
                    bCCustomOrderEventRep.UpdateTask(task.ID, Status.Deleted, "任务状态不正确");
                    continue;
                }
                var model= service.GetModel(task.MallID, task.BatchOrderNo);
                var isOK= service.Publish(model);
                bCCustomOrderEventRep.UpdateTask(task.ID, isOK?Status.Deleted:Status.Normal, isOK? "执行成功" : "发布消息失败");
            }
            return JobResponse<string>.Ok("执行结束");
        }

        /// <summary>
        /// 获取service
        /// </summary>
        /// <param name="eventType"></param>
        /// <returns></returns>
        private BCOrderEventBasicService GetSerivce(BCOrderEvent eventType)
        {
            switch (eventType)
            {
                case BCOrderEvent.Created:
                    return BCOrderCreatedService.GetInstance;
                case BCOrderEvent.Cancel:
                    return BCOrderCancelService.GetInstance;
                case BCOrderEvent.Payed:
                    return BCOrderPayedService.GetInstance;
                case BCOrderEvent.Refund:
                    return BCOrderRefundService.GetInstance;
                default:
                    return null;
            }
        }
    }
}
