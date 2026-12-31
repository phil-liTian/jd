using MongoDB.Driver;
using MongoDB.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Task.OrderService.ClientMessage.SDK.Service;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ClientMessage
{

    /// <summary>
    /// 提货开始提醒
    /// </summary>
    public class ClientPickUpStartRemindMsgService
    {
        #region 仓储
        private static ClientPickUpStartRemindMsgRepository rep => RepositoryContainer.Resolve<ClientPickUpStartRemindMsgRepository>();
        #endregion
        /// <summary>
        /// C端发送消息任务
        /// </summary>
        public static void Job()
        {
            ClientPickUpStartRemindMsgTask task = Get();
            if (task == null)
            {
                return;
            }
            PickUpStartRemindMessageService service = new PickUpStartRemindMessageService();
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
        private static ClientPickUpStartRemindMsgTask Get()
        {
            var filterList = new List<FilterDefinition<ClientPickUpStartRemindMsgTask>>();
            filterList.Add(ClientPickUpStartRemindMsgRepository.Filter.Eq(o => o.Status, Mallcoo.Lib.Enum.Status.Normal));
            filterList.Add(ClientPickUpStartRemindMsgRepository.Filter.Ne(o => o.Items, null));
            filterList.Add(ClientPickUpStartRemindMsgRepository.Filter.ElemMatch(o => o.Items, s => s.ExecutTime <= DateTime.Now.ToUniversalTime()));
            filterList.Add(ClientPickUpStartRemindMsgRepository.Filter.ElemMatch(o => o.Items, s => s.Status == Mallcoo.Lib.Enum.Status.Normal));
            var filter = ClientPickUpStartRemindMsgRepository.Filter.And(filterList);
            SortDefinition<ClientPickUpStartRemindMsgTask> sort = ClientPickUpStartRemindMsgRepository.Sort.Ascending(x => x.UpdateTime);
            return rep.Get(filter, sort: sort);
        }
    }
}
