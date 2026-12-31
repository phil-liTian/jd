using MongoDB.Repository;
using ShoppingMall.Enum;
using ShoppingMall.Service.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMallService.Business
{
    public class OrderEventTaskBusiness
    {
        #region GetInstance
        private static Lazy<OrderEventTaskBusiness> _instance = new Lazy<OrderEventTaskBusiness>(() => new OrderEventTaskBusiness());

        public static OrderEventTaskBusiness GetInstance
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
        OrderEventTaskRepository orderEventTaskRep => RepositoryContainer.Resolve<OrderEventTaskRepository>();

        #endregion

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="targetId"></param>
        /// <param name="orderEventType"></param>
        public void AddTask(long mallId, long targetId, OrderEventType orderEventType)
        {
            orderEventTaskRep.AddTask(mallId,targetId,orderEventType);
        }
    }
}
