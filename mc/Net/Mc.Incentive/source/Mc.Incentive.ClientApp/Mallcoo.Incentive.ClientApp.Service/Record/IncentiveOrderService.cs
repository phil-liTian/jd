using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Incentive.Business;
using Mc.Incentive.ClientApp.Business;
using Mc.Incentive.ClientApp.Code;
using Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp.Order;
using Mc.Incentive.ClientApp.Repository.Record;
using Mc.Incentive.ClientApp.Repository.Rule;
using Mc.Incentive.ClientApp.Repository.SP_Mall;
using Mc.Incentive.ClientApp.Service.Redis;
using Mc.Incentive.Entity;
using Mc.Incentive.Service.ContractModel.DTO.V1.Order;
using Mc.Incentive.Service.ContractModel.DTO.V1.Rule;
using Mc.Util;
using Mallcoo.Incentive.ClientApp.Repository;

namespace Mc.Incentive.ClientApp.Service.Record
{
    /// <summary>
    /// 满赠参与相关
    /// </summary>
    public class IncentiveOrderService
    {
        #region 仓储实例化
        /// <summary>
        /// 满赠基础信息-异步仓储
        /// </summary>
        private static IncentiveBaseRuleRepositoryAsync ibrRepAsync
        {
            get { return RepositoryContainer.Resolve<IncentiveBaseRuleRepositoryAsync>(); }
        }

        /// <summary>
        /// 满赠详细规则-异步仓储
        /// </summary>
        private static IncentiveAdvancedRuleRepositoryAsync iarRepAsync
        {
            get { return RepositoryContainer.Resolve<IncentiveAdvancedRuleRepositoryAsync>(); }
        }

        /// <summary>
        /// 满赠订单-异步仓储
        /// </summary>
        private static IncentiveOrderRepositoryAsync orderRepAsync
        {
            get { return RepositoryContainer.Resolve<IncentiveOrderRepositoryAsync>(); }
        }

        /// <summary>
        /// 满赠订单子项-异步仓储
        /// </summary>
        private static IncentiveOrderItemRepositoryAsync orderItemRepAsync
        {
            get { return RepositoryContainer.Resolve<IncentiveOrderItemRepositoryAsync>(); }
        }

        /// <summary>
        /// 操作加锁
        /// </summary>
        private static LockAsync_Redis LockRepAsync => RepositoryContainer.Resolve<LockAsync_Redis>();

        /// <summary>
        /// 商场
        /// </summary>
        private static MallRepository _mallRepository => RepositoryContainer.Resolve<MallRepository>();

        #endregion

        #region GetInstance

        private static readonly Lazy<IncentiveOrderService> _Lazy = new Lazy<IncentiveOrderService>(() => { return new IncentiveOrderService(); });

        public static IncentiveOrderService GetInstance
        {
            get { return _Lazy.Value; }
        }

        private IncentiveOrderService()
        {
        }

        #endregion GetInstance

        #region 满赠详细规则信息（包括具体奖品信息）
        /// <summary>
        /// 满赠详细规则信息（包括具体奖品信息）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetIARInfoByIDResponse> GetIARInfoByID(GetIARInfoByIDParam request)
        {
            var response = await Mc.Incentive.Service.Client.APIClient.GetInstance.GetIARInfoByIDAsync(request);
            return response;
        }
        #endregion

        #region 提交订单
        /// <summary>
        /// 满赠提交订单
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        public async Task<SubmitOrderResponse> SubmitOrder(SubmitOrderParam request)
        {
            var response = await Mc.Incentive.Service.Client.APIClient.GetInstance.SubmitOrderAsync(request);
            return response;
        }

        #endregion

        #region 满赠详情页-立即参与的要求验证（订单）
        /// <summary>
        /// 满赠详情页-立即参与的要求验证（订单）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ConfirmCheckResponse> ConfirmCheck(ConfirmCheckParam request)
        {
            var response = await Mc.Incentive.Service.Client.APIClient.GetInstance.ConfirmCheckAsync(request);
            return response;
        }
        #endregion

        #region 满赠领取页的小票列表
        /// <summary>
        /// 满赠领取页的小票列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetCBHByPageResponse> GetCBHByPage(GetCBHByPageParam request)
        {
            var response = await Mc.Incentive.Service.Client.APIClient.GetInstance.GetCBHByPageAsync(request);
            return response;
        }
        #endregion

        #region 满赠参与记录（分页）（订单）
        /// <summary>
        /// 满赠参与记录（分页）（订单）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetOrderListResponse> GetOrderList(GetOrderListParam request)
        {
            GetOrderListResponse response = new GetOrderListResponse();

            var groupID = await _mallRepository.GetGroupID(request.MallID);
            var orderList = await orderRepAsync.GetList(groupID, request.MallID, request.UserID, request.PageSize, request.PageIndex);
            if (orderList == null || !orderList.Any())
            {
                //不用DataIsNull是因为前端提示问题
                //response.Code = ClientCode.DataIsNull;
                response.Message = "暂无数据";
                return response;
            }
            #region 获取其对应的满赠基础规则和满赠详细规则信息
            var ibrIDs = orderList.Select(x => x.IBRID);
            var ibrList = await ibrRepAsync.GetListByIDs(ibrIDs);
            if (ibrList == null || !ibrList.Any())
            {
                response.Code = ClientCode.DataIsNull;
                response.Message = response.Code.Desc();
                return response;
            }
            var iarIDs = orderList.Select(x => x.IARID);
            var iarList = await iarRepAsync.GetListByIDs(iarIDs);
            if (iarList == null || !iarList.Any())
            {
                response.Code = ClientCode.DataIsNull;
                response.Message = response.Code.Desc();
                return response;
            }
            #endregion
            response.Data = new List<GetOrderListModel>();
            foreach (var item in orderList)
            {
                var ibrModel = ibrList.FirstOrDefault(x => x.ID == item.IBRID && x.JoinMallList.Any(m => m.ID == request.MallID));
                var iarModel = iarList.FirstOrDefault(x => x.ID == item.IARID);
                //正常是不可能为null的，此处防止数据对不上导致的永久性报错
                if (ibrModel == null || iarModel == null)
                {
                    continue;
                }
                GetOrderListModel olm = new GetOrderListModel()
                {
                    ID = item.ID,
                    CreateTime = item.CreateTime,
                    OrderState = item.OrderState,
                    OrderStateDesc = EnumToDescBusiness.OrderStateToDesc(item.OrderState),
                    IBRName = ibrModel.Name,
                    IARName = iarModel.Name,
                };
                #region 满赠基础规则设置赋值
                olm.IsActivityHeapConsume = ibrModel.IsActivityHeapConsume;
                olm.IsEverydayHeapConsume = ibrModel.IsEverydayHeapConsume;
                olm.IsSingleConsume = ibrModel.IsSingleConsume;
                olm.WeekList = ibrModel.WeekList;
                olm.IsSetDPTList = ibrModel.IsSetDPTList;
                olm.DPTList = ibrModel.DPTList;
                olm.IsConsumeQuota = ibrModel.IsConsumeQuota;
                olm.IsConsumeMoney = ibrModel.IsConsumeMoney;
                olm.IsConsumeScore = ibrModel.IsConsumeScore;
                olm.IsConsumeNumber = ibrModel.IsConsumeNumber;

                olm.ConsumeMoney = iarModel.ConsumeMoney;
                olm.ConsumeNumber = iarModel.ConsumeNumber;
                olm.ConsumeScore = iarModel.ConsumeScore;
                #endregion
                #region 星期和每日使用时段赋值
                olm.WeekDesc = CommonBusiness.GetWeekString(ibrModel.WeekList);
                if (olm.IsSetDPTList)
                {
                    olm.DPTDesc = CommonBusiness.GetDPTString(ibrModel.DPTList);
                }
                #endregion

                response.Data.Add(olm);
            }
            return response;
        }
        #endregion

        #region 满赠参与记录详情基本信息（订单）
        /// <summary>
        /// 满赠参与记录详情基本信息（订单）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetOrderBaseInfoResponse> GetOrderBaseInfo(GetOrderBaseInfoParam request)
        {
            GetOrderBaseInfoResponse response = new GetOrderBaseInfoResponse();
            if (request.ID <= 0 || request.MallID <= 0)
            {
                response.Code = ClientCode.ParamsError;
                response.Message = response.Code.Desc();
                return response;
            }
            //获取参与记录
            var groupID = await _mallRepository.GetGroupID(request.MallID);
            var order = await orderRepAsync.GetByID(groupID, request.MallID, request.UserID, request.ID);
            if (order == null)
            {
                response.Code = ClientCode.ParamsError;
                response.Message = response.Code.Desc();
                return response;
            }
            //获取子记录集合
            var orderItemList = await orderItemRepAsync.GetList(request.ID);
            if (orderItemList == null || !orderItemList.Any())
            {
                response.Code = ClientCode.ParamsError;
                response.Message = response.Code.Desc();
                return response;
            }
            //获取满赠相关信息（展示订单信息时，即使满赠被冻结或删除了也可以正常展示出来）
            var ibrModel = await ibrRepAsync.GetByID(request.MallID, order.IBRID, Enum.StateType.None);
            var iarModel = await iarRepAsync.GetByID(order.IBRID, order.IARID, Enum.StateType.None);
            if (ibrModel == null || iarModel == null)
            {
                response.Code = ClientCode.ParamsError;
                response.Message = response.Code.Desc();
                return response;
            }

            response.Data = ModelConverter.ConvertObject<IncentiveOrder, GetOrderBaseInfoModel>(order);
            #region 满赠基础规则设置赋值

            #region 赠品列表处理
            response.Data.SendScoreList = new List<SendScore>();
            response.Data.SendCouponList = new List<SendCoupon>();
            response.Data.SendLotteryList = new List<SendLottery>();
            foreach (var item in orderItemList)
            {
                if (item.SendScore != null && !string.IsNullOrEmpty(item.SendScore.ScoreNumber))
                {
                    response.Data.SendScoreList.Add(item.SendScore);
                }
                if (item.SendCouponList != null && item.SendCouponList.Any())
                {
                    response.Data.SendCouponList.AddRange(item.SendCouponList);
                }
                if (item.SendLotteryList != null && item.SendLotteryList.Any())
                {
                    response.Data.SendLotteryList.AddRange(item.SendLotteryList);
                }
            }
            #endregion

            response.Data.IBRName = ibrModel.Name;
            response.Data.IARName = iarModel.Name;
            response.Data.IsActivityHeapConsume = ibrModel.IsActivityHeapConsume;
            response.Data.IsEverydayHeapConsume = ibrModel.IsEverydayHeapConsume;
            response.Data.IsSingleConsume = ibrModel.IsSingleConsume;
            response.Data.WeekList = ibrModel.WeekList;
            response.Data.IsSetDPTList = ibrModel.IsSetDPTList;
            response.Data.DPTList = ibrModel.DPTList;
            response.Data.IsConsumeQuota = ibrModel.IsConsumeQuota;
            response.Data.IsConsumeMoney = ibrModel.IsConsumeMoney;
            response.Data.IsConsumeScore = ibrModel.IsConsumeScore;
            response.Data.IsConsumeNumber = ibrModel.IsConsumeNumber;

            response.Data.IsSendScore = iarModel.IsSendScore;
            response.Data.SendScore = iarModel.SendScore;
            response.Data.IsSendLottery = iarModel.IsSendLottery;
            response.Data.JoinLotteryList = iarModel.JoinLotteryList;
            response.Data.IsSendCoupon = iarModel.IsSendCoupon;
            response.Data.JoinCouponList = iarModel.JoinCouponList;

            response.Data.ConsumeMoney = iarModel.ConsumeMoney;
            response.Data.ConsumeMoneyMax = iarModel.ConsumeMoneyMax;
            response.Data.ConsumeScore = iarModel.ConsumeScore;
            response.Data.ConsumeScoreMax = iarModel.ConsumeScoreMax;
            response.Data.ConsumeNumber = iarModel.ConsumeNumber;
            response.Data.ConsumeNumberMax = iarModel.ConsumeNumberMax;
            #endregion
            #region 星期和每日使用时段赋值
            response.Data.WeekDesc = CommonBusiness.GetWeekString(response.Data.WeekList);
            if (response.Data.IsSetDPTList)
            {
                response.Data.DPTDesc = CommonBusiness.GetDPTString(response.Data.DPTList);
            }
            #endregion

            var mallIDAndSubGroupIDList = await _mallRepository.GetIDAndSubGroupID(groupID);
            var requestSubGroupID = mallIDAndSubGroupIDList?.FirstOrDefault(x => x.ID == request.MallID)?.SubGroupID ?? 0L;
            response.Data.IsSameSubGroup = order.MallID == request.MallID || (mallIDAndSubGroupIDList?.Any(x => x.ID == order.MallID && x.SubGroupID == requestSubGroupID) ?? false);
            response.Data.IsCurrentMall = order.MallID == request.MallID;
            return response;
        }
        #endregion

        #region 满赠参与记录-获取用户参与该满赠的所有消费记录（订单）
        /// <summary>
        /// 满赠参与记录-获取用户参与该满赠的所有消费记录（订单）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetOrderSMTListResponse> GetOrderSMTList(GetOrderSMTListParam request)
        {
            GetOrderSMTListResponse response = new GetOrderSMTListResponse();
            if (request.UserID <= 0 || request.ID <= 0 || request.MallID <= 0)
            {
                response.Code = ClientCode.ParamsError;
                response.Message = response.Code.Desc();
                return response;
            }
            var groupID = await _mallRepository.GetGroupID(request.MallID);
            var order = await orderRepAsync.GetByID(groupID, request.MallID, request.UserID, request.ID);
            if (order == null)
            {
                response.Code = ClientCode.ParamsError;
                response.Message = response.Code.Desc();
                return response;
            }
            var ibrModel = await ibrRepAsync.GetByID(order.MallID, order.IBRID, Enum.StateType.None);
            if (ibrModel == null)
            {
                response.Code = ClientCode.ParamsError;
                response.Message = response.Code.Desc();
                return response;
            }
            response.Data = new GetOrderSMTListModel();
            response.Data.OrderSMTList = order.SmallTicketList.Select(x => ModelConverter.ConvertObject<SmallTicket, GetOrderSMTList>(x)).ToList();
            response.Data.IsConsumeMoney = ibrModel.IsConsumeMoney;
            response.Data.IsConsumeNumber = ibrModel.IsConsumeNumber;
            response.Data.IsConsumeQuota = ibrModel.IsConsumeQuota;
            response.Data.IsConsumeScore = ibrModel.IsConsumeScore;
            return response;
        }
        #endregion

        #region 用户手动领取发放失败的赠品

        #region 领取单份赠品
        /// <summary>
        /// 手动领取单份赠品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetSendOneFailResponse> GetSendOneFail(GetSendOneFailParam request)
        {
            GetSendOneFailResponse response = new GetSendOneFailResponse();
            if (request.MallID <= 0 || request.UserID <= 0 || request.OrderID <= 0 || string.IsNullOrEmpty(request.SendID))
            {
                response.Code = ClientCode.ParamsError;
                response.Message = response.Code.Desc();
                return response;
            }
            //用户点击该满赠参与记录的每一个“重新领取”和“一键领取”按钮时，都需要间隔一段时间后才能再次操作
            bool lockResult = await LockRepAsync.LockeTake(request.UserID, LockType.SendOneGift);
            if (!lockResult)
            {
                response.Code = ClientCode.SendFail;
                response.Message = "您手速太快啦，请稍后再试吧！";
                return response;
            }
            response.Data = new GetSendOneFailModel();
            var nowTime = DateTime.Now;
            switch (request.SendType)
            {
                case 1: //领积分
                    var scoreResponse = await GetScore(request.MallID, request.UserID, request.OrderID, request.SendID, nowTime);
                    if (scoreResponse.Code == Incentive.Service.Code.ServiceCode.Success)
                    {
                        GetSendOneFail_Response(response, (ClientCode)scoreResponse.Code, scoreResponse.Message, scoreResponse.Data.SendID
                        , scoreResponse.Data.SendState, scoreResponse.Data.SendMsg);
                    }
                    else
                    {
                        response.Code = (ClientCode)scoreResponse.Code;
                        response.Message = scoreResponse.Message;
                    }
                    break;
                case 2: //领卡券
                    var couponResponse = await GetCoupon(request.MallID, request.UserID, request.OrderID, request.SendID, nowTime, request.PICMID);
                    if (couponResponse.Code == Incentive.Service.Code.ServiceCode.Success)
                    {
                        GetSendOneFail_Response(response, (ClientCode)couponResponse.Code, couponResponse.Message, couponResponse.Data.SendID
                        , couponResponse.Data.SendState, couponResponse.Data.SendMsg);
                    }
                    else
                    {
                        response.Code = (ClientCode)couponResponse.Code;
                        response.Message = couponResponse.Message;
                    }
                    break;
                case 3: //领抽奖机会
                    var lotteryResponse = await GetLottery(request.MallID, request.UserID, request.OrderID, request.BIID, request.SendID, nowTime);
                    if (lotteryResponse.Code == Incentive.Service.Code.ServiceCode.Success)
                    {
                        GetSendOneFail_Response(response, (ClientCode)lotteryResponse.Code, lotteryResponse.Message, lotteryResponse.Data.SendID
                            , lotteryResponse.Data.SendState, lotteryResponse.Data.SendMsg);
                    }
                    else
                    {
                        response.Code = (ClientCode)lotteryResponse.Code;
                        response.Message = lotteryResponse.Message;
                    }
                    break;
                default:
                    response.Code = ClientCode.ParamsError;
                    response.Message = response.Code.Desc();
                    break;
            }
            return response;
        }

        private void GetSendOneFail_Response(GetSendOneFailResponse response, ClientCode code, string message, string sendID
            , Enum.SendStateType sendState, string sendMsg)
        {
            response.Code = (ClientCode)code;
            response.Message = message;
            response.Data.SendID = sendID;
            response.Data.SendState = sendState;
            response.Data.SendMsg = sendMsg;
        }

        /// <summary>
        /// 领取积分
        /// </summary>
        /// <param name="mid">MallID</param>
        /// <param name="uid">UserID</param>
        /// <param name="orderID">满赠参与订单ID</param>
        /// <param name="sendID">选择的赠品ID</param>
        /// <param name="sendTime">发送赠品时间</param>
        /// <returns></returns>
        private async Task<Incentive.Service.ContractModel.DTO.V1.Order.GetScoreOneResponse> GetScore(long mid, long uid, long orderID, string sendID, DateTime sendTime)
        {
            var incentiveRequest = new Incentive.Service.ContractModel.DTO.V1.Order.GetScoreOneParam()
            {
                MallID = mid,
                OrderID = orderID,
                SendID = sendID,
                SendTime = sendTime,
                UserID = uid,
                OperatingMsg = "用户手动补领单份积分"
            };
            var incentiveResponse = await Mc.Incentive.Service.Client.APIClient.GetInstance.GetScoreOneAsync(incentiveRequest);
            return incentiveResponse;
        }

        /// <summary>
        /// 领取抽奖机会
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="orderID"></param>
        /// <param name="biid"></param>
        /// <param name="sendID"></param>
        /// <param name="sendTime"></param>
        /// <returns></returns>
        private async Task<Incentive.Service.ContractModel.DTO.V1.Order.GetLotteryOneResponse> GetLottery(long mid, long uid, long orderID, long biid, string sendID, DateTime sendTime)
        {
            var incentiveRequest = new Incentive.Service.ContractModel.DTO.V1.Order.GetLotteryOneParam()
            {
                BIID = biid,
                MallID = mid,
                OrderID = orderID,
                SendID = sendID,
                SendTime = sendTime,
                UserID = uid,
                OperatingMsg = "用户手动补领单份抽奖机会"
            };
            var incentiveResponse = await Mc.Incentive.Service.Client.APIClient.GetInstance.GetLotteryOneAsync(incentiveRequest);
            return incentiveResponse;
        }

        /// <summary>
        /// 领取卡券
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="order"></param>
        /// <param name="sendID"></param>
        /// <param name="sendTime"></param>
        /// <param name="picmID"></param>
        /// <returns></returns>
        public async Task<Incentive.Service.ContractModel.DTO.V1.Order.GetCouponOneResponse> GetCoupon(long mid, long uid, long orderID, string sendID, DateTime sendTime, long picmID)
        {
            var incentiveRequest = new Incentive.Service.ContractModel.DTO.V1.Order.GetCouponOneParam()
            {
                MallID = mid,
                OrderID = orderID,
                PICMID = picmID,
                SendID = sendID,
                SendTime = sendTime,
                UserID = uid,
                OperatingMsg = "用户手动补领单份卡券"
            };
            var incentiveResponse = await Mc.Incentive.Service.Client.APIClient.GetInstance.GetCouponOneAsync(incentiveRequest);
            return incentiveResponse;
        }

        #endregion

        #region 一键领取

        /// <summary>
        /// 一键补领
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetSendAllFailResponse> GetSendAllFail(GetSendAllFailParam request)
        {
            GetSendAllFailResponse response = new GetSendAllFailResponse();
            if (request.MallID <= 0 || request.OrderID <= 0 || request.UserID <= 0)
            {
                response.Code = ClientCode.ParamsError;
                response.Message = response.Code.Desc();
                return response;
            }
            var nowTime = DateTime.Now;
            //用户点击该满赠参与记录的每一个“重新领取”和“一键领取”按钮时，都需要间隔一段时间后才能再次点击该按钮
            bool lockResult = await LockRepAsync.LockeTake(request.UserID, LockType.SendAllGift);
            if (!lockResult)
            {
                response.Code = ClientCode.SendFail;
                response.Message = "您手速太快啦，请稍后再试吧！";
                return response;
            }
            var incentiveRequest = new Incentive.Service.ContractModel.DTO.V1.Order.GetAllBySendParam()
            {
                MallID = request.MallID,
                OrderID = request.OrderID,
                SendState = Enum.SendStateType.SendFail,
                SendTime = nowTime,
                UserID = request.UserID,
                OperatingMsg = "用户手动补领全部赠品"
            };
            var incentiveResponse = await Mc.Incentive.Service.Client.APIClient.GetInstance.GetAllBySendAsync(incentiveRequest);
            if (incentiveResponse.Code != Incentive.Service.Code.ServiceCode.Success || incentiveResponse.Data == null)
            {
                response.Code = (ClientCode)incentiveResponse.Code;
                response.Message = incentiveResponse.Message;
                return response;
            }
            #region 领取结果处理
            response.Data = new GetSendAllFailModel()
            {
                IsAllSuccess = true,
                IsAllFail = true
            };
            StringBuilder sb_Msg = new StringBuilder();
            if (incentiveResponse.Data.GetAllBySendScoreList != null && incentiveResponse.Data.GetAllBySendScoreList.Any())
            {
                var sendItemFailList = incentiveResponse.Data.GetAllBySendScoreList.Where(x => x.SendState == Enum.SendStateType.SendFail);
                if (sendItemFailList == null || !sendItemFailList.Any())
                {
                    response.Data.IsAllFail = false;
                }
                else
                {
                    response.Data.IsAllSuccess = false;
                    foreach (var item in sendItemFailList)
                    {
                        sb_Msg.Append("积分值领取失败，");
                    }
                }
            }
            if (incentiveResponse.Data.GetAllBySendLotteryList != null && incentiveResponse.Data.GetAllBySendLotteryList.Any())
            {
                var sendItemFailList = incentiveResponse.Data.GetAllBySendLotteryList.Where(x => x.SendState == Enum.SendStateType.SendFail);
                if (sendItemFailList == null || !sendItemFailList.Any())
                {
                    response.Data.IsAllFail = false;
                }
                else
                {
                    response.Data.IsAllSuccess = false;
                    foreach (var item in sendItemFailList)
                    {
                        sb_Msg.Append(item.Name + "领取失败，");
                    }
                }
            }
            if (incentiveResponse.Data.GetAllBySendCouponList != null && incentiveResponse.Data.GetAllBySendCouponList.Any())
            {
                var sendItemFailList = incentiveResponse.Data.GetAllBySendCouponList.Where(x => x.SendState == Enum.SendStateType.SendFail);
                if (sendItemFailList == null || !sendItemFailList.Any())
                {
                    response.Data.IsAllFail = false;
                }
                else
                {
                    response.Data.IsAllSuccess = false;
                    foreach (var item in sendItemFailList)
                    {
                        sb_Msg.Append(item.Name + "领取失败，");
                    }
                }
            }

            if (response.Data.IsAllSuccess)
            {
                response.Data.Msg = "赠品全部补领成功";
            }
            else if (response.Data.IsAllFail)
            {
                response.Data.Msg = "赠品全部补领失败";
            }
            else //部分成功，部分失败
            {
                response.Data.Msg = sb_Msg.ToString() + "其余赠品补领成功";
            }
            #endregion

            return response;
        }
        #endregion

        #endregion

        #region 获取当前订单处理状态
        /// <summary>
        /// 获取当前订单处理状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetOrderStateByIDResponse> GetOrderStateByID(GetOrderStateByIDParam request)
        {
            GetOrderStateByIDResponse response = new GetOrderStateByIDResponse();
            #region 参数校验
            if (request.MallID <= 0 || request.OrderID <= 0 || request.UserID <= 0)
            {
                response.Code = ClientCode.ParamsError;
                response.Message = response.Code.Desc() + "【01】";
                return response;
            }
            #endregion

            #region 基本数据获取及校验
            var groupID = await _mallRepository.GetGroupID(request.MallID);
            var order = await orderRepAsync.GetByID(groupID, request.MallID, request.UserID, request.OrderID);
            if (order == null)
            {
                response.Code = ClientCode.ParamsError;
                response.Message = response.Code.Desc() + "【02】";
                return response;
            }
            #endregion

            response.Data = ModelConverter.ConvertObject<IncentiveOrder, GetOrderStateByIDModel>(order);
            response.Data.OrderID = order.ID;
            return response;
        }
        #endregion
    }
}
