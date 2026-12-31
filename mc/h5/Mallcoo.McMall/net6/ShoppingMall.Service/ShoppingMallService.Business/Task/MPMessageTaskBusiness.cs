using Newtonsoft.Json;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Task;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository.Mongo.Task;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMallService.Business.Task
{
    public class MPMessageTaskBusiness
    {
        #region GetInstance

        private static Lazy<MPMessageTaskBusiness> _instance = new Lazy<MPMessageTaskBusiness>(() => new MPMessageTaskBusiness());
        public static MPMessageTaskBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region init
        /// <summary>
        /// 商户微信模板消息推送任务
        /// </summary>
        MPMessageTaskRepository mpMessageTaskRep => RepositoryContainer.Resolve<MPMessageTaskRepository>();
        #endregion

        /// <summary>
        /// 订单消息任务
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetails"></param>
        public void SetMPMessageTaskForOrder(Order order, List<OrderDetail> orderDetails)
        {
            var productNames = orderDetails.Select(o => o.ProductName).Distinct().ToList();
            var msg = new ShoppingMall.ContractModel.Message.Mg.OrderMessageMv
            {
                OrderAmount = order.TotalPrice + "元",
                OrderId = order.ID,
                OrderNo = order.OrderNo,
                PayTime = order.PayTime?.ToString("yyyy-MM-dd HH:mm:ss") ?? "",
                PayStatus = "支付成功",
                ProductName = productNames.Count <= 3 ? string.Join(",", productNames) : (string.Join(",", productNames.Take(3).ToList()) + "等"),
                Remark = order.ClientRemark,
                Title = System.Configuration.ConfigurationManager.AppSettings["OrderMessageTitle"],
            };

            mpMessageTaskRep.Insert(new MPMessageTask
            {
                MallID = order.SourceMallID > 0 ? order.SourceMallID : order.MallID,
                ShopID = order.SourceShopID > 0 ? order.SourceShopID : order.ShopID,
                TemplateMsgType = MPMessageType.Order,
                JsonStr = JsonConvert.SerializeObject(msg)
            });
        }
    }
}
