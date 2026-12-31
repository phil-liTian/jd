using Newtonsoft.Json;
using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.Business.Custom;
using ShoppingMall.ClientApp.Service.Custom;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Custom;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.ClientApp.ServiceModel.Request;
using ShoppingMall.ClientApp.ServiceModel.Response;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.ThirdParty.Service.Impl.Aigc;
using ShoppingMall.ThirdParty.Service.Impl.Aigc.Request;
using ShoppingMall.ThirdParty.Service.Impl.Aigc.Response;
using ShoppingMall.ThirdParty.Service.Impl.Aigc.Service;
using ShoppingMall.ThirdParty.Service.Model.JD.OrderJDSend;
using ShoppingMall.ThirdParty.Service.ThridLog;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ShoppingMall.ClientApp.Service
{
    public class ChatService
    {
        #region GetInstance

        private static Lazy<ChatService> _instance = new Lazy<ChatService>(() => new ChatService());
        public static ChatService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        private ChatService() { }

        #endregion



        /// <summary>
        /// 聊天会话 - 临时测试使用
        /// </summary>
        /// <param name="response"></param>
        /// <param name="stream"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task ChatTest(HttpResponseMessage response, Stream stream, ChatReuqest request, long uid)
        {
            var req = new GetChatRequest();
            req.ScenarioIdNo = AigcConfig.Chat_ScenarioIdNo;
            req.SessionID = request.SessionID;//用户会话Id userid+ScenarioID
            if (string.IsNullOrWhiteSpace(req.SessionID))
            {
                req.SessionID = Guid.NewGuid().ToString("n");
            }
            req.MallID = req.MallID;
            string input = request.Content;
            req.UserID = uid;
            if (request.OrderID > 0)
            {
                input = "简述我的订单信息";
                var tup = GetOrderPrompt(req.MallID, request.OrderID, uid);
                req.UserPromptList.Add(new PromptModel() { Content = tup.Item1, Index = 0 });
                req.ExtraData = JsonConvert.SerializeObject(new ExtraDataModel(1, tup.Item2));
            }
            req.InputList.Add(new PromptModel
            {
                Content = input,
                Index = 0
            });
            await AigcChatService.GetInstance.ChatTest(stream, req);
        }


        /// <summary>
        /// 获取寄语
        /// </summary>
        /// <param name="res"></param>
        /// <param name="request"></param>
        public async Task GetWishes(HttpResponseMessage res, Stream stream, GetWishesRequest request, long uid, string traceId)
        {
            var req = new GetChatRequest();
            req.ScenarioIdNo = AigcConfig.Wishs_ScenarioIdNo;
            req.SessionID = Guid.NewGuid().ToString("n");
            req.MallID = request.MallID;
            req.InputList.Add(new PromptModel
            {
                Content = request.Content,
                Index = 0,
            });
            req.UserID = uid;
            var jsonRes = GetJsonData(request.Literrary, request.Style);
            if (jsonRes.Code != Code.CodeEnum.Success)
            {
                AigcChatService.GetInstance.SetLog(request.MallID, JsonConvert.SerializeObject(request), jsonRes.Message, traceId, false);
                using (var writer = new StreamWriter(stream))
                {
                    writer.WriteLine(AigcChatService.GetInstance.GetUrlEncode(ChatResponseUtil<ChatModel>.Error(-1, jsonRes.Data)));
                    writer.Flush();
                }
                return;
            }
            req.UserPromptList.Add(new PromptModel() { Content = jsonRes.Data, Index = 0 });
            await AigcChatService.GetInstance.Chat(stream, req, traceId);
        }

        /// <summary>
        /// 获取json脚本内容
        /// </summary>
        /// <param name="literrary"></param>
        /// <param name="style"></param>
        /// <returns></returns>
        private ResponseModel<string> GetJsonData(int literrary, int style)
        {
            try
            {
                string jsonText = File.ReadAllText($"{AppDomain.CurrentDomain.BaseDirectory}/tip_data.json");
                var list = JsonConvert.DeserializeObject<List<PromptJsonModel>>(jsonText);
                string id = $"{literrary},{style}";
                string prompt = list.FirstOrDefault(x => x.id == id)?.prompt ?? "";
                return ResponseModel<string>.Success(prompt);
            }
            catch (Exception ex)
            {
                return ResponseModel<string>.Error(Code.CodeEnum.Error, "获取错误");
            }

        }

        /// <summary>
        /// 聊天会话
        /// </summary>
        /// <param name="response"></param>
        /// <param name="stream"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task Chat(HttpResponseMessage response, Stream stream, ChatReuqest request, long uid, string traceId)
        {
            using (var writer = new StreamWriter(stream))
            {
                try
                {
                    var req = new GetChatRequest();
                    req.ScenarioIdNo = AigcConfig.Chat_ScenarioIdNo;
                    req.SessionID = request.SessionID;//用户会话Id userid+ScenarioID
                    if (string.IsNullOrWhiteSpace(req.SessionID))
                    {
                        req.SessionID = Guid.NewGuid().ToString("n");
                    }
                    req.MallID = request.MallID;
                    string input = request.Content;
                    req.UserID = uid;
                    if (request.OrderID > 0)
                    {
                        input = "我选择了订单";
                        var tup = GetOrderPrompt(request.MallID, request.OrderID, uid);
                        req.UserPromptList.Add(new PromptModel() { Content = tup.Item1, Index = 0 });
                        req.ExtraData = JsonConvert.SerializeObject(new ExtraDataModel(1, tup.Item2));
                    }
                    if (!string.IsNullOrEmpty(request.Content))
                    {
                        input = request.Content;
                        //根据用户输入查找订单号信息
                        var tup = GetOrderPromptByInput(request.MallID, request.Content, uid);
                        string userPrompt = tup.Item1;
                        if (request.OrderID <= 0)
                        {
                            request.OrderID = tup.Item2;
                        }
                        if (!string.IsNullOrEmpty(userPrompt))
                        {
                            req.UserPromptList.Add(new PromptModel() { Content = userPrompt, Index = 0 });
                        }
                    }
                    req.InputList.Add(new PromptModel
                    {
                        Content = input,
                        Index = 0
                    });
                    await AigcChatService.GetInstance.Chat(stream, req, traceId, request.OrderID);
                }
                catch (Exception ex)
                {

                    var m = new ChatModel();
                    m.Finish = true;
                    m.Msg = ex.Message;
                    m.OrderID = request.OrderID;
                    AigcChatService.GetInstance.SetLog(request.MallID,JsonConvert.SerializeObject(request),ex.ToString(),traceId, false);
                    writer.WriteLine(AigcChatService.GetInstance.GetUrlEncode(ChatResponseUtil<ChatModel>.Error(-1, ex.Message, m)));
                    writer.Flush();
                }
            }

        }

        /// <summary>
        /// 根据用户输入查找订单号信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="content"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        private Tuple<string, long> GetOrderPromptByInput(long mallID, string content, long uid)
        {
            if (string.IsNullOrWhiteSpace(content)) { return new Tuple<string, long>("", 0); }
            string substr = "smo";
            int index = -1;
            var _content = content.ToLower();
            List<int> indexes = new List<int>();
            while ((index = _content.IndexOf(substr, index + 1)) != -1)
            {
                indexes.Add(index);
            }
            if (indexes.Count == 0)
            {
                return new Tuple<string, long>("", 0);
            }
            List<string> orderNoList = new List<string>();
            foreach (var i in indexes)
            {
                var orderNo = content.Substring(i, 23).ToUpper().Replace("SMO", "smo");
                if (orderNo.Length != 23) { continue; }
                orderNoList.Add(orderNo);
            }
            if (orderNoList.Count == 0) { return new Tuple<string, long>("", 0); }
            var customOrders = CustomOrderBusiness.GetInstance.GetCustomOrder(orderNoList, uid, 1);
            List<string> prompts = new List<string>();
            foreach (var customOrder in customOrders)
            {
                prompts.Add(GetOrderPrompt(mallID, 0, uid, customOrder, expandData: false).Item1);
            }
            if (prompts.Count > 0)
            {

                return new Tuple<string, long>(string.Join(",", prompts), customOrders.FirstOrDefault()?.ID ?? 0);
            }
            return new Tuple<string, long>("", 0);
        }

        /// <summary>
        /// 获取用户订单 Prompt
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderID"></param>
        /// <returns></returns>
        private Tuple<string, GetOrderCardInfoModel> GetOrderPrompt(long mallID, long orderID, long uid, CustomOrder customOrder = null, bool expandData = true)
        {
            if (customOrder == null)
            {
                customOrder = CustomOrderBusiness.GetInstance.GetCustomOrder(orderID);
                if (customOrder.UID != uid) { customOrder = null; }
            }
            if (customOrder == null) { return new Tuple<string, GetOrderCardInfoModel>("null", new GetOrderCardInfoModel()); }
            var customOrderDetails = CustomOrderBusiness.GetInstance.GetOrderDetailsByOrderId(customOrder.ID);
            var orderTime = customOrder.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
            string productName = string.Join(",", customOrderDetails.Select(x => x.ProductName).Distinct().ToList());
            string skuName = string.Join("、", customOrderDetails.Select(x => x.PropertyValueNames).Distinct().ToList());
            int qty = customOrderDetails.Sum(x => x.Quantity);
            var orderTotal = customOrderDetails.Sum(x => Convert.ToDecimal(x.OrlSalePrice) * x.Quantity);
            var orderStatusDesc = CustomOrderInfoService.GetInstance.GetOrderStatusName(customOrder);
            var logistics = "立即配送";
            if (customOrder.DeliverType == Enum.Custom.CDeliverTypeEnum.Deposit)
            {
                var orderDeposits = CustomOrderBusiness.GetInstance.getOrderDeposits(customOrder.ID, customOrderDetails.FirstOrDefault().ID);
                logistics = orderDeposits.OrderBy(x => x.ID).FirstOrDefault()?.Name ?? "";
            }
            string logisticsDesc = "暂无信息";
            if (customOrder.DeliverType == Enum.Custom.CDeliverTypeEnum.Logistics)
            {
                logisticsDesc = GetOrderExpress(customOrder.OrderID, logisticsDesc);
            }
            //存储单 发货物流信息 仅查找用户
            else
            {
                logisticsDesc = GetCellarExpress(customOrder.ID, customOrder.UID, logisticsDesc);
            }
            string orderDesc = $"{{\"订单号\":\"{customOrder.OrderNo}\",\"购买时间\":\"{orderTime}\",\"商品名\":\"{productName}\",\"规格名\":\"{skuName}\",\"购买数量\":\"{qty}件\",\"订单金额\":\"{orderTotal}元\",\"优惠金额\":\"{orderTotal - Convert.ToDecimal(customOrder.TotalPrice)}元\",\"实付金额\":\"{customOrder.TotalPrice}元\",\"订单状态\":\"{orderStatusDesc}\",\"收货方式\": \"{logistics}\",\"快递/物流信息\":\"{logisticsDesc}\"}}";
            //拓展字段相关信息
            GetOrderCardInfoModel orderCardInfo = null;
            if (expandData)
            {
                orderCardInfo = GetOrderCardInfo(customOrder, customOrderDetails);
            }
            return new Tuple<string, GetOrderCardInfoModel>(orderDesc, orderCardInfo);
        }

        /// <summary>
        /// 获取出库单物流信息
        /// </summary>
        /// <param name="cOrderID"></param>
        /// <param name="uid"></param>
        /// <param name="defaultDesc"></param>
        /// <returns></returns>
        private string GetCellarExpress(long cOrderID, long uid, string defaultDesc)
        {
            var wineCellars = WineCellarBusiness.GetInstance.GetCellarByCOrderId(cOrderID, uid);
            if (wineCellars.Count == 0) { return defaultDesc; }
            var cellarIds = wineCellars.Select(x => x.ID).ToList();
            var deliveryList = WineCellarBusiness.GetInstance.GetCellarDeliveryDetails(cellarIds);
            if (deliveryList.Count == 0) { return defaultDesc; }
            string logisticsDesc = "";
            foreach (var item in deliveryList)
            {
                var data = ExpressService.GetInstance.GetExpressFollowByExpressNumber_New(item.ID, sourceType: Enum.Express.SourceType.WineCellar);
                if (data == null)
                {
                    continue;
                }
                string newMsg = data.ExpressFollowList.OrderByDescending(x => x.ID).FirstOrDefault()?.ExpressContext ?? "暂无信息";
                logisticsDesc += $"{{ \"快递单号\": \"{data.ExpressInfo?.ExpressNumber?? "暂无信息"}\", \"最新信息\": \"{newMsg}\" }}";
            }
            if (string.IsNullOrWhiteSpace(logisticsDesc)) { return defaultDesc; }
            return $"[{logisticsDesc}]";
        }

        /// <summary>
        /// 物流订单单号
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="logisticsDesc"></param>
        /// <returns></returns>
        private string GetOrderExpress(long orderID, string defaultDesc)
        {
            string logisticsDesc = "";
            var data = ExpressService.GetInstance.GetExpressFollowByExpressNumber_New(orderID);
            if (data == null)
            {
                return defaultDesc;
            }
            if (data.ExpressInfo == null)
            {
                return defaultDesc;
            }
            string newMsg = data.ExpressFollowList.OrderByDescending(x => x.ID).FirstOrDefault()?.ExpressContext ?? "暂无信息";
            logisticsDesc = $"{{ \"快递单号\": \"{data.ExpressInfo.ExpressNumber}\", \"最新信息\": \"{newMsg}\" }}";
            return logisticsDesc;
        }


        /// <summary>
        /// 获取会话历史
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetChatHistoryModel>> GetChatHistory(GetChatHistoryRequest request, long userId)
        {
            var result = new ResponseModel<GetChatHistoryModel>();
            var data = new GetChatHistoryModel();
            data.SessionID = Guid.NewGuid().ToString("n");
            try
            {
                var res = await ChatHistoryService.GetInstance.Execute(new ChatHistoryRequest()
                {
                    MallID = request.MallID,
                    UserId = userId,
                    ScenarioIdNo = AigcConfig.Chat_ScenarioIdNo,
                    StartTime = DateTime.Now.AddDays(-3).ToString("yyyy-MM-dd HH:mm:ss"),//仅获取3天内的聊天内容
                    EndTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    PageIndex = request.PageIndex,
                    PageSize = 10,//每次返回10条
                }, request.MallID, userId.ToString());
                if (res.BizCode != 1 || res.Data == null || res.Data.TotalCount == 0)
                {
                    result.Data = data;
                    return result;
                }
                //if (request.PageIndex == 1)
                //{
                //    var lastChat = res.Data.Data.OrderByDescending(x => x.CreateTime).FirstOrDefault();
                //    data.SessionID =await GetSessionID(request.MallID,userId,data.SessionID,lastChat);
                //}
                foreach (var item in res.Data.Data)
                {
                    var history = new ChatHistory();
                    history.ShowType = string.IsNullOrWhiteSpace(item.ExtraData) ? 1 : 2;
                    history.UserContent = item.UserInput?.FirstOrDefault()?.Content ?? "";
                    if (!string.IsNullOrWhiteSpace(item.ExtraData))
                    {
                        history.UserContent = item.ExtraData;
                    }
                    history.SystemContent = item.ChoiceList.FirstOrDefault()?.Text ?? "";
                    data.Histories.Add(history);
                }
                result.Data = data;
            }
            catch (Exception ex)
            {
                result.Data = data;
            }
            return result;
        }

        /// <summary>
        /// 获取会话ID 逻辑
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userId"></param>
        /// <param name="sessionID"></param>
        /// <param name="lastChat"></param>
        /// <returns></returns>
        private async Task<string> GetSessionID(long mallID, long userId, string sessionID, ChatHistoryModel lastChat)
        {
            //未超过24小时，沿用上次的会话内容
            var now = DateTime.Now;
            var toDay_One = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd") + " 01:00:00");
            var toDay_Two = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd") + " 02:00:00");
            var toDay_Three = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd") + " 03:00:00");
            var ytd_Two = Convert.ToDateTime(DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd") + " 02:00:00");
            //每天凌晨2点到3点间隔 查看1点到两点之间是否有对话，有怎直接使用上次的会话Id
            if (toDay_Two <= now && now <= toDay_Three)
            {
                var res = await ChatHistoryService.GetInstance.Execute(new ChatHistoryRequest()
                {
                    MallID = mallID,
                    UserId = userId,
                    ScenarioIdNo = AigcConfig.Chat_ScenarioIdNo,
                    StartTime = toDay_One.ToString("yyyy-MM-dd HH:mm:ss"),
                    EndTime = toDay_Two.ToString("yyyy-MM-dd HH:mm:ss"),
                    PageIndex = 1,
                    PageSize = 1,//每次返回10条
                }, mallID, userId.ToString());
                if (res.Data != null && res.Data.TotalCount > 0)
                {
                    sessionID = lastChat.SessionID;
                }
            }
            else if (now < toDay_Two && lastChat.CreateTime > ytd_Two)
            {
                sessionID = lastChat.SessionID;
            }
            else if (now > toDay_Three && lastChat.CreateTime >= toDay_Two)
            {
                sessionID = lastChat.SessionID;
            }
            return sessionID;
        }

        /// <summary>
        /// 获取会话小卡片相关数据
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public ResponseModel<GetOrderCardInfoModel> GetOrderCardInfo(GetOrderCardInfoRequest request, long userId)
        {
            var customOrder = CustomOrderBusiness.GetInstance.GetCustomOrder(request.OrderID);
            var res = new ResponseModel<GetOrderCardInfoModel>();
            if (customOrder == null || customOrder.MallID != request.MallID || customOrder.UID != userId)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "参数错误，未查询到指定订单";
                return res;
            }
            var customOrderDetailList = CustomOrderBusiness.GetInstance.GetOrderDetailsByOrderId(customOrder.ID);
            res.Data = GetOrderCardInfo(customOrder, customOrderDetailList);
            return res;
        }

        /// <summary>
        /// 获取消息小卡片商品信息
        /// </summary>
        /// <param name="customOrder"></param>
        /// <param name="customOrderDetailList"></param>
        /// <returns></returns>
        private GetOrderCardInfoModel GetOrderCardInfo(CustomOrder customOrder, List<CustomOrderDetail> customOrderDetailList)
        {
            var data = new GetOrderCardInfoModel(customOrder.OrderNo, customOrder.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"));
            //获取订单对应商品默认图片
            List<Photo> photoList = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(customOrderDetailList.Select(x => x.ProductID), PhotoType.ProductPhoto);
            var customizeDetailList = CustomOrderBusiness.GetInstance.GetListByOrderIds(new List<long> { customOrder.ID });
            Dictionary<string, Tuple<string, string>> prePhotos = CustomPrePhotoBusiness.GetInstance.GetPhotos(customOrder.MallID, customizeDetailList);
            foreach (var orderDetail in customOrderDetailList)
            {
                var item = new OrderItemDto();
                item.ProductName = orderDetail.ProductName;
                item.TotalPrice = orderDetail.TotalPrice;
                var splits = orderDetail.PropertyValueNames.Split(',');
                item.WineBodyDesc = splits[0];
                item.RelishDesc = splits.Length > 1 ? splits[1] : "";
                item.Photo = photoList.FirstOrDefault(x => x.RID == orderDetail.ProductID)?.Url;
                List<OrderCustomizeDetail> customizeOrderListForOrderDetail = customizeDetailList.Where(x => x.COrderDetailID == orderDetail.ID).ToList();
                item.WinesLabelName = customizeOrderListForOrderDetail.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack)?.Property2 ?? "";
                var key = $"{customizeOrderListForOrderDetail.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel)?.CustomConfigID ?? 0}_{customizeOrderListForOrderDetail.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack)?.CustomConfigID ?? 0}";
                if (prePhotos.ContainsKey(key))
                {
                    var wineBody = customizeOrderListForOrderDetail.FirstOrDefault(x => x.Type == CustomConfigType.WineBody) ?? new OrderCustomizeDetail();

                    item.Photo = CustomOrderInfoService.GetInstance.GetPrePhoto(prePhotos[key], wineBody.Property4, item.Photo);
                }
                data.OrderItem.Add(item);
            }
            return data;
        }


        /// <summary>
        /// 获取用户选择订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public ResponseModel<List<GetUserOrdersModel>> GetUserOrdersForChat(GetUserOrdersForChatRequest request, long uid, int count = 10)
        {
            var res = new ResponseModel<List<GetUserOrdersModel>>();
            res.Data = CustomOrderService.GetInstance.GetUserOrdersModes(request.MallID, uid, count);
            return res;
        }

        /// <summary>
        /// 获取traceID
        /// </summary>
        /// <returns></returns>
        public string GetTraceID()
        {
            return ThridApiLogService.GetInstance.GetTraceID();
        }
    }
}
