using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using ShoppingMall.ClientApp.Repository.Mongo.Task;
using ShoppingMall.Repository;
using ShoppingMall.ContractModel.IMS;
using ShoppingMall.Enum;
using Newtonsoft.Json;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// MQ消息推送业务层
    /// </summary>
    public class MQMessagePushBusiness
    {
        #region GetInstance

        private static Lazy<MQMessagePushBusiness> _instance = new Lazy<MQMessagePushBusiness>(() => new MQMessagePushBusiness());
        public static MQMessagePushBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion
        
        private MQMessagePushBusiness()
        {
        }

        #region 仓储

        /// <summary>
        /// ims 消息 任务
        /// </summary>
        ImsPickUpMessageTaskRepository imsPickUpMessageTaskRep
        {
            get { return RepositoryContainer.Resolve<ImsPickUpMessageTaskRepository>(); }
        }
        #endregion

        /// <summary>
        /// 用户收货地址变更推送MQ消息任务
        /// </summary>
        /// <param name="id"></param>
        /// <param name="type"> 变更类型 1|新增 2|编辑 3|删除</param>
        public void UserAddressChangeToMQ(long id, int type)
        {
            UserAddressChangeMv model = new UserAddressChangeMv
            {
                UserAddressID = id,
                Type = type
            };
            ImsPickUpMessageTask task = new ImsPickUpMessageTask
            {
                IMSMessageType = IMSMessageType.UserAddressChange,
                CreateTime = DateTime.Now,
                JsonStr = JsonConvert.SerializeObject(model),
                MallID = 0,
                UpdateTime = DateTime.Now,
                Status = Mc.Mall.Enum.Status.Normal
            };

            imsPickUpMessageTaskRep.Insert(task);
        }

        /// <summary>
        /// 订单确认收货事件
        /// </summary>
        /// <param name="order"></param>
        public void InsertForConfirmReceipt(Order order)
        {

            var model = new OrderConfirmReceiptMv(order.MallID,order.ShopID,order.UID,order.OrderNo,order.TotalPrice3, order.ReceiptTime?.ToString("yyyy-MM-dd HH:mm:ss")??DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),1);

            ImsPickUpMessageTask task = new ImsPickUpMessageTask
            {
                IMSMessageType = IMSMessageType.OrderConfirmReceipt,
                CreateTime = DateTime.Now,
                JsonStr = JsonConvert.SerializeObject(model),
                MallID = order.MallID,
                UpdateTime = DateTime.Now,
                Status = Mc.Mall.Enum.Status.Normal
            };

            imsPickUpMessageTaskRep.Insert(task);
        }

    }
}
