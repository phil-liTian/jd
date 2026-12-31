using Mc.ClientUser.Service.ContractModel;
using Mc.MemberPro.Business;
using Mc.MemberPro.Code;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using Mc.MemberPro.MP.Repository;
using Mc.MemberPro.MP.Repository.Orders;
using Mc.MemberPro.MP.Service;
using RefreshData.DataMigration.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RefreshData.DataMigration
{
    /// <summary>
    /// 数据迁移
    /// </summary>
    public class DataMigrationFlush
    {
        #region Init
        /// <summary>
        /// 付费会员仓储
        /// </summary>
        private readonly MemberPlusRepo memberPlusRep;

        /// <summary>
        /// 订单仓储
        /// </summary>
        private readonly OrderRepo orderRep;

        /// <summary>
        /// 订单日志仓储
        /// </summary>
        private readonly OrderFlowLogRepo orderFlowLogRep;

        /// <summary>
        /// 订单
        /// </summary>
        private readonly OrderFundsRepository orderFundsRepo;

        /// <summary>
        /// 订单过期任务表仓储
        /// </summary>
        private readonly OrderExpireTaskRepository orderExpireTaskRep;

        /// <summary>
        /// 价格规格仓储
        /// </summary>
        private readonly PriceSpecRepo priceSpecRep;

        /// <summary>
        /// 卡级仓储
        /// </summary>
        private readonly CardLevelRepo cardLevelRepo;

        private readonly SerialNumberService serialNumberService;

        public DataMigrationFlush(MemberPlusRepo memberPlusRepo, OrderRepo orderRepo, OrderFlowLogRepo orderFlowLogRepo, OrderFundsRepository orderFundsRepository
            , OrderExpireTaskRepository orderExpireTaskRepository, PriceSpecRepo priceSpecRepo, CardLevelRepo cardLevelRepo, SerialNumberService serialNumberService)
        {
            this.memberPlusRep = memberPlusRepo;
            this.orderRep = orderRepo;
            this.orderFlowLogRep = orderFlowLogRepo;
            this.orderFundsRepo = orderFundsRepository;
            this.orderExpireTaskRep = orderExpireTaskRepository;
            this.priceSpecRep = priceSpecRepo;
            this.cardLevelRepo = cardLevelRepo;
            this.serialNumberService = serialNumberService;
        }
        #endregion


        private const string EXCEL_ORDER_FILE_PATH = "Files\\Order.xlsx";
        private const string EXCEL_MEMBERPRO_FILE_PATH = "Files\\MemberPro.xlsx";

        /// <summary>
        /// 商场ID
        /// </summary>
        private long mallID = 0;

        /// <summary>
        /// 商场价格规格集合
        /// </summary>
        private List<PriceSpec> specList;

        /// <summary>
        /// 商场卡级集合
        /// </summary>
        private List<CardLevel> cardLevleList;

        /// <summary>
        /// 用户信息字段
        /// key：手机号：value：用户信息Model
        /// </summary>
        private Dictionary<string, UserBatchCModel> userDic;

        private const long CREATE_ID = 1;
        private const string CREATE_NAME = "数据迁移";

        /// <summary>
        /// 启动刷数据
        /// </summary>
        /// <returns></returns>
        public async Task Start()
        {
            //顶端标题
            TopTitle();

            //获取商场ID
            GetMallID();

            Console.WriteLine("开始处理数据了，预计全流程耗时 1 分钟");

            //获取excel中相关数据集合
            Console.WriteLine("开始获取订单数据");
            List<OrderModel> orderModelList = GetOrderList();
            if (orderModelList == null || orderModelList.Count == 0)
            {
                Console.WriteLine("从excel中未获取到 订单 数据");
                return;
            }
            Console.WriteLine($"获取成功，本次共获取到 {orderModelList.Count} 条订单数据");

            //获取excel中相关数据集合
            Console.WriteLine("开始获取付费会员数据");
            List<MemberProModel> memberModelList = GetMemberList();
            if (memberModelList == null || memberModelList.Count == 0)
            {
                Console.WriteLine("从excel中未获取到 付费会员数据 数据");
                return;
            }
            Console.WriteLine($"获取成功，本次共获取到 {memberModelList.Count} 条付费会员数据");

            #region 数据校验
            foreach (OrderModel orderModel in orderModelList)
            {
                if (orderModel.EnableTime <= DateTime.Now.AddYears(-20) || orderModel.ExpireTime <= DateTime.Now.AddYears(-20))
                {
                    Console.WriteLine("订单有效期异常，对应用户手机号：{0}", orderModel.Mobile);
                    return;
                }
                if (orderModel.TotalPrice < 0)
                {
                    Console.WriteLine("订单支付金额异常，对应用户手机号：{0}", orderModel.Mobile);
                    return;
                }
                if (orderModel.SkuID <= 0)
                {
                    Console.WriteLine("订单规格ID为0，对应用户手机号：{0}", orderModel.Mobile);
                    return;
                }
            }
            foreach (MemberProModel memberProModel in memberModelList)
            {
                if (memberProModel.EnableTime <= DateTime.Now.AddYears(-20) || memberProModel.ExpireTime <= DateTime.Now.AddYears(-20))
                {
                    Console.WriteLine("付费会员有效期异常，对应用户手机号：{0}", memberProModel.Mobile);
                    return;
                }
            }
            #endregion

            //获取常规基础数据
            await GetBaseInfoList();

            //获取对应所有用户信息
            Console.WriteLine("开始获取全部用户信息");
            await GetAllUser(memberModelList);
            Console.WriteLine("全部用户信息获取完成，本次共实际获取到 {0} 个用户", userDic.Count);

            if (memberModelList.Count != userDic.Count)
            {
                Console.WriteLine("提供的付费会员数量与实际获取到的用户数量不一致，请确认后再执行本程序");
                return;
            }

            //订单数据处理
            Console.WriteLine("开始迁移订单数据");
            await HandleOrder(orderModelList);
            Console.WriteLine("订单数据迁移完成");

            //付费会员数据处理
            Console.WriteLine("开始迁移付费会员数据");
            await HandleMemberPro(memberModelList);
            Console.WriteLine("付费会员数据迁移完成");

            Console.WriteLine("恭喜，全部处理成功，可以通知相关人员进行验证了");
        }

        /// <summary>
        /// 获取商场ID
        /// </summary>
        private void GetMallID()
        {
            Console.Write("请输入要迁移数据的商场ID，刷入完成后键入回车：");
            mallID = long.Parse(Console.ReadLine());
            Console.WriteLine("您输入的商场ID是 {0}", mallID);
        }

        /// <summary>
        /// 订单标题
        /// </summary>
        private static void TopTitle()
        {
            Console.WriteLine("欢迎使用付费会员数据迁移工具");
            Console.WriteLine("在开始使用本工具之前，请确认已完成如下处理");
            Console.WriteLine("1. 在同级目录创建一个文件夹，并将其命名为：Files");
            Console.WriteLine("2. 将订单表命名为“Order.xlsx”并放到 Files 文件夹中");
            Console.WriteLine("3. 将付费会员表命名为“MemberPro.xlsx”并放到 Files 文件夹中");
        }

        /// <summary>
        /// 订单处理
        /// </summary>
        /// <param name="orderModelList"></param>
        /// <param name="specList"></param>
        /// <returns></returns>
        private async Task HandleOrder(List<OrderModel> orderModelList)
        {
            List<Order> orderList = new List<Order>(orderModelList.Count);
            foreach (OrderModel model in orderModelList)
            {
                Order order = await GetOrderEntity(model);
                orderList.Add(order);

                await orderRep.InsertAsync(order, MongoDB.Driver.WriteConcern.Acknowledged);

                //保存订单日志
                OrderFlowLog flowLog = new OrderFlowLog()
                {
                    FlowLogType = FlowLogType.Order,
                    MallID = mallID,
                    OrderID = order.ID,
                    OrderOperateType = OrderOperateType.Order_Pay,
                    Desc = "数据迁移",
                    OperateID = CREATE_ID,
                    OperateName = CREATE_NAME,
                    OperateTime = DateTime.Now
                };
                await orderFlowLogRep.InsertAsync(flowLog);

                //保存订单凭证
                OrderFunds funds = new OrderFunds()
                {
                    MallID = mallID,
                    CashType = Mc.Mall.Enum.PayType.AliAppPay,
                    Del = false,
                    OrderID = order.ID,
                    OrderNo = order.OrderNo,
                    PaymentType = PaymentType.Cash,
                    TotalPrice = order.TotalPrice,
                    TradePipelineType = TradePipelineType.Pay,
                    UpdateTime = DateTime.Now
                };
                await orderFundsRepo.InsertAsync(funds);

                //订单过期任务表
                if (order.OrderStatus == OrderStatus.Payed)
                {
                    OrderExpireTask orderExpireTask = new OrderExpireTask()
                    {
                        MallID = mallID,
                        OrderID = order.ID,
                        ExpireTime = order.ExpireTime,
                        CreateTime = DateTime.Now
                    };
                    await orderExpireTaskRep.InsertAsync(orderExpireTask);
                }
            }
        }

        /// <summary>
        /// 获取订单实体
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task<Order> GetOrderEntity(OrderModel model)
        {
            PriceSpec spec = specList.First(x => x.ID == model.SkuID);
            CardLevel cardLevel = cardLevleList.First(x => x.CardLevelName == model.CardLevelName);

            Order order = new Order()
            {
                OrderNo = await serialNumberService.GetOrderNo(mallID),
                PayOrderId = "",
                TransactionId = "",
                MarketPrice = Convert.ToDouble(model.MarketPrice),
                TotalPrice = Convert.ToDouble(model.TotalPrice),
                DiscountPrice = Convert.ToDouble(model.MarketPrice - model.TotalPrice),
                BuyTheWayType = BuyTheWayType.OnLine_Pay,
                PaymentType = PaymentType.Cash,
                CashType = Mc.Mall.Enum.PayType.WeixinPay,
                PaymentTime = DateTime.Now,
                EnableTime = model.EnableTime,
                ExpireTime = model.ExpireTime,
                CardLevelID = cardLevel.ID,
                SkuID = model.SkuID,
                IndateType = spec.IndateType,
                ValidDate = spec.ValidDate,
                FixedDateBegin = spec.FixedDateBegin,
                FixedDateEnd = spec.FixedDateEnd,
                UserID = model.UserID > 0 ? model.UserID : GetUserID(model.Mobile),
                NickName = "",
                Mobile = model.Mobile,
                CardNo = model.CardNo,
                IDNumber = model.IDNumber,
                RealName = model.RealName,
                OrderProcessStatus = OrderProcessStatus.Processed | OrderProcessStatus.Succes,
                OrderStatus = GetOrderStatus(model),
                OperateType = MemberPlusOperateType.Pay,
                RefundState = RefundState.NeverRefund,
                AuditState = AuditState.Waiting,
                Del = false,
                Status = 1,
                MallID = mallID
            };
            order.CreatorID = order.UpdatorID = CREATE_ID;
            order.Creator = order.Updator = CREATE_NAME;
            order.CreateTime = order.UpdateTime = DateTime.Now;

            return order;
        }

        /// <summary>
        /// 获取订单状态
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private OrderStatus GetOrderStatus(OrderModel model)
        {
            if (model.ExpireTime <= DateTime.Now)
            {
                return OrderStatus.Invalid;
            }

            return OrderStatus.Payed;
        }

        /// <summary>
        /// 付费会员数据处理
        /// </summary>
        /// <param name="memberModelList"></param>
        private async Task HandleMemberPro(List<MemberProModel> memberModelList)
        {
            List<MemberPlus> memberList = new List<MemberPlus>(memberModelList.Count);
            foreach (MemberProModel model in memberModelList)
            {
                MemberPlus member = GetMemberPlusEntity(model);
                memberList.Add(member);
            }

            await memberPlusRep.InsertBatchAsync(memberList);
        }

        /// <summary>
        /// 获取付费会员实体
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private MemberPlus GetMemberPlusEntity(MemberProModel model)
        {
            CardLevel cardLevel = cardLevleList.First(x => x.CardLevelName == model.CurentCardLevelName);

            MemberPlus member = new MemberPlus()
            {
                MallID = mallID,
                UserID = model.UserID > 0 ? model.UserID : GetUserID(model.Mobile),
                Mobile = model.Mobile,
                CardNo = model.CardNo,
                IDNumber = model.IdNumber,
                RealName = model.RealName,
                EnableTime = model.EnableTime,
                ExpireTime = model.ExpireTime,
                FirstBuyTime = model.FirstBuyTime,
                CardLevelID = cardLevel.ID,
                Status = 1,
                Del = false,
                MemberPlusStatus = GetEnumByDesc<MemberPlusStatus>(model.MemberPlusStatus)
            };

            if (member.UserID <= 0)
            {
                Console.WriteLine("ERROR：手机号：{0} 未获取到对应的UserID", model.Mobile);
            }

            member.CreatorID = member.UpdatorID = CREATE_ID;
            member.Creator = member.Updator = CREATE_NAME;
            member.CreateTime = member.UpdateTime = DateTime.Now;
            return member;
        }

        /// <summary>
        /// 获取订单数据集合
        /// </summary>
        /// <returns></returns>
        private List<OrderModel> GetOrderList()
        {
            DataTable orderDT = ExcelUtil.ExcelToDataTable2(EXCEL_ORDER_FILE_PATH, isFirstRowColumn: true);
            if (orderDT == null)
            {
                return new List<OrderModel>();
            }

            return ExcelUtil.ConvertToModel<OrderModel>(orderDT);
        }

        /// <summary>
        /// 获取付费会员数据集合
        /// </summary>
        /// <returns></returns>
        private List<MemberProModel> GetMemberList()
        {
            DataTable orderDT = ExcelUtil.ExcelToDataTable2(EXCEL_MEMBERPRO_FILE_PATH, isFirstRowColumn: true);
            if (orderDT == null)
            {
                return new List<MemberProModel>();
            }

            return ExcelUtil.ConvertToModel<MemberProModel>(orderDT);
        }

        /// <summary>
        /// 获取基础数据
        /// </summary>
        /// <returns></returns>
        private async Task GetBaseInfoList()
        {
            //获取商场对应的全部价格规格
            specList = await priceSpecRep.GetAll(mallID);

            //获取商场对应的全部卡级
            cardLevleList = await cardLevelRepo.GetAll(mallID);
        }

        #region 获取对应得所有用户信息
        /// <summary>
        /// 根据手机号获取用户ID
        /// </summary>
        /// <param name="mobile"></param>
        /// <returns></returns>
        private long GetUserID(string mobile)
        {
            if (userDic.ContainsKey(mobile))
            {
                return userDic[mobile].UserID;
            }

            return 0;
        }

        /// <summary>
        /// 获取所有用户信息
        /// </summary>
        /// <param name="memberList"></param>
        /// <returns></returns>
        private async Task GetAllUser(List<MemberProModel> memberList)
        {
            userDic = new Dictionary<string, UserBatchCModel>();

            var request = new GetUserBatchRequest() { GetList = new List<GetUserBatchModel>() };
            for (int i = 0; i < memberList.Count; i++)
            {
                request.GetList.Add(new GetUserBatchModel()
                {
                    MallID = mallID,
                    ParaType = 2,
                    ParaValue = memberList[i].Mobile,
                    RefID = i.ToString()
                });

                //每 100 个用户调用一次
                if ((i > 0 && i % 100 == 0) || i == memberList.Count - 1)
                {
                    await CallUser(request);
                }
            }
        }

        /// <summary>
        /// 调用用户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task CallUser(GetUserBatchRequest request)
        {
            var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(request);
            request.GetList = new List<GetUserBatchModel>();
            if (response.Code != (int)CodeEnum.Success)
            {
                Console.WriteLine("获取用户信息报错，错误信息：{0}", response.Message);
                return;
            }
            if (response.Data == null || response.Data.UserBatchDic == null)
            {
                Console.WriteLine("获取到的用户信息为空");
                return;
            }
            if (response.Data.UserBatchDic.Values.Count(x => x == null) > 0)
            {
                Console.WriteLine("获取到的用户信息为空");
                return;
            }

            //将全量用户信息储存下来
            foreach (var user in response.Data.UserBatchDic.Values)
            {
                if (userDic.ContainsKey(user.Mobile))
                {
                    continue;
                }

                userDic.Add(user.Mobile, user);
            }
        }
        #endregion

        /// <summary>
        /// 根据描述获取枚举对应值
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="desc"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public static T GetEnumByDesc<T>(string desc) where T : Enum
        {
            System.Reflection.FieldInfo[] fields = typeof(T).GetFields();
            foreach (System.Reflection.FieldInfo field in fields)
            {
                //获取描述属性
                object[] objs = field.GetCustomAttributes(typeof(DescriptionAttribute), false);
                if (objs.Length > 0 && (objs[0] as DescriptionAttribute).Description == desc)
                {
                    return (T)field.GetValue(null);
                }
            }

            throw new ArgumentException(String.Format($"{desc} 未能找到对应的枚举"));
        }
    }
}
