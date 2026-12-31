using Newtonsoft.Json;
using ShoppingMall.ClientApp.Repository.Mongo.Task;
using ShoppingMall.ContractModel.ShoppingService.Message;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Task;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    public class ClientMessageTaskBusiness
    {
        #region GetInstance
        private static Lazy<ClientMessageTaskBusiness> _instance = new Lazy<ClientMessageTaskBusiness>(() => new ClientMessageTaskBusiness());

        public static ClientMessageTaskBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储
        /// <summary>
        /// 发送消息任务
        /// </summary>
        ClientMessageTaskRepository clientMessageTaskRep => RepositoryContainer.Resolve<ClientMessageTaskRepository>();

        #endregion

        /// <summary>
        /// 批量添加
        /// </summary>
        /// <param name="orders"></param>
        public void AddTask(IEnumerable<Order> orders)
        {
            if (orders == null || orders.Count() == 0)
            {
                return;
            }
            List<ClientMessageTask> taskList = new List<ClientMessageTask>();
            foreach (var order in orders)
            {
                taskList.Add(GeModel(order));
            }
            if (taskList.Count > 0)
            {
                clientMessageTaskRep.InsertBatch(taskList);
            }
        }
        /// <summary>
        /// 单个添加
        /// </summary>
        /// <param name="order"></param>
        public void AddTask(Order order)
        {
            if (order == null)
            {
                return;
            }
            var task = GeModel(order);
            clientMessageTaskRep.Insert(task);
        }

        /// <summary>
        /// 拼接task数据
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private ClientMessageTask GeModel(Order order)
        {
            var task = new ClientMessageTask();
            var json = new PickUpOrderMessageMv { OrderNo = order.OrderNo };
            task.ClientMessageType = Enum.ClientMessageType.PickUpOrder;
            task.MallID = order.MallID;
            task.JsonStr = JsonConvert.SerializeObject(json);
            return task;
        }
    }
}
