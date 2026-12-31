using Mc.HF.ContractModels;
using MongoDB.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Entity.DouDian;
using ShoppingMall.Enum.DouDian;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.DouDian;
using ShoppingMall.ThirdParty.Service.Impl.DouDian.Msg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.DouDian.MsgPool
{
    /// <summary>
    /// 订单交易完成
    /// </summary>
    public class TradeSuccessMsgConsume : IMsgConsume
    {
        /// <summary>
        /// 抖音配置仓储
        /// </summary>
        private DouDianConfigRepository douDianConfigRep => RepositoryContainer.Resolve<DouDianConfigRepository>();

        /// <summary>
        /// 抖店订单仓储
        /// </summary>
        private DouDianOrderRepository douDianOrderRep => RepositoryContainer.Resolve<DouDianOrderRepository>();


        DouDianMsgTagType IMsgConsume.GetMsgTag()
        {
            return DouDianMsgTagType.doudian_trade_TradeSuccess;
        }

        async Task<JobResponse<string>> IMsgConsume.HandleMsg(DouDianMsgPoolTask task)
        {
            DouDianTradeTradeSuccessModel dttsModel = Newtonsoft.Json.JsonConvert.DeserializeObject<DouDianTradeTradeSuccessModel>(task.MsgData);
            long mallID = douDianConfigRep.GetMallByShop(dttsModel.shop_id);

            //获取其记录的抖店订单信息
            DouDianOrder doudianOrder = douDianOrderRep.GetBaseByOrderID(dttsModel.p_id.ToString());
            if (doudianOrder == null)
            {
                return JobResponse.Bad(null, "未获取到对应的抖店订单信息");
            }
            //获取其对应的猫酷订单信息
            Order order = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.GetByID(doudianOrder.McOrderID);
            }
            if (order == null)
            {
                return JobResponse.Bad(null, "未获取到抖店订单对应的猫酷订单信息");
            }

            //完成订单
            OrderNewService.GetInstance.CompleteOrder(order);

            //同步变更抖音订单上的状态
            douDianOrderRep.UpdateOrderStatus(doudianOrder.ID, (int)dttsModel.order_status);

            return JobResponse.Ok(null, "订单交易完成成功");
        }
    }
}
