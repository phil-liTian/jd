using MongoDB.Repository;
using ShoppingMall.Task.OrderService.ImsMessage.SDK;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ImsMessage
{
   public static class IMSMessageTaskService
    {
        #region 仓储
        private static ImsPickUpMessageTaskRepository imsPickUpMessageTaskRep => RepositoryContainer.Resolve<ImsPickUpMessageTaskRepository>();

        #endregion


        /// <summary>
        /// 每次查询数据条数
        /// </summary>
        private static int _timce = 3;

        public static void PublishMessage()
        {
            var list = imsPickUpMessageTaskRep.GetList(o => o.Status == Mallcoo.Lib.Enum.Status.Normal && o.Count< _timce,sortExp:o=>o.UpdateTime,sortType:SortType.Ascending);
            foreach (var item in list)
            {
                PublishFactory.PublishMessage(item);
            }
        }

    }
}
