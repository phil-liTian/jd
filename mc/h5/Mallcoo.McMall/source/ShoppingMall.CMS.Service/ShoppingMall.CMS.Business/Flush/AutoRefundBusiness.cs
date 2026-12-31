using MongoDB.Repository;
using Raven.Rpc.HttpProtocol;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.ContractModel.ShoppingService.Refund;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Flush
{
    /// <summary>
    /// 部分长时间未核销的订单自动退货
    /// </summary>
    public class AutoRefundBusiness
    {
        #region GetInstance
        private static Lazy<AutoRefundBusiness> _lazy = new Lazy<AutoRefundBusiness>(() => { return new AutoRefundBusiness(); });
        public static AutoRefundBusiness GetInstance => _lazy.Value;
        private AutoRefundBusiness() { }
        #endregion

        public static readonly string ShoppingMallService_Secret = ConfigurationManager.AppSettings[nameof(ShoppingMallService_Secret)];

        public static readonly string ShoppingServiceUrl = ConfigurationManager.AppSettings[nameof(ShoppingServiceUrl)];

        /// <summary>
        /// 自提明细 仓储
        /// </summary>
        OrderDetailPickUpRepository orderDetailPickUpRep => MongoDB.Repository.RepositoryContainer.Resolve<OrderDetailPickUpRepository>();

        ShopShowConfigRepository shopShowConfigRep => MongoDB.Repository.RepositoryContainer.Resolve<ShopShowConfigRepository>();
        ConsumeTaskRepository consumeTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<ConsumeTaskRepository>();

        /// <summary>
        /// 刷数据
        /// </summary>
        public void Flush()
        {
            Console.WriteLine("开始刷数据");
            try
            {
                ShoppingMall.Service.Client.APIClient.Init(new RpcHttpClient(ShoppingServiceUrl));

                //部分长时间未核销的订单自动退货
                ExpiredOrderFlush();

                //部分长时间未核销的订单自动完成交易
                CompleteOrderFlush();

                Console.WriteLine("恭喜，流程全部完成！");
            }
            catch (Exception ex)
            {
                Console.WriteLine("执行报错，错误信息：{0}", ex);
            }
        }

        /// <summary>
        /// 部分长时间未核销的订单自动退货
        /// </summary>
        private void ExpiredOrderFlush()
        {
            Console.WriteLine("开始自动退款程序");
            using (UnitOfWork context = new UnitOfWork())
            {
                //读取文本中的OrderNo
                var orderNoList = ReadTextFileToList("AutoRefundOrderNos.txt");
                if (orderNoList.Count <= 0)
                {
                    Console.WriteLine("OrderNo配置文件中无有效订单号");
                    return;
                }

                //获取全部订单
                List<Order> orderList = context.OrderRep.GetList(x => orderNoList.Contains(x.OrderNo)).ToList();
                if (orderList == null || orderList.Count == 0) { return; }
                //获取全部订单明细
                List<OrderDetail> orderDetailList = context.OrderDetailRep.GetList(x => orderNoList.Contains(x.OrderNo) && x.OrderMode==Enum.OrderMode.Order).ToList();
                if (orderList == null || orderList.Count == 0) { return; }

                Dictionary<int, List<OrderDetail>> toRefundDetailDic = new Dictionary<int, List<OrderDetail>>();

                #region 数据分组
                foreach (var order in orderList)
                {
                    #region 基础数据判断
                    
                    if (order.ReceiptTime != null)
                    {
                        Console.WriteLine(order.OrderNo + ":该笔订单似乎已经核销过，请检查后重新退款");
                        continue;
                    }

                    var orderDetails = orderDetailList.Where(x => x.OrderNo == order.OrderNo).ToList();
                    if (orderDetails.Count == 0)
                    {
                        Console.WriteLine(order.OrderNo + ":未找到该笔订单下的订单明细，请检查后重新退款");
                        continue;
                    }

                    #endregion

                    //一笔订单如果有多个订单明细，需要按不同批次来执行，防止并发影响
                    for (int i = 0; i < orderDetails.Count; i++)
                    {
                        var orderDetail = orderDetails[i];
                        
                        if (toRefundDetailDic.ContainsKey(i))
                        {
                            toRefundDetailDic[i].Add(orderDetail);
                        }
                        else
                        {
                            toRefundDetailDic.Add(i, new List<OrderDetail>() { orderDetail });
                        }
                    }
                }

                #endregion

                #region 自动退款
                foreach (var toRefundDetail in toRefundDetailDic)
                {
                    foreach (var orderDetail in toRefundDetail.Value)
                    {
                        int backQuantity = (int)(orderDetail.Quantity - orderDetail.BackQuantity);
                        if (backQuantity <= 0)
                        {
                            continue;
                        }

                        var request = new AutoRefundRequest()
                        {
                            MallID = orderDetail.MallID,
                            ShopID = orderDetail.ShopID,
                            UID = orderDetail.UID,
                            UName = "自提逾期,系统自动退款",
                            OrderID = orderDetail.OrderID,
                            OrderDetailID = orderDetail.ID,
                            BackQuantity = backQuantity,
                            ReturnNote = "",
                            ReturnReason = "提货有效期已过，系统自动退款",
                            IsForce = true,
                            Timestamp = DateTime.UtcNow.ToString(),
                        };

                        request.Sign = SignAndValidateHelper.SignRequest(request, "shoppingmall");

                        var result = ShoppingMall.Service.Client.APIClient.GetInstance.AutoRefundSigned(request);
                        if (result.Code != 1)
                        {
                            Console.WriteLine(orderDetail.OrderNo + " - " + orderDetail.ID + ": 自动退款错误：" + result.Message + ";");
                        }
                        Console.WriteLine("OrderDetailID:"+ orderDetail.ID + "执行结束，等待3s...");
                        Thread.Sleep(3*1000);//每次执行完成后需要等待2s，减少并发，防止数据出错
                    }
                    
                    Console.WriteLine("批次执行完成等待60秒，用于回调执行");
                    Thread.Sleep(60 * 1000);
                    Console.WriteLine("开始执行下一批");
                }

                #endregion
            }
        }

        /// <summary>
        /// 部分长时间未核销的订单自动完成交易
        /// </summary>
        private void CompleteOrderFlush()
        {
            Console.WriteLine("开始自动完成交易程序");
            using (UnitOfWork context = new UnitOfWork())
            {
                //读取文本中的OrderNo
                var orderNoList = ReadTextFileToList("AutoCompleteOrderNos.txt");
                if (orderNoList.Count <= 0)
                {
                    Console.WriteLine("OrderNo配置文件中无有效订单号");
                    return;
                }

                //获取全部订单
                List<Order> orderList = context.OrderRep.GetList(x => orderNoList.Contains(x.OrderNo)).ToList();
                if (orderList == null || orderList.Count == 0) { return; }
                //获取全部的自提明细
                var orderIds = orderList.Select(x => x.ID).ToList();
                List<OrderDetailPickUp> orderDetailPickUpList = orderDetailPickUpRep.GetList(x => orderIds.Contains(x.OrderID));

                foreach (var order in orderList)
                {
                    if (order.OrderStatus != Enum.OrderStatus.Payed)
                    {
                        Console.WriteLine(order.OrderNo + ":非已支付状态下的订单，暂不支持");//存在备货情况，这样的订单还需要处理自提明细
                        continue;
                    }

                    if (order.DeliverType != Enum.DeliverType.StorePickup)
                    {
                        Console.WriteLine(order.OrderNo+ ":非自提订单，暂不支持");
                        continue;
                    }

                    var orderDetailPickUps = orderDetailPickUpList.Where(x => x.OrderID == order.ID).ToList();

                    if (orderDetailPickUps.Count <= 0)
                    {
                        OrderComplete(order, context);//完成订单交易，并消费积分、分账解冻、分佣解冻
                    }
                    else
                    {
                        //PickUpStatusEnum: Unuse => ExpireComplete
                        Console.WriteLine(order.OrderNo + ":存在自提明细，暂不支持");//需要处理自提明细
                        continue;
                    }
                }
            }
        }

        /// <summary>
        /// 订单手动交易成功
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="mallId"></param>
        public void OrderComplete(long orderId, long mallId) {
            using (UnitOfWork work=new UnitOfWork())
            {
                var order = work.OrderRep.Get(x => x.MallID == mallId && x.ID == orderId);
                OrderComplete(order, work);
            }
        }

        private void OrderComplete(Order order, UnitOfWork work)
        {
            //修改订单状态为完成交易
            if (order.OrderStatus != OrderStatus.Accomplished)
            {
                order.OrderStatus = OrderStatus.Accomplished;
                order.LogisticsStatus = LogisticsStatus.Received;
                order.ReceiptTime = DateTime.Now;
                order.UpdateTime = DateTime.Now;
                order.Updator = "System";
                order.UpdatorID = 0;
                work.OrderRep.Update(order);
                work.Save();
            }

            //已经消费积分的不再消费积分
            if (!order.IsConsumed)
            {
                #region 消费积分添加
                if (order.PayType != Mallcoo.Lib.Enum.PayType.NoSelect && order.TotalPrice2 > 0)
                {
                    //如何该商户开启了消费积分，则新增一条消费积分的任务表，并标识该订单为已经消费积分过(任务中标识)
                    var shopConfig = shopShowConfigRep.GetShopConfigByShopID(order.MallID, order.ShopID);
                    if (shopConfig != null && shopConfig.IsConsume)
                    {
                        //创建一条消费积分任务
                        ConsumeTask consumeTask = new ConsumeTask()
                        {
                            OrderID = order.ID
                        };

                        consumeTaskRep.Insert(consumeTask);
                    }
                }
                #endregion
            }

            #region 交易分账解冻
            TradeRebateBusiness.GetInstance.CreateTradeRebateThawTask(order);
            #endregion

            #region 分佣佣金解冻

            DistributionBusiness.GetInstance.AddDisReleaseTasks(order.ID, DateTime.Now);

            #endregion
        }

        //读取文本文件转换为List 
        public List<string> ReadTextFileToList(string fileName)
        {
            FileStream fs = new FileStream(fileName, FileMode.Open, FileAccess.Read);
            List<string> list = new List<string>();
            StreamReader sr = new StreamReader(fs);
            //使用StreamReader类来读取文件 
            sr.BaseStream.Seek(0, SeekOrigin.Begin);
            // 从数据流中读取每一行，直到文件的最后一行
            string tmp = sr.ReadLine();
            while (tmp != null)
            {
                list.Add(tmp);
                tmp = sr.ReadLine();
            }
            //关闭此StreamReader对象 
            sr.Close();
            fs.Close();
            return list;
        }

        //将List转换为TXT文件
        public void WriteListToTextFile(List<string> list, string txtFile)
        {
            //创建一个文件流，用以写入或者创建一个StreamWriter 
            FileStream fs = new FileStream(txtFile, FileMode.OpenOrCreate, FileAccess.Write);
            StreamWriter sw = new StreamWriter(fs);
            sw.Flush();
            // 使用StreamWriter来往文件中写入内容 
            sw.BaseStream.Seek(0, SeekOrigin.Begin);
            for (int i = 0; i < list.Count; i++) sw.WriteLine(list[i]);
            //关闭此文件t 
            sw.Flush();
            sw.Close();
            fs.Close();
        }

    }
}
