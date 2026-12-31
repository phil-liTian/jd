using ShoppingMall.Entity.Task;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.ClientMessage.SDK;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ClientMessage
{
    public class ClientMessageService
    {

        #region 仓储
        private static ClientMessageTaskRepository clientMessageTaskRep => RepositoryContainer.Resolve<ClientMessageTaskRepository>();
        #endregion

        /// <summary>
        /// C端发送消息任务
        /// </summary>
        public static void Job()
        {
            IEnumerable<ClientMessageTask> taskList = GetList();

            foreach (var item in taskList)
            {
                SendMessageFactory.SendMessage(item);
            }
        }
        /// <summary>
        /// 获取发送数据
        /// </summary>
        /// <returns></returns>
        private static IEnumerable<ClientMessageTask> GetList()
        {
            return clientMessageTaskRep.GetList(o => o.Status == Mallcoo.Lib.Enum.Status.Normal);
        }
    }
}
