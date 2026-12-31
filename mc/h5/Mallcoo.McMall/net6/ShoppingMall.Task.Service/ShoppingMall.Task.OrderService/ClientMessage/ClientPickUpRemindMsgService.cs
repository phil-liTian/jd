using Mc.Mall.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.ClientMessage.SDK.Service;
using ShoppingMall.Task.Repository;

namespace ShoppingMall.Task.OrderService
{
    public class ClientPickUpRemindMsgService
    {
        #region 仓储
        private static ClientPickUpRemindMsgTaskRepository rep => RepositoryContainer.Resolve<ClientPickUpRemindMsgTaskRepository>();
        #endregion
        /// <summary>
        /// C端发送消息任务
        /// </summary>
        public static void Job()
        {
            ClientPickUpRemindMsgTask task = Get();
            if (task == null)
            {
                return;
            }
            PickUpRemindMessageService service = new PickUpRemindMessageService();
            try
            {
                service.GetParam(task);
                service.SendClientMessage();
            }
            catch (Exception ex)
            {
                service.TaskFinish(ex.Message);
            }


        }
        /// <summary>
        /// 获取发送数据
        /// </summary>
        /// <returns></returns>
        private static ClientPickUpRemindMsgTask Get()
        {
            var filterList = new List<FilterDefinition<ClientPickUpRemindMsgTask>>();
            filterList.Add( ClientPickUpRemindMsgTaskRepository.Filter.Eq(o=>o.Status, Status.Normal));
            filterList.Add(ClientPickUpRemindMsgTaskRepository.Filter.Ne(o => o.Items, null));
            filterList.Add(ClientPickUpRemindMsgTaskRepository.Filter.ElemMatch(o=>o.Items,s=>s.ExecutTime <= DateTime.Now.ToUniversalTime()));
            filterList.Add(ClientPickUpRemindMsgTaskRepository.Filter.ElemMatch(o=>o.Items,s=>s.Status == Status.Normal));
            var filter = ClientPickUpRemindMsgTaskRepository.Filter.And(filterList);
            SortDefinition<ClientPickUpRemindMsgTask> sort = ClientPickUpRemindMsgTaskRepository.Sort.Ascending(x => x.UpdateTime);
            return rep.Get(filter, sort: sort);
        }


    }
}
