using MallCoo.Framework.MongoDB;
using Mc.Consume.Service.ContractModel;
using Mc.HF.ContractModels;
using MongoDB.Driver;
using MySql.Data.MySqlClient;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository.BatchCustom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.BatchCustom
{
    /// <summary>
    /// 批量下单 消费积分任务
    /// </summary>
    public class BCConsumeTaskService
    {
        #region GetInstance
        private static Lazy<BCConsumeTaskService> _instance = new Lazy<BCConsumeTaskService>(() => new BCConsumeTaskService());
        public static BCConsumeTaskService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储
        private BCConsumeTaskRepository bCConsumeTaskRep => RepositoryContainer.Resolve<BCConsumeTaskRepository>();
        private BCOrderPromotionDetailRepository bCOrderPromotionDetailRep => RepositoryContainer.Resolve<BCOrderPromotionDetailRepository>();


        #endregion

        /// <summary>
        /// 消费积分任务
        /// </summary>
        /// <returns></returns>
        public JobResponse Job()
        {
            var res = new JobResponse();
            var stateTime = DateTime.Now.AddDays(-1);
            var tasks = bCConsumeTaskRep.GetList(x => x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.WaitExecute && x.ExecuteTime < DateTime.Now && x.ExecuteTime >= stateTime, sortExp: x => x.ExecuteTime, sortType:SortType.Ascending,limit:10);
            if (tasks.Count == 0)
            {
                res.Message = "暂无可执行任务";
                return res;
            }
            using (EFContext context = new EFContext())
            {
                foreach (var task in tasks)
                {
                    var bcorder = context.BatchCustomOrder.FirstOrDefault(x => x.ID == task.OrderID);
                    if (bcorder == null)
                    {
                        UpdateTask(task.ID,0,ExecuteStatusEnum.ExecuteFail,"","", "未查询到订单");
                        res.Message = "未查询到订单";
                        continue;
                    }
                    if (bcorder.HadConsume)
                    {
                        UpdateTask(task.ID, 0, ExecuteStatusEnum.ExecuteSuccess, "", "", "订单已消费积分");
                        res.Message = "订单已消费积分";
                        continue;
                    }
                    if (bcorder.TotalPrice2 <= 0)
                    {
                        UpdateTask(task.ID, 0, ExecuteStatusEnum.ExecuteSuccess, "", "", "订单无实付金额，无需消费积分");
                        res.Message = "订单无实付金额，无需消费积分";
                        continue;
                    }
                    if (bcorder.HasRefunding)
                    {
                        UpdateTask(task.ID, 0, ExecuteStatusEnum.WaitExecute, "", "", "订单正在退款中，稍后执行",DateTime.Now.AddMinutes(10));
                        res.Message = "订单正在退款中，稍后执行";
                        continue;
                    }
                    if (bcorder.AllRefund)
                    {
                        UpdateTask(task.ID, 0, ExecuteStatusEnum.ExecuteSuccess, "", "", "订单已全部退款，无需消费积分");
                        res.Message = "订单已全部退款，无需消费积分";
                        continue;
                    }
                    #region 商场会员校验
                    var getMallCardRequest = new Mc.ClientUser.Service.ContractModel.MallCardGetRequest()
                    {
                        UserID = bcorder.UID,
                        MallID = bcorder.MallID,
                        ISRealBonus = false
                    };
                    var getMallCardResponse = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCard(getMallCardRequest);

                    if (getMallCardResponse.Code != 1 || getMallCardResponse.Data == null)
                    {
                        UpdateTask(task.ID, 0, ExecuteStatusEnum.ExecuteFail, "", "", "未获取到商场会员卡信息，UID：" + bcorder.UID);
                        res.Message = "未获取到商场会员卡信息，UID：" + bcorder.UID;
                        continue;
                    }

                    #endregion

                    var orderPromotions = bCOrderPromotionDetailRep.GetList(x => x.OrderID == bcorder.ID && x.Type == Enum.OrderPromotionDetailType.Order);

                    decimal promotionAmount = orderPromotions.SelectMany(x => x.PromotionItems).Sum(o => o.SubPromotionPrice);
                    var orderTrade = context.OrderTrades.FirstOrDefault(x => x.ID == bcorder.OrderTradeID);
                    var request = new ConsumeRequestV2()
                    {
                        MallID = bcorder.MallID,
                        ShopID = bcorder.ShopID,
                        UserID = bcorder.UID,
                        PayAmount = Convert.ToDouble(bcorder.TotalPrice2),
                        TotalAmount = Convert.ToDouble(promotionAmount) + Convert.ToDouble(bcorder.TotalPrice2),
                        PromotionAmount = Convert.ToDouble(promotionAmount),
                        TradeSerialNo = orderTrade.PayOrderID,
                        TradeTime = orderTrade.PayDateTime,
                        Channel = 10,
                        //TradeNO=order.OrderNo,//积分渠道有多个，存在判重问题
                        IsComplate = true,
                        ConsumePromotionList = new List<Mc.Consume.Service.ContractModel.ConsumePromotion>() {
                        new Mc.Consume.Service.ContractModel.ConsumePromotion()
                        {
                            PromotionType=Mc.ClientUser.Enum.PromotionType.Discount,
                            Amount=Convert.ToDouble(promotionAmount)
                        }
                    },
                        ConsumePayList = new List<Mc.Consume.Service.ContractModel.ConsumePay>() {
                        new Mc.Consume.Service.ContractModel.ConsumePay()
                        {
                            PayType=ConsumeTaskService.GetInstance.GetPayType(bcorder.PayType),
                            Amount=Convert.ToDouble(bcorder.TotalPrice2),
                            PayNo=orderTrade.PayOrderID
                        }
                    }
                    };
                    ConsumeResponse response = Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeV2(request);
                    var requestStr = Newtonsoft.Json.JsonConvert.SerializeObject(request);
                    var responseStr = Newtonsoft.Json.JsonConvert.SerializeObject(response);
                    if (response.Code == 1)
                    {
                        UpdateTask(task.ID, bcorder.TotalPrice2,ExecuteStatusEnum.ExecuteSuccess, requestStr, responseStr,"执行成功");
                        UpdateOrderConsum(context,bcorder);
                    }
                    else
                    {
                        UpdateTask(task.ID, bcorder.TotalPrice2, ExecuteStatusEnum.ExecuteFail, requestStr, responseStr, "执行失败"+ response.Message);
                    }

                }
            }

            return res;
        }

        /// <summary>
        /// 更新订单的 had_consume 字段
        /// </summary>
        /// <param name="context"></param>
        /// <param name="bcorder"></param>
        private void UpdateOrderConsum(EFContext context, Entity.BatchCustom.BatchCustomOrder bcorder)
        {
            string sqlUpdate = "update `batch_custom_order` set had_consume = 1,updator_id = @uid,updator = @updator,update_time = @updateTime where id = @id;";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@uid",0),
                new MySqlParameter("@updator","系统任务"),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@id",bcorder.ID)
           };
           context.Database.ExecuteSqlCommand(sqlUpdate, parms);
            context.SaveChanges();
        }

        /// <summary>
        /// 成功处理
        /// </summary>
        /// <param name="ctID"></param>
        /// <param name="request"></param>
        /// <param name="response"></param>
        private void UpdateTask(long taskId, decimal totalPrice, ExecuteStatusEnum excuteStatus, string request, string response, string msg,DateTime? excuteTime=null)
        {
            if (excuteTime == null) {
                excuteTime = DateTime.Now;
            }
            bCConsumeTaskRep.UpdateOne(x => x.ID == taskId, BCConsumeTaskRepository.Update.Set(x => x.Request, request).Set(x => x.Response, response).Set(x => x.TotalPrice, totalPrice)
                .Set(x => x.ExecuteTime, excuteTime.Value).Set(x => x.ExecuteStatus, excuteStatus).Inc(x => x.ExcuteCount, 1).Set(t => t.Msg, msg));
        }
    }
}
