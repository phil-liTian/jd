using MallCoo.Framework.MongoDB;
using Mc.Mall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.ImsMessage.SDK;
using ShoppingMall.Task.Repository;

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
        private static int _timce = 5;

        public static void PublishMessage(int count=5)
        {
            if (count <= 0) {
                count = _timce;
            }
            var list = imsPickUpMessageTaskRep.GetList(o => o.Status == Status.Normal && o.Count < count, sortExp: o => o.UpdateTime, sortType: SortType.Ascending);
            foreach (var item in list)
            {
                PublishFactory.PublishMessage(item);
            }
        }

    }
}
