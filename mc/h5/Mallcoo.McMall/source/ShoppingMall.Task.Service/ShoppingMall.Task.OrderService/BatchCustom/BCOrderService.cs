using Mc.HF.ContractModels;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Enum;
using ShoppingMall.Enum.BatchCustom;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.BatchCustom;
using ShoppingMall.ThirdParty.Service.Impl.McMedal.Response;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ShoppingMall.Task.OrderService.BatchCustom
{
    /// <summary>
    ///  批量定制单 订单相关
    /// </summary>
    public class BCOrderService
    {

        /// <summary>
        /// 每条任务最多处理次数
        /// </summary>
        private static int ExcuteCount = 3;

        /// <summary>
        /// 每次处理的任务条数
        /// </summary>
        static int _pageSize = 30;

        #region GetInstance
        private static Lazy<BCOrderService> _instance = new Lazy<BCOrderService>(() => new BCOrderService());
        public static BCOrderService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        BatchCustomOrderCancelTaskRepository batchCustomOrderCancelTaskRep => RepositoryContainer.Resolve<BatchCustomOrderCancelTaskRepository>();

        #endregion


        /// <summary>
        /// 批量订单取消
        /// </summary>
        public async Task<JobResponse> CancelBatchOrderTask()
        {
            var result = new JobResponse();
            try
            {
                Loger.GetInstance.LogInfo($"Start---订单取消任务---{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}");
              
                string orderNo = "";
                var timeOutOrders = GetNormalUnpayTimeOutOrders();
                Loger.GetInstance.LogInfo($"【订单取消任务】当前需要执行取消{timeOutOrders.Count}条超时未支付订单");
                foreach (var timeOutOrder in timeOutOrders)
                {
                    try
                    {
                        orderNo = timeOutOrder.BCOrderNo;

                        //取消批量定制单，直接调用service的取消批量定制单接口
                        var res = ShoppingMall.Service.Client.APIClient.GetInstance.BatchCustomOrderCancel(new ContractModel.OrderModel.CancelOrderRequest
                        {
                            MallID = timeOutOrder.MallID,
                            Operator = timeOutOrder.UserName,
                            OperatorID = timeOutOrder.UID,
                            OrderTradeID = timeOutOrder.OrderTradeID,
                            bCOrderStatus=99
                        });
                        if (res.Code != 1)
                        {
                            //取消失败时记录
                            batchCustomOrderCancelTaskRep.FailTask(timeOutOrder.ID, res.Message);
                        }
                        else
                        {
                            //取消成功后删除
                            Loger.GetInstance.LogInfo("【订单取消任务】订单OrderNo:" + timeOutOrder.BCOrderNo + ",OrderId:" + timeOutOrder.ID + "因支付超时系统关闭成功");
                            batchCustomOrderCancelTaskRep.FinishTask(new List<long> { timeOutOrder.ID });
                        }
                    }
                    catch (Exception ex)
                    {
                        batchCustomOrderCancelTaskRep.FailTask(timeOutOrder.ID, ex.Message);
                        Loger.GetInstance.LogError("【订单取消任务】支付超时系统关闭失败,OrderNo:" + orderNo + "---" + ex.Message, ex);
                    }
                }
                Loger.GetInstance.LogInfo($"Stop---订单取消任务---{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}");
            }
            catch (Exception ex)
            {
                result.Message = ex.ToString();
                Loger.GetInstance.LogError(ex.Message, ex);
            }

            return result;
        }

        /// <summary>
        /// 正常和生成异常的超时订单（未支付和生成异常的订单）
        /// </summary>
        /// <returns></returns>
        public List<BatchCustomOrder> GetNormalUnpayTimeOutOrders()
        {
            var timeout = DateTime.Now.AddMinutes(ConfigHelper.OrderTimeoutMinutes);
            var tasks = batchCustomOrderCancelTaskRep.GetTaskList(_pageSize, ExcuteCount, timeout);
            if (tasks.Count == 0)
            {
                return new List<BatchCustomOrder>();
            }
            var _orderIds = tasks.Select(x => x.OrderId).ToList();
            //异常订单
            OrderProcessState ops_Success = OrderProcessState.Processed | OrderProcessState.UnSucces;
            //超时未支付订单
            OrderProcessState ops_UnSuccess = OrderProcessState.Processed | OrderProcessState.Succes;
            List<BatchCustomOrder> orders = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                orders = work.BatchCustomOrderRep.GetList(r => r.Status == Mallcoo.Lib.Enum.Status.Normal &&
                                                      (r.OrderProcessState == ops_Success || r.OrderProcessState == ops_UnSuccess) &&
                                                       r.BCOrderStatus != BCOrderStatus.CancelBySystem &&
                                                       r.BCOrderStatus != BCOrderStatus.CancelByUser &&
                                                       r.BCOrderStatus == BCOrderStatus.UnPay &&
                                                      _orderIds.Contains(r.ID), readPreference: EntityFramework.Repository.ReadPreference.Secondary)
                                                       .ToList();
            }
            if (orders.Count == 0) return orders;

            var orderIds = orders.Select(x => x.ID).ToList();

            var delOrderIds = _orderIds.Except(orderIds).ToList();
            //删除 不需要取消的task任务
            if (delOrderIds.Count > 0)
            {
                Loger.GetInstance.LogInfo($"当前不需要取消的订单ID：{JsonConvert.SerializeObject(delOrderIds)}");
                batchCustomOrderCancelTaskRep.FinishTask(delOrderIds);
            }
            return orders;
        }
    }
}
