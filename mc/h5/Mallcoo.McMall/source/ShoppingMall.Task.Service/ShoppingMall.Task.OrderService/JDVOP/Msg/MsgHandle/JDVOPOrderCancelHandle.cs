using Mc.HF.ContractModels;
using MongoDB.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Entity.JDVOP;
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
    /// 订单取消消息处理
    /// 
    /// 不分取消原因
    /// 
    /// VOP目前不用接此消息（因为用不到此节点，可以接进来这个消息存到本地，等以后实际遇到了，再考虑怎么处理这条消息吧）
    /// </summary>
    /*internal class JDVOPOrderCancelHandle : IJDVOPMsgHandle
    {
        private OrderSkuMappingRepository orderSkuMappingRep = RepositoryContainer.Resolve<OrderSkuMappingRepository>();

        JDVOPMsgType IJDVOPMsgHandle.GetMsgType()
        {
            return JDVOPMsgType.OrderCancel;
        }

        JobResponse<string> IJDVOPMsgHandle.HandleMsg(JDVOPMsgTask task)
        {
            OrderCancelModel model = Newtonsoft.Json.JsonConvert.DeserializeObject<OrderCancelModel>(task.Content);
            List<OrderSkuMapping> orderSkuMappingList = orderSkuMappingRep.GetListByTpNo(model.OrderId, Enum.ProductSource3TP.JDVOP);
            if (orderSkuMappingList.Count > 0)
            {
                return JobResponse.Bad(null, $"tpNo：{model.OrderId} 未找到订单关联关系");
            }

            throw new Exception("");
        }
    }*/
}
