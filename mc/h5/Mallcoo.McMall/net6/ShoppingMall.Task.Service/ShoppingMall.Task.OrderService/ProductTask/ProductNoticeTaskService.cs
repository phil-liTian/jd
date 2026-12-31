using Mc.GoldParadise.ContractModel.RequestModel;
using Mc.Mall.Enum;
using MongoDB.Driver;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using System.Net;

namespace ShoppingMall.Task.OrderService.ProductTask
{
    /// <summary>
    /// ProductNoticeTask
    /// </summary>
    public class ProductNoticeTaskService
    {

        #region GetInstance
        private static Lazy<ProductNoticeTaskService> _instance = new Lazy<ProductNoticeTaskService>(() => new ProductNoticeTaskService());
        public static ProductNoticeTaskService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion
        #region 仓储
        /// <summary>
        /// 分享数据消息推送
        /// </summary>
        private static ProductNoticeTaskRepository productNoticeTaskRep => RepositoryContainer.Resolve<ProductNoticeTaskRepository>();

        #endregion

        /// <summary>
        /// 最多执行次数
        /// </summary>
        private int ExcuteCount = 2;

        /// <summary>
        /// 每次获取数据
        /// </summary>
        private int Count = 50;

        /// <summary>
        /// 金币乐园
        /// </summary>
        private string BaseUrl = WebConfig.GoldPark_Service;

        /// <summary>
        /// 执行任务
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task Excute()
        {
            var tasks = productNoticeTaskRep.GetList(x => x.Status == Status.Normal && x.NoticeType == Enum.ProductNoticeType.Insert && x.ExcuteCount < ExcuteCount, limit: Count, sortExp: x => x.ID);
            if (tasks.Count == 0) { return; }
            var gp = tasks.GroupBy(x => x.MallID).ToList();
            string uniqueID = Guid.NewGuid().ToString("N");
            var list = new List<ReqNewTip>();
            foreach (var item in gp)
            {
                list.Add( new ReqNewTip
                {
                    BusinessSource = Mc.GoldParadise.Enums.BusinessSource.Shopping,
                    Code = uniqueID,
                    MallID = item.Key,
                    TipType = Mc.GoldParadise.Enums.TipType.ProductAdd
                });
            }
            var res = await Mc.GoldParadise.Service.Client.APIClient.GetInstance.SendNewTip(list);
            var taskIds = tasks.Select(x => x.ID).ToList();
            UpdateTasks(taskIds, res.Code == 1 && res.Data, uniqueID);
        }

        /// <summary>
        /// 更新任务数据
        /// </summary>
        /// <param name="taskIds"></param>
        /// <param name="isOk"></param>
        /// <param name="uniqueID"></param>
        private void UpdateTasks(List<long> taskIds, bool isOk, string uniqueID)
        {
            var status = isOk ? Status.Deleted : Status.Normal;
            productNoticeTaskRep.UpdateMany(x => taskIds.Contains(x.ID), x => x.Inc(t => t.ExcuteCount, 1)
            .Set(t => t.UpdateTime, DateTime.Now)
            .Set(t => t.UniqueID, uniqueID)
            .Set(t => t.Status, status));
        }
    }
}
