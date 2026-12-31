using Mc.HF.ContractModels;
using MongoDB.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Entity.JDVOP;
using ShoppingMall.Enum.JDVOP;
using ShoppingMall.Task.Repository;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response.Msg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.JDVOP.Msg.MsgHandle
{
    /// <summary>
    /// 订单拆分消息处理
    /// 
    /// 京东订单可能会被多次拆单； 例如：订单1 首先被拆成订单2、订单3；然后订单2有继续被拆成订单4、订单5；
    /// 最终订单1的子单是订单3、订单4、订单5；每拆一次单我们都会发送一次拆单消息，但父订单号只会传递订单1（原始单），
    /// 需要通过查询接口获取到最新所有子单，进行相关更新；
    /// </summary>
    internal class JDVOPOrderSplitHandle : IJDVOPMsgHandle
    {
        /// <summary>
        /// 猫酷订单与第三方订单关联表 仓储
        /// </summary>
        private OrderSkuMappingRepository orderSkuMappingRep => RepositoryContainer.Resolve<OrderSkuMappingRepository>();

        JDVOPMsgType IJDVOPMsgHandle.GetMsgType()
        {
            return JDVOPMsgType.OrderSplit;
        }

        JobResponse<string> IJDVOPMsgHandle.HandleMsg(JDVOPMsgTask task)
        {
            OrderSplitModel model = Newtonsoft.Json.JsonConvert.DeserializeObject<OrderSplitModel>(task.Content);
            //查询订单详情
            JDVOPRpcResult<List<QueryOrderOpenModel>> queryResult = JDVOPService.GetInstance.QueryOrderDetail(0, null, model.POrder);
            if (!queryResult.Success)
            {
                return JobResponse.Bad(null, $"父订单ID：{model.POrder} 查询订单详情失败：{queryResult.ResultMessage}【{queryResult.ResultCode}】");
            }
            if (queryResult.Result == null || queryResult.Result.Count == 0)
            {
                return JobResponse.Bad(null, $"父订单ID：{model.POrder} 获取的订单为空：{queryResult.ResultMessage}【{queryResult.ResultCode}】");
            }

            //获取其对应的订单关联关系
            List<OrderSkuMapping> orderSkuMappingList = orderSkuMappingRep.GetListByParentTpNo(model.POrder.ToString(), Enum.ProductSource3TP.JDVOP);
            if (orderSkuMappingList.Count == 0)
            {
                return JobResponse.Ok(null, $"父订单ID：{model.POrder} 获取的OrderSkuMapping为空：{queryResult.ResultMessage}【{queryResult.ResultCode}】");
            }

            //做订单拆分
            foreach (QueryOrderOpenModel queryOrderModel in queryResult.Result)
            {
                //第三方skuID集合
                List<long> tpSkuIds = queryOrderModel.skuInfoList.Select(x => x.skuId).ToList();
                //更新对应的第三方订单编号
                orderSkuMappingRep.UpdateTpOrderNo(model.POrder.ToString(), Enum.ProductSource3TP.JDVOP, queryOrderModel.jdOrderId.ToString(), tpSkuIds);
            }


            return JobResponse.Ok(null, "处理完成");
        }
    }
}
