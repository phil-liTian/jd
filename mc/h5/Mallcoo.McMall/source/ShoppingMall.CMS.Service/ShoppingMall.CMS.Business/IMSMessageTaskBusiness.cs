using Newtonsoft.Json;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.ContractModel.IMS;
using ShoppingMall.ContractModel.Message;
using ShoppingMall.ContractModel.ShoppingService.Message;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Task;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    public class IMSMessageTaskBusiness
    {
        #region GetInstance
        private static Lazy<IMSMessageTaskBusiness> _instance = new Lazy<IMSMessageTaskBusiness>(() => new IMSMessageTaskBusiness());

        public static IMSMessageTaskBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        /// <summary>
        /// ims 消息 任务
        /// </summary>
        private static ImsPickUpMessageTaskRepository imsPickUpMessageTaskRep => RepositoryContainer.Resolve<ImsPickUpMessageTaskRepository>();

        #endregion

        /// <summary>
        /// 推送发货成功消息到IMS
        /// </summary>
        /// <param name="order"></param>
        /// <param name="productName"></param>
        public void OrderSendToIMS(Order order)
        {
            OrderSendSuccessMv model = new OrderSendSuccessMv
            {
                MallID = order.MallID,
                ShopID = order.ShopID,
                UserID = order.UID,
                OrderID = order.ID,
                OrderNo = order.OrderNo,
                SendTime = order.ShipTime.HasValue? order.ShipTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };
            ImsPickUpMessageTask task=new ImsPickUpMessageTask
            {
                IMSMessageType = IMSMessageType.OrderSendSuccess,
                CreateTime = DateTime.Now,
                JsonStr = JsonConvert.SerializeObject(model),
                MallID = order.MallID,
                UpdateTime = DateTime.Now,
                Status = Mallcoo.Lib.Enum.Status.Normal
            };

            imsPickUpMessageTaskRep.Insert(task);
        }
    }
}
