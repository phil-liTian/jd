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
    /// 支付失败消息处理
    /// </summary>
    internal class JDVOPPayFailHandle : IJDVOPMsgHandle
    {
        private OrderSkuMappingRepository orderSkuMappingRep = RepositoryContainer.Resolve<OrderSkuMappingRepository>();

        JDVOPMsgType IJDVOPMsgHandle.GetMsgType()
        {
            return JDVOPMsgType.PayFail;
        }

        JobResponse<string> IJDVOPMsgHandle.HandleMsg(JDVOPMsgTask task)
        {
            PayFailModel model = Newtonsoft.Json.JsonConvert.DeserializeObject<PayFailModel>(task.Content);

            //此时肯定只有A订单的MQ，不会有B/C订单，因为只有A支付成功后，才会拆单成为B/C
            //1. 将所有的orderSkuMapping删除
            //2. 将order.ThirdPartyOrderStatus=PayFailed
            List<OrderSkuMapping> orderSkuMappingList = orderSkuMappingRep.GetListByTpNo(model.OrderId, Enum.ProductSource3TP.JDVOP);
            if (orderSkuMappingList.Count == 0)
            {
                return JobResponse.Ok(null, $"京东订单ID：{model.OrderId} 未获取到对应OrderSkuMapping关系");
            }
            long mcOrderId = orderSkuMappingList.First().OrderID;
            orderSkuMappingRep.DeleteManyByTpNo(model.OrderId, Enum.ProductSource3TP.JDVOP);
            using (UnitOfWork work = new UnitOfWork())
            {
                work.OrderRep.UpdateOrderForThirdStatus(mcOrderId, 0, "支付失败消息处理", ThirdPartyOrderStatus.PayFailed, null);
            }

            return JobResponse.Ok(null, $"处理完成，对应猫酷订单ID：{mcOrderId}");
        }
    }
}
