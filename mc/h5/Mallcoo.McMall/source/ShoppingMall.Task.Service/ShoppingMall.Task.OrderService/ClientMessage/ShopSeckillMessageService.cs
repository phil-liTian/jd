using Mc.HF.ContractModels;
using MongoDB.Driver;
using ShoppingMall.Enum.Custom;
using ShoppingMall.General.Kuaidi100.SDK.Request;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.ImsMessage.SDK;
using ShoppingMall.Task.OrderService.Model.MQ;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace ShoppingMall.Task.OrderService.ClientMessage
{
    /// <summary>
    /// 商户秒杀活动上线通知
    /// </summary>
    public class ShopSeckillMessageService
    {

        #region GetInstance
        private static Lazy<ShopSeckillMessageService> _lazy = new Lazy<ShopSeckillMessageService>(() => { return new ShopSeckillMessageService(); });
        public static ShopSeckillMessageService GetInstance => _lazy.Value;
        private ShopSeckillMessageService() { }
        #endregion

        #region 仓储

        private ShopSeckillMessageTaskRepository shopSeckillMessageTaskRep => RepositoryContainer.Resolve<ShopSeckillMessageTaskRepository>();

        private SeckillRepository seckillRep => RepositoryContainer.Resolve<SeckillRepository>();

        private ShopShowConfigRepository showConfigRep=> RepositoryContainer.Resolve<ShopShowConfigRepository>();
        #endregion


        public string routKey = "shoppingMall.seckillOnline";

        public string exchange = WebConfig.RabbitMq_ShoppingMall_Exchange;

        private int limit = 20;
        private int maxExecuteCount = 3;

        /// <summary>
        /// 商户秒杀活动上线通知
        /// </summary>
        /// <returns></returns>
        public JobResponse<string> Job()
        {
            var tasks = shopSeckillMessageTaskRep.GetList(limit, maxExecuteCount);
            if (tasks.Count == 0)
            {
                return JobResponse<string>.Ok("暂无任务数据");
            }
            var seckillIds = tasks.Select(x => x.SeckillID).Distinct().ToList();
            var seckills = seckillRep.GetList(x => seckillIds.Contains(x.ID) && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.IsOnline);
            var shopIds= seckills.Select(x=>x.ShopID).Distinct().ToList();
            var shops = showConfigRep.GetListByShopIds(shopIds);
            int count = 0;
            foreach (var task in tasks)
            {
                var seckill = seckills.FirstOrDefault(x => x.ID == task.SeckillID);
                if (seckill == null) {

                    UpdateTaskStatus(task.ID, ExecuteStatusEnum.ExecuteFail, "活动未上线或者已删除");
                    continue;
                }
                var shop = shops.FirstOrDefault(x => x.ShopID == task.ShopID);
                string link = "";
                ShopSeckillMsgMQModel model = new ShopSeckillMsgMQModel(task.MallID, task.ShopID,shop?.ShopName??"",seckill.Name
                    ,$"{seckill.BeginTime.ToString("yyyy-MM-dd HH:mm:ss")}-{seckill.EndTime.ToString("yyyy-MM-dd HH:mm:ss")}", link);
                try
                {
                    var result = PublishHelper.Publish(model, routKey, exchange);
                    if (!result)
                    {
                        UpdateTaskStatus(task.ID, ExecuteStatusEnum.ExecuteFail, "发布订阅消息失败");
                        continue;
                    }
                    UpdateTaskStatus(task.ID, ExecuteStatusEnum.ExecuteSuccess, "成功");
                    ++count;
                }
                catch (Exception ex)
                {
                    UpdateTaskStatus(task.ID, ExecuteStatusEnum.ExecuteFail, "发布订阅消息失败"+ex.Message);
                }
            }

            return JobResponse<string>.Ok($"执行成功-{count}/{tasks.Count}");


        }

        /// <summary>
        /// 更细任务状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="executeSuccess"></param>
        /// <param name="msg"></param>
        private void UpdateTaskStatus(long id, ExecuteStatusEnum executeSuccess, string msg)
        {
            shopSeckillMessageTaskRep.UpdateOne(x => x.ID == id, x => x.Set(t => t.ExecuteStatus, executeSuccess).Set(t => t.ExecuteTime, DateTime.Now).Inc(t => t.ExecuteCount, 1)
            .Set(t => t.Msg, msg));
        }
    }

    
}
