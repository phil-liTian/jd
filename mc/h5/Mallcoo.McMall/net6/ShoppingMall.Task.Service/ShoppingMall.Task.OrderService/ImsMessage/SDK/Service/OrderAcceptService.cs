using Dop.Api.AfterSaleDetail.Data;
using Newtonsoft.Json;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.ImsMessage.SDK.Request;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ImsMessage.SDK.Service
{
    /// <summary>
    /// 订单受理
    /// </summary>
    public class OrderAcceptService : IMSMessageAbstractService, IServiceBase
    {
        #region GetInstance
        private static Lazy<OrderAcceptService> lazy => new Lazy<OrderAcceptService>(() => { return new OrderAcceptService(); });
        public static OrderAcceptService GetInstance => lazy.Value;
        private OrderAcceptService() { }
        #endregion

        #region 仓储
        /// <summary>
        /// 邀请记录
        /// </summary>
        InviteRecordRepository inviteRecordRep => RepositoryContainer.Resolve<InviteRecordRepository>();
        #endregion

        public IMSMessageType GetPublishType()
        {
            return IMSMessageType.OrderAccept;
        }

        public override string GetRouteKey()
        {
            return "shoppingMall.orderAccept";
        }

        public void PublishMqMessage(ImsPickUpMessageTask task)
        {
            var request = JsonConvert.DeserializeObject<OrderAcceptRequest>(task.JsonStr, settings);
            var record = inviteRecordRep.Get(x => x.UID == request.InviterID) ?? new Entity.Other.InviteRecord();
            request.InviterNickName = record?.Name ?? "";
            base.PublishMessage(task,request);
        }

       
    }
}
