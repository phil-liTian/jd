using Mc.HF.ContractModels;
using MongoDB.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Entity.JDVOP;
using ShoppingMall.Enum;
using ShoppingMall.Enum.JDVOP;
using ShoppingMall.Task.Repository;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response.Msg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.JDVOP.Msg.MsgHandle
{
    /// <summary>
    /// 配送单生成成功消息 处理
    /// </summary>
    internal class JDVOPDeliverOrderCreateOKHandle : IJDVOPMsgHandle
    {
        private OrderSkuMappingRepository orderSkuMappingRep => RepositoryContainer.Resolve<OrderSkuMappingRepository>();

        JDVOPMsgType IJDVOPMsgHandle.GetMsgType()
        {
            return JDVOPMsgType.DeliverOrderCreateOK;
        }

        JobResponse<string> IJDVOPMsgHandle.HandleMsg(JDVOPMsgTask task)
        {
            DeliverOrderCreateOKModel model = Newtonsoft.Json.JsonConvert.DeserializeObject<DeliverOrderCreateOKModel>(task.Content);
            List<OrderSkuMapping> orderSkuMappingList = orderSkuMappingRep.GetListByTpNo(model.OrderId, Enum.ProductSource3TP.JDVOP);
            if (orderSkuMappingList.Count == 0)
            {
                return JobResponse.Bad(null, $"京东订单ID：{model.OrderId} 未找到订单");
            }

            //更新出库对应的orderSkuMapping状态为send
            orderSkuMappingRep.UpdateToSend(model.OrderId, Enum.ProductSource3TP.JDVOP);

            #region 更新对应猫酷订单状态 及物流信息
            //获取对应的猫酷订单ID（猫酷订单ID与VOP订单ID为 1:N 关系，所以一个VOP订单ID最多对应一个猫酷订单ID）
            long orderId = orderSkuMappingList.FirstOrDefault().OrderID;
            using (UnitOfWork work = new UnitOfWork())
            {
                Order order = work.OrderRep.Get(orderId);
                if (order == null)
                {
                    return JobResponse.Bad(null, $"猫酷订单ID：{orderId} 未找到对应猫酷订单");
                }

                //1. 当前订单 只要有一个商品发货 订单状态即使变成发货状态
                if (order.OrderStatus != OrderStatus.Send && order.OrderStatus != OrderStatus.Accomplished)
                {
                    order.OrderStatus = OrderStatus.Send;
                    order.LogisticsStatus = LogisticsStatus.Sent;
                    order.ThirdPartyOrderStatus = ThirdPartyOrderStatus.Send;
                    order.ShipTime = DateTime.Now;
                    order.UpdateTime = DateTime.Now;
                }

                //2. 更新物流信息
                order.ExpressComCode = "JDVOP";
                order.ExpressComName = "京东自营";
                order.ExpressNumber = "京东自营";

                work.OrderRep.Update(order);
                work.Save();
            }
            #endregion

            return JobResponse.Ok(null, "处理完成");
        }
    }
}
