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
    /// 订单取消消息
    /// </summary>
    public class TradeCanceledMsgConsume : IMsgConsume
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
            return DouDianMsgTagType.doudian_trade_TradeCanceled;
        }

        async Task<JobResponse<string>> IMsgConsume.HandleMsg(DouDianMsgPoolTask task)
        {
            DouDianTradeTradeCanceledModel dttcModel = Newtonsoft.Json.JsonConvert.DeserializeObject<DouDianTradeTradeCanceledModel>(task.MsgData);
            long mallID = douDianConfigRep.GetMallByShop(dttcModel.shop_id);

            //获取其记录的抖店订单信息
            DouDianOrder doudianOrder = douDianOrderRep.GetBaseByOrderID(dttcModel.p_id.ToString());
            if (doudianOrder == null)
            {
                return JobResponse.Bad(null, "未获取到对应的抖店订单信息");
            }
            //获取其对应的猫酷订单信息
            OrderTrade orderTrade = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                orderTrade = work.OrderTradeRep.GetByID(doudianOrder.McOrderTradeID);
            }
            if (orderTrade == null)
            {
                return JobResponse.Bad(null, "未获取到抖店订单对应的猫酷交易单信息");
            }

            #region 调用订单取消接口，进行订单取消动作
            var cancelRequest = new ContractModel.OrderModel.CancelOrderRequest()
            {
                MallID = mallID,
                bCOrderStatus = GetBCOrderStatus(doudianOrder),
                OrderTradeID = orderTrade.ID,
                OperatorID = 1,
                Operator = "抖店取消"
            };
            var cancelResponse = ShoppingMall.Service.Client.APIClient.GetInstance.OrderCancel(cancelRequest);
            if (cancelResponse.Code != (int)Code.CodeEnum.Success)
            {
                return JobResponse.Bad(null, cancelResponse.Message);
            }
            #endregion

            //同步变更抖音订单上的状态
            douDianOrderRep.UpdateOrderStatus(doudianOrder.ID, (int)dttcModel.order_status);

            return JobResponse.Ok(null, "订单取消成功");
        }

        /// <summary>
        /// 获取取消类型
        /// </summary>
        /// <param name="doudianOrder"></param>
        /// <returns></returns>
        private int GetBCOrderStatus(DouDianOrder doudianOrder)
        {
            if (doudianOrder.OrderExpireTime <= DateTime.Now)
            {
                return 99;
            }

            return 98;
        }
    }
}
