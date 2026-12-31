using Mc.Incentive.ClientApp.Business;
using Mc.Incentive.Entity;
using Mc.Incentive.Entity.Record;
using Mc.Incentive.Service.Code;
using Mc.Incentive.Service.ContractModel.DTO.V1.Order;
using Mc.Incentive.Service.Repository.Other;
using Mc.Incentive.Service.Repository.Record;
using Mc.Mall.Enum;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Incentive.Business;
using Mc.Incentive.Entity.Other;
using Mc.Incentive.Enum;
using Mc.Incentive.Service.ContractModel.DTO.V1;
using Mc.Incentive.Service.ContractModel.DTO.V1.Rule;
using Mc.Incentive.Service.ExtraChance;
using Mc.Incentive.Service.Log;
using Mc.Incentive.Service.Other;
using Mc.Incentive.Service.Repository.Rule;
using Mc.Incentive.Service.Repository.Statistics;
using Mc.Incentive.Service.Rule;
using Mc.Util;
using Mc.Incentive.Service.Redis;
using Mc.Incentive.Service.Repository.Taskz;
using Mc.Incentive.Entity.Taskz;

namespace Mc.Incentive.Service.Record
{
    /// <summary>
    /// 满赠参与相关
    /// </summary>
    public class IncentiveOrderService
    {
        #region 仓储实例化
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
        /// 满赠订单任务表
        /// </summary>
        private static OrderPoolTaskRepositoryAsync orderPoolRepAsync
        {
            get { return RepositoryContainer.Resolve<OrderPoolTaskRepositoryAsync>(); }
        }

        /// <summary>
        /// 满赠订单生命周期-异步仓储
        /// </summary>
        private static OrderLifeCycleRepositoryAsync orderLifeCycleRepAsync
        {
            get { return RepositoryContainer.Resolve<OrderLifeCycleRepositoryAsync>(); }
        }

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
        /// 满赠订单生命周期-异步仓储
        /// </summary>
        private static OrderLifeCycleRepositoryAsync orderLifeRepAsync
        {
            get { return RepositoryContainer.Resolve<OrderLifeCycleRepositoryAsync>(); }
        }

        /// <summary>
        /// 标准版库存回滚任务-异步仓储
        /// </summary>
        private static InventoryRollbackTaskRepositoryAsync irOrderTaskRepAsync
        {
            get { return RepositoryContainer.Resolve<InventoryRollbackTaskRepositoryAsync>(); }
        }

        /// <summary>
        /// 满赠总的每日统计-异步仓储
        /// </summary>
        private static TotalStatisticsRepositoryAsync totalSRepAsync
        {
            get { return RepositoryContainer.Resolve<TotalStatisticsRepositoryAsync>(); }
        }

        /// <summary>
        /// 满赠分满赠的总统计-异步仓储
        /// </summary>
        private static DailyStatisticsRepositoryAsync dailySRepAsync
        {
            get { return RepositoryContainer.Resolve<DailyStatisticsRepositoryAsync>(); }
        }

        /// <summary>
        /// 用户额外参与机会表 异步仓储实例
        /// </summary>
        private ExtraChanceInfoRepositoryAsync _extraChanceInfoRepoAsync => RepositoryContainer.Resolve<ExtraChanceInfoRepositoryAsync>();

        /// <summary>
        /// 满赠推送队列任务 异步仓储实例
        /// </summary>
        private IncentivePushMqTaskRepositoryAsync _incentivePushMqTaskRepoAsync => RepositoryContainer.Resolve<IncentivePushMqTaskRepositoryAsync>();

        /// <summary>
        /// 操作加锁
        /// </summary>
        private static LockAsync_Redis LockRepAsync => RepositoryContainer.Resolve<LockAsync_Redis>();
        #endregion

        #region Init

        private static readonly Lazy<IncentiveOrderService> _Lazy = new Lazy<IncentiveOrderService>(() => { return new IncentiveOrderService(); });

        public static IncentiveOrderService GetInstance
        {
            get { return _Lazy.Value; }
        }

        private IncentiveOrderService()
        {
        }

        #endregion Init

        #region 调用增加赠品方法-内部使用
        /// <summary>
        /// 领取指定的积分
        /// </summary>
        /// <param name="mid">MallID</param>
        /// <param name="uid">UserID</param>
        /// <param name="sendTime">赠送时间</param>
        /// <param name="sendScoreList">需要赠送的积分集合</param>
        /// <returns></returns>
        private async Task GetScore(long mid, long uid, DateTime sendTime, List<SendScore> sendScoreList)
        {
            foreach (var sendScore in sendScoreList)
            {
                #region 调用积分发放接口
                var bonusRequest = new ClientUser.Service.ContractModel.BonusPostRequest()
                {
                    Bonus = sendScore.Score,
                    BonusTime = sendTime,
                    CreatorID = uid,
                    UserID = uid,
                    BonusAction = ClientUser.Enum.BonusAction.FullGift,
                    MallID = mid,
                    RefID = sendScore.ScoreNumber
                };
                ClientUser.Service.ContractModel.BonusPostResponse bonusResponse = null;
                try
                {
                    bonusResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(bonusRequest);
                }
                catch (Exception ex)
                {
                    bonusResponse = new ClientUser.Service.ContractModel.BonusPostResponse()
                    {
                        Code = -1,
                        Message = "服务器错误"
                    };
                }
                #endregion

                sendScore.SendTime = sendTime;

                #region 积分发放结果处理
                if (bonusResponse.Code == (int)ServiceCode.Success || bonusResponse.Code == (int)ServiceCode.RepeatSubmit)
                {
                    sendScore.SendMsg = string.IsNullOrEmpty(bonusResponse.Message) ? "积分发放成功" : bonusResponse.Message;
                    sendScore.SendState = Enum.SendStateType.SendSuccess;
                }
                else
                {
                    sendScore.SendState = Enum.SendStateType.SendFail;
                    sendScore.SendMsg = string.IsNullOrEmpty(bonusResponse.Message) ? "积分发放失败" : bonusResponse.Message;
                }
                #endregion
            }
        }

        /// <summary>
        /// 领取指定抽奖的所有机会
        /// </summary>
        /// <param name="mid">MallID</param>
        /// <param name="uid">UserID</param>
        /// <param name="sendTime">赠送时间</param>
        /// <param name="iarId">子规则ID</param>
        /// <param name="iarName">子规则名称</param>
        /// <param name="sendLotteryList">需要赠送的抽奖集合</param>
        /// <returns></returns>
        private async Task GetLottery(long mid, long uid, DateTime sendTime, long iarId, string iarName, List<SendLottery> sendLotteryList)
        {
            //每个抽奖种类聚合后算出发放数量并发放一次
            var sendLottery_Dic = sendLotteryList.GroupBy(x => new { x.BIID, x.LotteryType }).ToDictionary(x => x.Key);

            foreach (var sendLotteryKey in sendLottery_Dic.Keys)
            {
                var values = sendLottery_Dic[sendLotteryKey];
                //需要发放的抽奖信息
                var sendLottery = values.FirstOrDefault();
                //需要发放的数量（该抽奖总的发放数量）
                var sendCount = values.Sum(x => x.SendCount);

                #region 调用增加抽奖机会接口
                Lottery.ContractModel.APIResponse lotteryResponse = await CallSendLottery(mid, uid, iarId, iarName, sendLottery, sendCount);
                #endregion

                #region 记录发放结果
                foreach (var l in values)
                {
                    l.SendTime = sendTime;
                    //发放成功
                    if (lotteryResponse.Code == Lottery.Enum.Code.Success)
                    {
                        l.SendState = Enum.SendStateType.SendSuccess;
                        l.SendMsg = string.IsNullOrEmpty(lotteryResponse.Message) ? "抽奖发放成功" : lotteryResponse.Message;
                    }
                    else //发放失败
                    {
                        l.SendState = Enum.SendStateType.SendFail;
                        l.SendMsg = string.IsNullOrEmpty(lotteryResponse.Message) ? "抽奖发放失败" : lotteryResponse.Message;
                    }
                }
                #endregion
            }
        }

        /// <summary>
        /// 调用抽奖发放奖励接口
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="iarId"></param>
        /// <param name="iarName"></param>
        /// <param name="sendLottery"></param>
        /// <param name="sendCount"></param>
        /// <returns></returns>
        private static async Task<Lottery.ContractModel.APIResponse> CallSendLottery(long mid, long uid, long iarId, string iarName, SendLottery sendLottery, int sendCount)
        {
            if (sendLottery.Version == Enum.Other.LotteryVersionType.V2)
            {
                return await CallSendLotteryV2(mid, uid, iarId, iarName, sendLottery, sendCount);
            }
            else
            {
                //老版抽奖(V1)已下线（旧域名 lottery.service.mallcoo.cn 已废弃），不支持发放
                return new Lottery.ContractModel.APIResponse()
                {
                    Code = Lottery.Enum.Code.Failure,
                    Message = "老版抽奖(V1)已下线，不支持发放"
                };
            }
        }

        /// <summary>
        /// 调用新版抽奖发放接口（V2）
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="iarId"></param>
        /// <param name="iarName"></param>
        /// <param name="sendLottery"></param>
        /// <param name="sendCount"></param>
        /// <returns></returns>
        private static async Task<Lottery.ContractModel.APIResponse> CallSendLotteryV2(long mid, long uid, long iarId, string iarName, SendLottery sendLottery, int sendCount)
        {
            Lottery.ContractModel.APIResponse lotteryResponse = null;
            //拼接入参
            var request = new Mallcoo.Fun.Service.ContractModel.DTO.API.V1.Lottery.Param.UserAddChanceParam()
            {
                MallID = mid,
                TracID = sendLottery.ID,
                ChannelNo = 26,
                ChannelBusinessID = iarId + "",
                ChannelBusinessName = iarName,
                SendUserChances = new List<Mallcoo.Fun.Service.ContractModel.DTO.API.V1.Lottery.Param.SendUserChance>()
            };
            Mallcoo.Fun.Service.ContractModel.DTO.API.V1.Lottery.Param.SendUserChance sendUserChance = new Mallcoo.Fun.Service.ContractModel.DTO.API.V1.Lottery.Param.SendUserChance()
            {
                UserID = uid,
                SendUserChanceItems = new List<Mallcoo.Fun.Service.ContractModel.DTO.API.V1.Lottery.Param.SendUserChanceItem>()
            };
            request.SendUserChances.Add(sendUserChance);
            sendUserChance.SendUserChanceItems.Add(new Mallcoo.Fun.Service.ContractModel.DTO.API.V1.Lottery.Param.SendUserChanceItem()
            {
                LotteryID = sendLottery.BIID,
                Count = sendCount,
                LotteryType = sendLottery.LotteryType
            });
            try
            {
                //调用接口
                var response = await Mallcoo.Fun.Service.Client.APIClient.GetInstance.SendUserChance(request);
                lotteryResponse = new Lottery.ContractModel.APIResponse()
                {
                    Code = (Lottery.Enum.Code)response.Code,
                    Message = response.Message
                };
            }
            catch (Exception ex)
            {
                lotteryResponse = new Lottery.ContractModel.APIResponse()
                {
                    Code = Lottery.Enum.Code.Failure,
                    Message = "服务器错误（V2）" + ex.ToString()
                };
            }
            return lotteryResponse;
        }

        /// <summary>
        /// 领取指定的所有卡券
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <param name="mid">MallID</param>
        /// <param name="uid">UserID</param>
        /// <param name="sendTime">赠送时间</param>
        /// <param name="orderNumber">订单编号</param>
        /// <param name="nickName">用户昵称</param>
        /// <param name="userName">用户名称</param>
        /// <param name="cardNo">会员卡号</param>
        /// <param name="mobile">手机号</param>
        /// <param name="sendCouponList">需要赠送的卡券集合</param>
        /// <returns></returns>
        private async Task GetCoupon(long groupID, long mid, long uid, DateTime sendTime, string orderNumber, string nickName, string userName, string cardNo
            , string mobile, DataSource dataSource, List<SendCoupon> sendCouponList)
        {
            var couponRequest = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam();

            #region 调用发券接口
            //允许部分成功部分失败
            couponRequest.IsAllSuccess = false;
            couponRequest.MallID = mid;
            couponRequest.GroupID = groupID;
            couponRequest.ChangeChannel = groupID > 0 ? CouponCenter.Enum.CouponChangeChannelV2.Incentive_Group : CouponCenter.Enum.CouponChangeChannelV2.Incentive;
            couponRequest.ChangePlatform = (CouponCenter.Enum.CouponChangePlatformV2)EnumToEnumBusiness.ToCouponPlatformEnum(dataSource);
            couponRequest.ReceiveState = CouponCenter.Enum.ReceiveState.Receive;
            couponRequest.UserList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
            foreach (var sendCoupon in sendCouponList)
            {
                couponRequest.UserList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo()
                {
                    BussinessID = orderNumber,
                    NickName = nickName,
                    UserName = userName,
                    CardNo = cardNo,
                    Mobile = mobile,
                    PICMID = sendCoupon.PICMID,
                    TraceID = sendCoupon.ID,
                    UserID = uid
                });
            }
            Coupon.API.ContractModel.APIResponse<List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponModel>> couponResponse = null;
            try
            {
                couponResponse = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(couponRequest);
            }
            catch (Exception ex)
            {
                couponResponse = new Coupon.API.ContractModel.APIResponse<List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponModel>>()
                {
                    Code = Coupon.API.ClientCode.APIClientCode.Failure,
                    Message = "服务器错误"
                };
            }
            #endregion

            #region 处理领取结果
            foreach (var sendCoupon in sendCouponList)
            {
                sendCoupon.SendTime = sendTime;
                if (couponResponse.Code == Coupon.API.ClientCode.APIClientCode.Success)
                {
                    var responseModel = couponResponse.Data.FirstOrDefault(x => x.TraceID == sendCoupon.ID);
                    if (responseModel.Code == Coupon.API.ClientCode.APIClientCode.Success || responseModel.Code == Coupon.API.ClientCode.APIClientCode.CouponReceive)
                    {
                        sendCoupon.CVIID = responseModel.CVIID;
                        sendCoupon.SendState = Enum.SendStateType.SendSuccess;
                        sendCoupon.SendMsg = string.IsNullOrEmpty(couponResponse.Message) ? "券发放成功" : couponResponse.Message;
                    }
                    else
                    {
                        sendCoupon.SendState = Enum.SendStateType.SendFail;
                        sendCoupon.SendMsg = string.IsNullOrEmpty(responseModel.CodeMsg) ? "券发放失败" : responseModel.CodeMsg;
                    }
                }
                else
                {
                    sendCoupon.SendState = Enum.SendStateType.SendFail;
                    sendCoupon.SendMsg = string.IsNullOrEmpty(couponResponse.Message) ? "券发放失败" : couponResponse.Message;
                }
            }
            #endregion
        }
        #endregion

        #region 单份赠品领取

        /// <summary>
        /// 领取单份积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetScoreOneResponse> GetScoreOne(GetScoreOneParam request)
        {
            GetScoreOneResponse response = new GetScoreOneResponse();
            if (request.MallID <= 0 || request.UserID <= 0 || request.OrderID <= 0 || string.IsNullOrEmpty(request.SendID))
            {
                response.Code = ServiceCode.ParamsError;
                response.Message = response.Code.Desc() + "[01]";
                return response;
            }
            var groupID = await MallService.GetInstance.GetGroupID(request.MallID);
            var order = await orderRepAsync.GetByID(groupID, request.MallID, request.UserID, request.OrderID);
            var result = CheckOrderBySend(order);
            if (result.Code != ServiceCode.Success)
            {
                response.Code = result.Code;
                response.Message = result.Message;
                return response;
            }
            var orderItem = await orderItemRepAsync.GetScore(request.OrderID, request.SendID);
            if (orderItem == null || orderItem.SendScore == null)
            {
                response.Code = ServiceCode.ParamsError;
                response.Message = response.Code.Desc() + "[02]";
                return response;
            }
            if (orderItem.SendScore.SendState != Enum.SendStateType.SendFail)
            {
                response.Code = ServiceCode.ParamsError;
                response.Message = "当前赠品不处于发放失败状态，无法手动领取";
                return response;
            }
            List<SendScore> sendScoreList = new List<SendScore>();
            sendScoreList.Add(orderItem.SendScore);
            try
            {
                await GetScore(order.MallID, request.UserID, request.SendTime, sendScoreList);
                response.Data = new GetScoreOneModel()
                {
                    SendID = request.SendID,
                    SendMsg = orderItem.SendScore.SendMsg,
                    SendState = orderItem.SendScore.SendState
                };
                #region 更新数据库中的赠品领取状态
                await orderItemRepAsync.UpdateBySendScore(request.OrderID, orderItem.SendScore);
                #endregion
                #region 若当前赠品发送成功，则修改“订单总发送状态调整任务”，重新去判定订单总的发送状态
                if (orderItem.SendScore.SendState == Enum.SendStateType.SendSuccess)
                {
                    string id = string.Format("{0}_{1}", Entity.Other.PoolTaskType.OrderSendState.ToString(), request.OrderID); ;
                    await orderPoolRepAsync.AddSendState(id, request.OrderID, order.MallID);
                }
                #endregion

                await SaveOrderLife(order, request.OperatingID, request.OperatingName, request.OperatingMsg);
            }
            catch (Exception ex)
            {
                response.Code = ServiceCode.Error;
                response.Message = ex.Message;
                return response;
            }
            return response;
        }

        /// <summary>
        /// 领取单条抽奖的所有机会
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetLotteryOneResponse> GetLotteryOne(GetLotteryOneParam request)
        {
            GetLotteryOneResponse response = new GetLotteryOneResponse();
            if (request.MallID <= 0 || request.UserID <= 0 || request.OrderID <= 0 || string.IsNullOrEmpty(request.SendID))
            {
                response.Code = ServiceCode.ParamsError;
                response.Message = response.Code.Desc() + "[01]";
                return response;
            }
            var groupID = await MallService.GetInstance.GetGroupID(request.MallID);
            var order = await orderRepAsync.GetByID(groupID, request.MallID, request.UserID, request.OrderID);
            var result = CheckOrderBySend(order);
            if (result.Code != ServiceCode.Success)
            {
                response.Code = result.Code;
                response.Message = result.Message;
                return response;
            }
            var orderItem = await orderItemRepAsync.GetLottery(request.OrderID, request.SendID);
            if (orderItem == null || orderItem.SendLotteryList == null || !orderItem.SendLotteryList.Any())
            {
                response.Code = ServiceCode.ParamsError;
                response.Message = response.Code.Desc() + "[02]";
                return response;
            }
            var sendLottery = orderItem.SendLotteryList.FirstOrDefault(x => x.ID == request.SendID);
            if (sendLottery == null)
            {
                response.Code = ServiceCode.ParamsError;
                response.Message = response.Code.Desc() + "[03]";
                return response;
            }
            if (sendLottery.SendState != Enum.SendStateType.SendFail)
            {
                response.Code = ServiceCode.ParamsError;
                response.Message = "当前赠品不处于发放失败状态，无法手动领取";
                return response;
            }
            List<SendLottery> sendLotteryList = new List<SendLottery>();
            sendLotteryList.Add(sendLottery);
            try
            {
                await GetLottery(order.MallID, request.UserID, request.SendTime, order.IARID, order.IARName, sendLotteryList);
                #region 更新数据库中的赠品领取状态
                await orderItemRepAsync.UpdateBySendLottery(request.OrderID, sendLottery);
                #endregion
                response.Data = new GetLotteryOneModel()
                {
                    SendID = sendLottery.ID,
                    SendMsg = sendLottery.SendMsg,
                    SendState = sendLottery.SendState
                };
                #region 若当前赠品发送成功，则修改“订单总发送状态调整任务”，重新去判定订单总的发送状态
                if (sendLottery.SendState == Enum.SendStateType.SendSuccess)
                {
                    string id = string.Format("{0}_{1}", Entity.Other.PoolTaskType.OrderSendState.ToString(), request.OrderID); ;
                    await orderPoolRepAsync.AddSendState(id, request.OrderID, order.MallID);
                }
                #endregion

                await SaveOrderLife(order, request.OperatingID, request.OperatingName, request.OperatingMsg);
            }
            catch (Exception ex)
            {
                response.Code = ServiceCode.Error;
                response.Message = ex.Message;
                return response;
            }
            return response;
        }

        /// <summary>
        /// 领取单份卡券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetCouponOneResponse> GetCouponOne(GetCouponOneParam request)
        {
            GetCouponOneResponse response = new GetCouponOneResponse();
            if (request.MallID <= 0 || request.UserID <= 0 || request.OrderID <= 0 || string.IsNullOrEmpty(request.SendID))
            {
                response.Code = ServiceCode.ParamsError;
                response.Message = response.Code.Desc() + "[01]";
                return response;
            }
            var groupID = await MallService.GetInstance.GetGroupID(request.MallID);
            var order = await orderRepAsync.GetByID(groupID, request.MallID, request.UserID, request.OrderID);
            var result = CheckOrderBySend(order);
            if (result.Code != ServiceCode.Success)
            {
                response.Code = result.Code;
                response.Message = result.Message;
                return response;
            }
            var orderItem = await orderItemRepAsync.GetCoupon(request.OrderID, request.SendID);
            if (orderItem == null || orderItem.SendCouponList == null || !orderItem.SendCouponList.Any())
            {
                response.Code = ServiceCode.ParamsError;
                response.Message = response.Code.Desc() + "[02]";
                return response;
            }
            var sendCoupon = orderItem.SendCouponList.FirstOrDefault(x => x.ID == request.SendID);
            if (sendCoupon == null)
            {
                response.Code = ServiceCode.ParamsError;
                response.Message = response.Code.Desc() + "[03]";
                return response;
            }
            if (sendCoupon.SendState != Enum.SendStateType.SendFail)
            {
                response.Code = ServiceCode.ParamsError;
                response.Message = "当前赠品不处于发放失败状态，无法手动领取";
                return response;
            }
            List<SendCoupon> sendCouponList = new List<SendCoupon>();
            sendCouponList.Add(sendCoupon);
            try
            {
                await GetCoupon(order.GroupID, order.MallID, request.UserID, request.SendTime, order.OrderNumber, order.NickName, order.UserName, order.CardNo, order.Mobile, order.DataSource, sendCouponList);
                #region 更新数据库中的赠品领取状态
                await orderItemRepAsync.UpdateBySendCoupon(request.OrderID, sendCoupon);
                #endregion
                response.Data = new GetCouponOneModel()
                {
                    SendID = sendCoupon.ID,
                    SendMsg = sendCoupon.SendMsg,
                    SendState = sendCoupon.SendState
                };
                #region 若当前赠品发送成功，则修改“订单总发送状态调整任务”，重新去判定订单总的发送状态
                if (sendCoupon.SendState == Enum.SendStateType.SendSuccess)
                {
                    string id = string.Format("{0}_{1}", Entity.Other.PoolTaskType.OrderSendState.ToString(), request.OrderID); ;
                    await orderPoolRepAsync.AddSendState(id, request.OrderID, order.MallID);
                }
                #endregion

                await SaveOrderLife(order, request.OperatingID, request.OperatingName, request.OperatingMsg);
            }
            catch (Exception ex)
            {
                response.Code = ServiceCode.Error;
                response.Message = ex.Message;
                return response;
            }
            return response;
        }

        #endregion 

        #region 一键补领（领取所有发送失败/待发送的赠品）

        /// <summary>
        /// 领取该订单中（满赠参与记录）所有发送失败/待发送的赠品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetAllBySendResponse> GetAllBySend(GetAllBySendParam request)
        {
            GetAllBySendResponse response = new GetAllBySendResponse();

            #region 基础参数和数据校验
            if (request.MallID <= 0 || request.UserID <= 0 || request.OrderID <= 0)
            {
                response.Code = ServiceCode.ParamsError;
                response.Message = response.Code.Desc() + "[01]";
                return response;
            }
            if (request.SendState != Enum.SendStateType.SendWait && request.SendState != Enum.SendStateType.SendFail)
            {
                response.Code = ServiceCode.ParamsError;
                response.Message = response.Code.Desc() + "[请传入一个正确的SendState]";
                return response;
            }

            var groupID = await MallService.GetInstance.GetGroupID(request.MallID);
            var order = await orderRepAsync.GetByID(groupID, request.MallID, request.UserID, request.OrderID);
            var result = CheckOrderBySend(order);
            if (result.Code != ServiceCode.Success)
            {
                response.Code = result.Code;
                response.Message = result.Message;
                return response;
            }
            var orderItemList = await orderItemRepAsync.GetListByOrderID(request.OrderID);
            if (orderItemList == null || !orderItemList.Any())
            {
                response.Code = ServiceCode.ParamsError;
                response.Message = response.Code.Desc() + "[02]";
                return response;
            }
            #endregion

            #region 处理需要重新发送的赠品集合
            List<SendScore> sendScoreList = new List<SendScore>();
            List<SendLottery> sendLotteryList = new List<SendLottery>();
            List<SendCoupon> sendCouponList = new List<SendCoupon>();
            GetSendList(orderItemList, sendScoreList, sendLotteryList, sendCouponList, request.SendState);
            #endregion

            response.Data = new GetAllBySendModel();

            #region 赠送积分
            if (sendScoreList.Any())
            {
                await GetScore(order.MallID, request.UserID, request.SendTime, sendScoreList);
                response.Data.GetAllBySendScoreList = new List<GetAllBySendScoreModel>();
                #region 更新数据库中的赠品领取状态
                foreach (var sendScore in sendScoreList)
                {
                    response.Data.GetAllBySendScoreList.Add(new GetAllBySendScoreModel()
                    {
                        SendID = sendScore.ScoreNumber,
                        SendMsg = sendScore.SendMsg,
                        SendState = sendScore.SendState
                    });
                    await orderItemRepAsync.UpdateBySendScore(request.OrderID, sendScore);
                }
                #endregion
            }
            #endregion

            #region 赠送抽奖机会
            if (sendLotteryList.Any())
            {
                await GetLottery(order.MallID, request.UserID, request.SendTime, order.IARID, order.IARName, sendLotteryList);
                response.Data.GetAllBySendLotteryList = new List<GetAllBySendLotteryModel>();
                #region 更新数据库中的赠品领取状态
                foreach (var sendLottery in sendLotteryList)
                {
                    response.Data.GetAllBySendLotteryList.Add(new GetAllBySendLotteryModel()
                    {
                        Name = sendLottery.BIName,
                        SendID = sendLottery.ID,
                        SendMsg = sendLottery.SendMsg,
                        SendState = sendLottery.SendState,

                    });
                    await orderItemRepAsync.UpdateBySendLottery(request.OrderID, sendLottery);
                }
                #endregion
            }
            #endregion

            #region 赠送卡券
            if (sendCouponList.Any())
            {
                await GetCoupon(order.GroupID, order.MallID, request.UserID, request.SendTime, order.OrderNumber, order.NickName, order.UserName, order.CardNo, order.Mobile, order.DataSource, sendCouponList);
                response.Data.GetAllBySendCouponList = new List<GetAllBySendCouponModel>();
                #region 更新数据库中的赠品领取状态
                foreach (var sendCoupon in sendCouponList)
                {
                    response.Data.GetAllBySendCouponList.Add(new GetAllBySendCouponModel()
                    {
                        Name = sendCoupon.CVRName,
                        CVIID = sendCoupon.CVIID,
                        SendID = sendCoupon.ID,
                        SendMsg = sendCoupon.SendMsg,
                        SendState = sendCoupon.SendState
                    });
                    await orderItemRepAsync.UpdateBySendCoupon(request.OrderID, sendCoupon);
                }
                #endregion
            }
            #endregion

            #region 修改“订单总发送状态调整任务”，重新去判定订单总的发送状态 
            if (sendScoreList.Any() || sendLotteryList.Any() || sendCouponList.Any())
            {
                string id = string.Format("{0}_{1}", Entity.Other.PoolTaskType.OrderSendState.ToString(), request.OrderID);
                await orderPoolRepAsync.AddSendState(id, request.OrderID, order.MallID);
            }
            #endregion

            await SaveOrderLife(order, request.OperatingID, request.OperatingName, request.OperatingMsg);

            return response;
        }

        #endregion

        /// <summary>
        /// 获取需要重新发送的赠品集合
        /// </summary>
        /// <param name="orderItemList">订单子相集合</param>
        /// <param name="sendScoreList">积分集合</param>
        /// <param name="sendLotteryList">抽奖机会集合</param>
        /// <param name="sendCouponList">卡券集合</param>
        /// <param name="sendState">发送状态</param>
        private void GetSendList(List<IncentiveOrderItem> orderItemList, List<SendScore> sendScoreList, List<SendLottery> sendLotteryList,
            List<SendCoupon> sendCouponList, Enum.SendStateType sendState = Enum.SendStateType.SendSuccess)
        {
            if (orderItemList == null)
            {
                return;
            }
            foreach (var item in orderItemList)
            {
                if (item.SendScore != null && !string.IsNullOrEmpty(item.SendScore.ScoreNumber) && item.SendScore.SendState == sendState)
                {
                    sendScoreList.Add(item.SendScore);
                }
                if (item.SendCouponList != null && item.SendCouponList.Any())
                {
                    sendCouponList.AddRange(item.SendCouponList.Where(x => x.SendState == sendState));
                }
                if (item.SendLotteryList != null && item.SendLotteryList.Any())
                {
                    sendLotteryList.AddRange(item.SendLotteryList.Where(x => x.SendState == sendState));
                }
            }
        }

        private ResponseModel CheckOrderBySend(IncentiveOrder order)
        {
            ResponseModel response = new ResponseModel();
            if (order == null)
            {
                response.Code = ServiceCode.ParamsError;
                response.Message = response.Code.Desc() + "[99]";
                return response;
            }
            if (order.OrderState != Enum.OrderStateType.Success)
            {
                response.Code = ServiceCode.ParamsError;
                response.Message = "抱歉，当前满赠参与记录不处于“参与成功”状态，无法领取该赠品";
                return response;
            }
            if (order.SendState == Enum.OrderSendStateType.SendSuccess)
            {
                response.Code = ServiceCode.ParamsError;
                response.Message = "抱歉，当前满赠赠品领取记录处于发送成功状态，无法再手动领取该赠品";
                return response;
            }
            if (order.ReturnOrderState != Enum.ReturnOrderStateType.None && order.ReturnOrderState != Enum.ReturnOrderStateType.ReturnFail)
            {
                response.Code = ServiceCode.ParamsError;
                response.Message = "抱歉，当前满赠参与处于“" + order.ReturnOrderState.Desc() + "”状态，无法领取该赠品";
                return response;
            }
            return response;
        }

        /// <summary>
        /// 保存订单生命周期记录
        /// </summary>
        /// <param name="order"></param>
        /// <param name="operatingID">操作人ID</param>
        /// <param name="operatingName">操作人姓名</param>
        /// <param name="operatingMsg">操作描述</param>
        private async Task SaveOrderLife(IncentiveOrder order, long operatingID, string operatingName, string operatingMsg)
        {
            OrderLifeCycle orderLifeModel = new OrderLifeCycle()
            {
                MallID = order.MallID,
                OrderID = order.ID,
                OrderNumber = order.OrderNumber,
                OrderOperationType = Enum.OrderOperationType.SendGift,
                OperatingID = operatingID,
                OperatingName = operatingName,
                OperatingMsg = operatingMsg,
                OperatingTime = DateTime.Now
            };
            await orderLifeCycleRepAsync.Insert(orderLifeModel);
        }

        #region { 满赠详情页-立即参与的要求验证（订单） }
        /// <summary>
        /// 满赠详情页-立即参与的要求验证（订单）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ConfirmCheckResponse> ConfirmCheck(ConfirmCheckParam request)
        {
            ConfirmCheckResponse response = new ConfirmCheckResponse();
            var nowTime = DateTime.Now;
            IncentiveBaseRule ibrModel = await ibrRepAsync.GetByID(request.MallID, request.IBRID);
            IncentiveAdvancedRule iarModel = ibrModel != null ? await iarRepAsync.GetByID(request.IBRID, request.IARID) : null;
            var biResponse = GetBaseInfoCheck(ibrModel, iarModel, nowTime);
            if (biResponse.Code != ServiceCode.Success)
            {
                response.Code = biResponse.Code;
                response.Message = biResponse.Message;
                return response;
            }
            #region  会员等级验证
            var mallCardRequest = new Mc.ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = request.MallID,
                ISRealBonus = true,
                UserID = request.UserID
            };
            var mallCardResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardRequest);
            var jctcResponse = JoinCardTypeCheck(ibrModel, iarModel, mallCardResponse);
            if (jctcResponse.Code != ServiceCode.Success)
            {
                response.Code = jctcResponse.Code;
                response.Message = jctcResponse.Message;
                return response;
            }
            #endregion
            response.Data = new ConfirmCheckModel();
            #region 如果需要扣减积分，则验证用户积分是否足够
            if (iarModel.IsSubtractScore)
            {
                if (mallCardResponse.Code != (int)ServiceCode.Success || mallCardResponse.Data == null)
                {
                    response.Code = (ServiceCode)mallCardResponse.Code;
                    response.Message = mallCardResponse.Message;
                    return response;
                }
                response.Data.UserBonus = mallCardResponse.Data.Bonus;
                //积分连参与一份都不够
                if (mallCardResponse.Data.Bonus < iarModel.SubtractScore)
                {
                    response.Code = ServiceCode.BonusNotEnough;
                    response.Message = response.Code.Desc();
                    return response;
                }
            }
            #endregion

            //剩余参与名额为0
            if (iarModel.StoreOverJoinCount <= 0)
            {
                response.Code = ServiceCode.StoreOverJoinCountNone;
                response.Message = response.Code.Desc();
                return response;
            }
            //参与次数上限验证
            var jclcResponse = await JoinCountLimitCheck(request.MallID, ibrModel, iarModel, request.UserID, nowTime);
            if (jclcResponse.Code != ServiceCode.Success)
            {
                response.Code = jclcResponse.Code;
                response.Message = jclcResponse.Message;
                return response;
            }
            return response;
        }
        #endregion

        #region { 获取选中的满赠的基础信息验证 }
        /// <summary>
        /// 获取选中的满赠的基础信息验证
        /// </summary>
        /// <param name="ibrModel">满赠基础规则实体</param>
        /// <param name="iarModel">满赠详细规则实体</param>
        /// <param name="nowTime">当前时间</param>
        /// <returns></returns>
        private ResponseModel GetBaseInfoCheck(IncentiveBaseRule ibrModel, IncentiveAdvancedRule iarModel, DateTime nowTime)
        {
            var response = new ResponseModel();
            ////获取当前满赠基础主体
            if (ibrModel == null)
            {
                response.SetParamError("[没有获取到满赠基础信息]");
                return response;
            }
            //当前满赠还未开始
            if (ibrModel.EnableBeginTime > nowTime)
            {
                response.SetCodeAndMessage(ServiceCode.IncentiveNotBegin);
                return response;
            }
            //当前满赠已结束
            if (ibrModel.EnableEndTime < nowTime)
            {
                response.SetCodeAndMessage(ServiceCode.IncentiveIsEnd);
                return response;
            }
            ////获取当前选择的满赠详细规则实体
            //iarModel = await iarRepAsync.GetByID(mid, ibrID, iarID);
            if (iarModel == null)
            {
                response.SetParamError("[没有获取到满赠规则详细信息]");
                return response;
            }

            return response;
        }
        #endregion

        #region { 会员等级限制验证 }
        /// <summary>
        /// 会员等级限制验证
        /// </summary>
        /// <param name="ibrModel">满赠基础规则实体</param>
        /// <param name="iarModel">满赠高级规则实体</param>
        /// <param name="mallCardResponse">会员卡返回实体</param>
        /// <returns></returns>
        private ResponseModel JoinCardTypeCheck(IncentiveBaseRule ibrModel, IncentiveAdvancedRule iarModel, Mc.ClientUser.Service.ContractModel.MallCardGetResponse mallCardResponse)
        {
            var response = new ResponseModel();
            if (iarModel.JoinCardTypeList == null || !iarModel.JoinCardTypeList.Any())  //无会员限制
            {
                return response;
            }
            if (mallCardResponse.Code != (int)ServiceCode.Success || mallCardResponse.Data == null)
            {
                response.Code = (ServiceCode)mallCardResponse.Code;
                response.Message = mallCardResponse.Message;
                return response;
            }
            //如果是全会员都可参与，则无需再验证会员等级
            if (iarModel.IsAllCardType)
            {
                return response;
            }
            //如果不是全会员参与，则需要验证当前会员等级，满足等级要求才行
            if (!mallCardResponse.Data.CardTypeID.HasValue)
            {
                response.SetCodeAndMessage(ServiceCode.MallCardTypeIDIsNull);
                return response;
            }
            var joinCard = iarModel.JoinCardTypeList.FirstOrDefault(x => x.ID == mallCardResponse.Data.CardTypeID);
            if (joinCard == null)
            {
                response.SetCodeAndMessage(ServiceCode.MallCardTypeNotMeet);
                return response;
            }
            return response;
        }
        #endregion

        #region { 用户参与次数限制验证 }
        /// <summary>
        /// 用户参与次数限制验证
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="ibrModel">满赠基础规则实体</param>
        /// <param name="iarModel">满赠详细规则实体</param>
        /// <param name="uid">UserID</param>
        /// <param name="nowTime">当前时间</param>
        /// <returns>bool：</returns>
        private async Task<Mc.Incentive.Service.ContractModel.DTO.V1.ResponseModel<bool>> JoinCountLimitCheck(long mallID, IncentiveBaseRule ibrModel, IncentiveAdvancedRule iarModel, long uid, DateTime nowTime)
        {
            var response = new Mc.Incentive.Service.ContractModel.DTO.V1.ResponseModel<bool>();

            //无参与次数限制时，无需判断参与次数
            if (iarModel.JoinCountLimit == Enum.JoinCountLimitType.Infinite || iarModel.JoinCountLimit == Enum.JoinCountLimitType.None)
            {
                return response;
            }

            var sumCount = 0;
            var rCode = ServiceCode.Success;
            var groupID = ibrModel.IsGroup() ? ibrModel.GroupID : 0;
            var mid = ibrModel.IsGroup() ? 0 : mallID;
            switch (iarModel.JoinCountLimit)
            {
                case Enum.JoinCountLimitType.Everyday:  //每日参与次数限制
                    rCode = ServiceCode.JoinLimitCountZeroError;
                    var nowTime_Start = Convert.ToDateTime(nowTime.ToString("yyyy-MM-dd 00:00:00"));
                    var nowTime_End = Convert.ToDateTime(nowTime.ToString("yyyy-MM-dd 23:59:59"));
                    sumCount = await orderRepAsync.GetSTCountByIATimeRange(groupID, mid, uid, ibrModel.ID, iarModel.ID, nowTime_Start, nowTime_End);
                    break;
                case Enum.JoinCountLimitType.Activity:  //活动期间参与次数限制
                    rCode = ServiceCode.JoinLimitCountZeroError;
                    sumCount = await orderRepAsync.GetSTCountByIATimeRange(groupID, mid, uid, ibrModel.ID, iarModel.ID, ibrModel.EnableBeginTime, ibrModel.EnableEndTime);
                    break;
            }
            if (sumCount >= iarModel.JoinLimitCount)
            {
                //用户额外参与机会验证
                if (ibrModel.IsExtraChance)
                {
                    //需要使用用户额外参与机会
                    response.Data = true;

                    var extraChanceUseCheck = await UseCheckAsync(groupID, mid, uid, ibrModel.ID, iarModel.ID);
                    if (!extraChanceUseCheck)
                    {
                        response.Code = rCode;
                    }
                }
                else
                {
                    response.Code = rCode;
                }

            }
            response.Message = response.Code.Desc();
            return response;
        }
        #endregion

        #region { 在指定满赠子规则中验证是否可使用额外参与机会 }
        /// <summary>
        /// 在指定满赠子规则中验证是否可使用额外参与机会
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="ibrID">满赠基础规则ID</param>
        /// <param name="iarID">满赠高级规则ID</param>
        /// <returns></returns>
        private async Task<bool> UseCheckAsync(long groupID, long mallID, long userID, long ibrID, long iarID)
        {
            var storeOverCount = await GetExtraChanceCountByIARIDAsync(groupID, mallID, userID, ibrID, iarID);

            return storeOverCount > 0;
        }
        #endregion

        #region { 获取用户在指定满赠子规则中可以使用的额外参与总机会数量 }
        /// <summary>
        /// 获取用户在指定满赠子规则中可以使用的额外参与总机会数量
        /// </summary>
        /// <param name="groupID">集团ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="ibrID">满赠基础规则ID</param>
        /// <param name="iarID">满赠高级规则ID</param>
        /// <returns></returns>
        private async Task<int> GetExtraChanceCountByIARIDAsync(long groupID, long mallID, long userID, long ibrID, long iarID)
        {
            //当用户未登录时，不获取额外参与机会总数量
            if (userID <= 0) { return 0; }

            List<ExtraChanceInfo> eciList = await _extraChanceInfoRepoAsync.GetListByIARCanUse(groupID, mallID, userID, ibrID, iarID);
            if (eciList == null || eciList.Count == 0)
            {
                return 0;
            }
            return eciList.Sum(x => x.StoreOverJoinLimitCount);
        }
        #endregion

        #region { 满赠详细规则信息（包括具体奖品信息） }
        /// <summary>
        /// 满赠详细规则信息（包括具体奖品信息）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetIARInfoByIDResponse> GetIARInfoByID(GetIARInfoByIDParam request)
        {
            GetIARInfoByIDResponse response = new GetIARInfoByIDResponse();
            if (request.IARID <= 0 || request.IBRID <= 0 || request.MallID <= 0)
            {
                response.SetParamError("99");
                return response;
            }
            var nowTime = DateTime.Now;
            //获取基础信息并验证
            IncentiveBaseRule ibrModel = await ibrRepAsync.GetByID(request.MallID, request.IBRID); ;
            IncentiveAdvancedRule iarModel = ibrModel != null ? await iarRepAsync.GetByID(request.IBRID, request.IARID) : null;
            var biResponse = GetBaseInfoCheck(ibrModel, iarModel, nowTime);
            if (biResponse.Code != ServiceCode.Success)
            {
                response.Code = biResponse.Code;
                response.Message = biResponse.Message;
                return response;
            }
            response.Data = ModelConverter.ConvertObject<IncentiveAdvancedRule, GetIARInfoByIDModel>(iarModel);

            #region 满赠高级规则部分字段特殊处理
            if (iarModel.JoinActivityTicket == Enum.JoinActivityTicket.Ticket_CurrentDay)
            {
                response.Data.JoinActivityTicketDes = "仅限当日消费";
            }
            #endregion

            #region 满赠基础规则设置赋值
            response.Data.IsActivityHeapConsume = ibrModel.IsActivityHeapConsume;
            response.Data.IsEverydayHeapConsume = ibrModel.IsEverydayHeapConsume;
            response.Data.IsSingleConsume = ibrModel.IsSingleConsume;
            response.Data.WeekList = ibrModel.WeekList;
            response.Data.IsSetDPTList = ibrModel.IsSetDPTList;
            response.Data.DPTList = ibrModel.DPTList.Select(ModelConverter.ConvertObject<DailyPartTime, DailyPartTimeEntity>).ToList();
            response.Data.IsConsumeQuota = ibrModel.IsConsumeQuota;
            response.Data.IsConsumeMoney = ibrModel.IsConsumeMoney;
            response.Data.IsConsumeScore = ibrModel.IsConsumeScore;
            response.Data.IsConsumeNumber = ibrModel.IsConsumeNumber;
            response.Data.IsExtraChance = ibrModel.IsExtraChance;
            response.Data.ExtraChanceExplain = ibrModel.ExtraChanceExplain;
            #endregion
            #region 星期和每日使用时段赋值
            response.Data.WeekDesc = CommonBusiness.GetWeekString(response.Data.WeekList);
            if (response.Data.IsSetDPTList)
            {
                response.Data.DPTDesc = CommonBusiness.GetDPTString(ibrModel.DPTList);
            }
            #endregion
            #region 会员卡等级限制的中文描述
            //有会员卡等级限制
            if (response.Data.JoinCardTypeList != null && response.Data.JoinCardTypeList.Any())
            {
                if (response.Data.IsAllCardType)
                {
                    response.Data.JoinCardTypeDesc = "全部会员均可参与";
                }
                else
                {
                    var joinCardNameList = response.Data.JoinCardTypeList.Select(x => x.Name);
                    response.Data.JoinCardTypeDesc = "仅限" + string.Join("、", joinCardNameList);
                }
            }
            #endregion
            #region 额外用户参与机会最多次数
            if (ibrModel.IsExtraChance)
            {
                response.Data.StoreOverExtraChanceCount = await GetExtraChanceCountByIARIDAsync(ibrModel.GroupID, request.MallID, request.UserID, request.IBRID, request.IARID);
            }
            #endregion

            return response;
        }
        #endregion

        #region { 满赠领取页的小票列表 }
        /// <summary>
        /// 满赠领取页的小票列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetCBHByPageResponse> GetCBHByPage(GetCBHByPageParam request)
        {
            GetCBHByPageResponse response = new GetCBHByPageResponse();
            if (request.MallID <= 0 || request.UserID <= 0 || request.IBRID <= 0)
            {
                response.SetParamError();
                return response;
            }
            //获取当前满赠基础主体
            var ibrModel = await ibrRepAsync.GetByID(request.MallID, request.IBRID);
            if (ibrModel == null)
            {
                response.SetParamError();
                return response;
            }
            //获取当前满赠详细规则主体
            var iarModel = await iarRepAsync.GetByID(request.IBRID, request.IARID);
            if (iarModel == null)
            {
                response.SetParamError();
                return response;
            }
            var cbhListRequest = new GetCBHListParam()
            {
                IBRModel = ModelConverter.ConvertObject<IncentiveBaseRule, IncentiveBaseRuleEntity>(ibrModel),
                IARModel = ModelConverter.ConvertObject<IncentiveAdvancedRule, IncentiveAdvancedRuleEntity>(iarModel),
                //allID = request.MallID,
                MallIDList = ibrModel.JoinMallList.Select(x => x.ID).ToList(),
                UserID = request.UserID
            };
            var cbhList_Full = await IncentiveInfoService.Instance.GetCBHList(cbhListRequest);
            if (cbhList_Full == null || !cbhList_Full.Any())
            {
                return response;
            }
            #region 做分页处理
            //可用的放在最前面
            cbhList_Full = cbhList_Full.OrderBy(x => x.CBHState).ThenByDescending(x => x.TradeTime).ToList();
            var cbhList_Page = cbhList_Full.Skip((request.PageIndex - 1) * request.PageSize).Take(request.PageSize);
            response.Data = cbhList_Page.Select(x => ModelConverter.ConvertObject<GetCBHListModel, GetCBHByPageModel>(x)).ToList();
            foreach (var item in response.Data)
            {
                item.CBHStateDesc = EnumToDescBusiness.CBHStateToDesc(item.CBHState);
                item.DayString = item.TradeTime.ToString("yyyyMMdd");
            }
            #endregion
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
            SubmitOrderResponse response = new SubmitOrderResponse();
            #region 1.入参基础验证
            if (request.MallID <= 0 || request.UserID <= 0 || request.IBRID <= 0 || request.IARID <= 0)
            {
                response.SetParamError();
                return response;
            }
            if(request.SendIARCount > 999)
            {
                response.SetParamError("：最对只能一次领取 999 份");
                return response;
            }
            #endregion

            var nowTime = DateTime.Now;

            #region 2.基础信息验证
            //获取基础信息并验证
            IncentiveBaseRule ibrModel = await ibrRepAsync.GetByID(request.MallID, request.IBRID);
            IncentiveAdvancedRule iarModel = ibrModel != null ? await iarRepAsync.GetByID(request.IBRID, request.IARID) : null;
            var biResponse = GetBaseInfoCheck(ibrModel, iarModel, nowTime);
            if (biResponse.Code != ServiceCode.Success)
            {
                response.Code = biResponse.Code;
                response.Message = biResponse.Message;
                return response;
            }

            //选择的领取数量不能小于等于0
            if (request.SendIARCount <= 0)
            {
                response.Code = ServiceCode.SendIARCountLteZero;
                response.Message = response.Code.Desc();
                return response;
            }

            //至少需要选择一张小票
            if (request.SmallTicketIDList == null || !request.SmallTicketIDList.Any())
            {
                response.Code = ServiceCode.AtLeastOneSMT;
                response.Message = response.Code.Desc();
                return response;
            }

            //剩余参与名额为0
            if (iarModel.StoreOverJoinCount <= 0)
            {
                response.Code = ServiceCode.StoreOverJoinCountNone;
                response.Message = response.Code.Desc();
                return response;
            }
            #endregion

            response.Data = new SubmitOrderModel() { StoreOverJoinCount = iarModel.StoreOverJoinCount };

            #region 3.获取用户信息
            var userRequest = new Mc.ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UserID
            };
            var userResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(userRequest);
            if (userResponse.Code != (int)ServiceCode.Success)
            {
                response.Code = (ServiceCode)userResponse.Code;
                response.Message = userResponse.Message;
                return response;
            }
            #endregion

            #region 4.获取用户的会员基本信息
            var cardNo = string.Empty;
            var mobile = string.Empty;
            var mallCardRequest = new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = request.MallID,
                //ISRealBonus = true,   //积分在进入“立即参与”页时获取并check
                UserID = request.UserID
            };
            var mallCardResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardRequest);
            if (mallCardResponse.Code == (int)ServiceCode.Success && mallCardResponse.Data != null)
            {
                cardNo = mallCardResponse.Data.CardNo;
                mobile = mallCardResponse.Data.Mobile;
            }
            #endregion

            #region 5.相关参与条件及次数、数量，小票可用性等验证
            //会员限制
            var jctResponse = JoinCardTypeCheck(ibrModel, iarModel, mallCardResponse);
            if (jctResponse.Code != ServiceCode.Success)
            {
                response.Code = jctResponse.Code;
                response.Message = jctResponse.Message;
                return response;
            }

            #region 每次领取数量限制
            //每人每次只可领取一份时，不能一次领取多份
            if (iarModel.ReceiveLimit == Enum.ReceiveLimitType.PerPersonPerTimeOne && request.SendIARCount > 1)
            {
                response.SetCodeAndMessage(ServiceCode.PerPersonPerTimeOneError);
                return response;
            }
            //设置了每人每次领取数量限制时，一次领取的分数不能超过此限制
            else if (iarModel.ReceiveLimit == Enum.ReceiveLimitType.PerPersonPerTimeQuantity && request.SendIARCount > iarModel.ReceiveLimitCount)
            {
                response.SetCodeAndMessage(ServiceCode.PerPersonPerTimeOneError);
                return response;
            }
            #endregion

            #region 用户参与次数限制

            var jclResponse = await JoinCountLimitCheck(request.MallID, ibrModel, iarModel, request.UserID, nowTime);
            if (jclResponse.Code != ServiceCode.Success)
            {
                response.Code = jclResponse.Code;
                response.Message = jclResponse.Message;
                return response;
            }
            #endregion

            #region 用户选择的消费小票信息获取和可用性验证
            List<GetCBHListModel> cbhList = new List<GetCBHListModel>();
            response = await SubmitOrder_STCheck(ibrModel, iarModel, cbhList, request, response);
            if (response.Code != ServiceCode.Success)
            {
                return response;
            }
            #endregion

            #region 满赠额度验证
            //根据用户选择的小票获取其最多可领取数量
            var maxCount = GetMaxCount(ibrModel, iarModel, cbhList);
            if (request.SendIARCount > maxCount)
            {
                response.SetCodeAndMessage(ServiceCode.GtMaxCount);
                return response;
            }
            #endregion

            #region  剩余参与名额校验
            if ((iarModel.StoreOverJoinCount - request.SendIARCount) < 0)
            {
                response.SetCodeAndMessage(ServiceCode.StoreOverJoinCountLack);
                return response;
            }
            #endregion

            #endregion

            #region 6.并发锁，确保用户只有一笔订单在提交
            bool lockResult = await LockRepAsync.LockeTake(request.UserID, LockType.SubmitOrder);
            if (!lockResult)
            {
                response.Code = ServiceCode.SendFail;
                response.Message = "您手速太快啦，请稍后再试吧！";
                return response;
            }
            #endregion

            #region 7.当前订单使用的小票添加标志位（与“退货退积分联动”）
            /*
             * “退货退积分”时，会根据此标志位来判断是否需要调用退满赠接口
             */
            var updateCBHRequest = new ClientUser.Service.ContractModel.UpdateConBonusRequest()
            {
                IDList = cbhList.Select(x => x.ID).ToList()
            };
            var updateCBHResponse = await ClientUser.Service.Client.APIClient.GetInstance.UpdateConBonusAsync(updateCBHRequest);
            //没有成功、或没有返回值、或返回值中有至少一张小票的消费记录状态不处于“未退款”的状态，则认定是失败
            if (updateCBHResponse.Code != (int)ServiceCode.Success
                || updateCBHResponse.Data == null
                || !updateCBHResponse.Data.Any()
                || updateCBHResponse.Data.FirstOrDefault(x => x.ConsRefundTypeEnum != ClientUser.Code.ConsRefundTypeEnum.UnRefund) != null)
            {
                response.Code = ServiceCode.PartSmallTicketIsUse;
                response.Message = response.Code.Desc() + "[抱歉，当前选中的小票中有部分已使用或不满足条件，无法参加此满赠[02]]";
                return response;
            }
            #endregion

            #region 8.创建订单
            //获取订单实体
            IncentiveOrder order = await GetOrderEntity(nowTime, ibrModel, iarModel, request, cbhList, cardNo, mobile, userResponse.Data);
            //获取订单明细实体集合
            List<IncentiveOrderItem> itemList = GetOrderItemEntityList(request.MallID, iarModel, order.SendIARCount, order.OrderNumber);
            #endregion

            await OrderLogService.GetInstance.AddLog(request.MallID, order.OrderNumber, "已创建完订单实体（还未写入数据库中）");

            //扣库存结果
            var deductStoreOK = false;
            //订单生成结果
            var orderCreateOK = false;
            try
            {
                #region 9.扣库存
                deductStoreOK = await iarRepAsync.DeductStoreCount(iarModel.ID, request.SendIARCount);
                if (!deductStoreOK)
                {
                    response.SetCodeAndMessage(ServiceCode.DeductStoreFail);
                    return response;
                }
                #endregion

                await OrderLogService.GetInstance.AddLog(request.MallID, order.OrderNumber, "库存扣除成功");

                #region 10.扣积分处理
                //注：当需要扣除积分时，订单状态为等待系统处理（后台服务去扣除积分），不需要扣除积分时，订单可直接成功
                order.OrderState = iarModel.IsSubtractScore ? Enum.OrderStateType.ProcessWait : Enum.OrderStateType.Success;
                #endregion

                #region 11.订单写入数据库
                var orderInsertResponse = await OrderInsert(order, itemList);
                orderCreateOK = orderInsertResponse.Code == ServiceCode.Success;
                if (!orderCreateOK)
                {
                    response.Code = orderInsertResponse.Code;
                    response.Message = orderInsertResponse.Message;
                    return response;
                }
                #endregion

                await OrderLogService.GetInstance.AddLog(request.MallID, order.OrderNumber, "订单写入数据库成功");

                #region 12.使用用户额外参与机会
                if (jclResponse.Data)
                {
                    //注：因为同用户提交订单有并发锁，所以过了额外机会检查，此处肯定可以使用
                    var groupID = ibrModel.IsGroup() ? ibrModel.GroupID : 0;
                    var mallName = ibrModel.JoinMallList.FirstOrDefault(x => x.ID == request.MallID)?.Name;
                    await ExtraChanceService.GetInstance.Use(groupID, request.MallID, request.UserID, order.ID, ibrModel.ID, ibrModel.Name, iarModel.ID, iarModel.Name, mallName);
                }
                #endregion

                #region  13.记录下单的生命周期
                await AddOrderLifeCycle(order);
                #endregion

                response.Data.OrderID = order.ID;
            }
            catch (Exception ex)
            {
                await OrderLogService.GetInstance.AddLog(request.MallID, order.OrderNumber, string.Format("扣库存/订单写入数据库 出错，错误信息：{0}", ex.ToString()));
                response.SetCodeAndMessage(ServiceCode.Error);
                return response;
            }
            finally
            {
                #region 14.订单回滚
                await CallbackOrder(deductStoreOK, orderCreateOK, ibrModel.ID, iarModel.ID, request.MallID, request.SendIARCount, nowTime, order.OrderNumber);
                #endregion
            }
            #region 15.订单创建成功且下单成功时，调整对应统计的数量、以及增加相关后续任务
            await OrderSuccessFollowUp(order, orderCreateOK, nowTime, response);
            #endregion

            await OrderLogService.GetInstance.AddLog(request.MallID, order.OrderNumber, "订单流程完成");

            //解除并发锁
            await LockRepAsync.LockRelease(request.UserID, LockType.SubmitOrder);

            return response;
        }


        #region { 满赠提交订单-用户选择的小票信息获取和可用性验证 }
        /// <summary>
        /// 满赠提交订单-用户选择的小票信息获取和可用性验证
        /// </summary>
        /// <param name="ibrModel"></param>
        /// <param name="iarModel"></param>
        /// <param name="cbhList"></param>
        /// <param name="request"></param>
        /// <param name="response"></param>
        /// <returns></returns>
        private async Task<SubmitOrderResponse> SubmitOrder_STCheck(IncentiveBaseRule ibrModel, IncentiveAdvancedRule iarModel, List<GetCBHListModel> cbhList
            , SubmitOrderParam request, SubmitOrderResponse response)
        {
            //获取用户选择的消费小票记录集合
            List<ConsBonusHistoryEntity> smallTicketList = null;

            var GetConsumeBonusModelRequest = new ClientUser.Service.ContractModel.GetConsumeBonusModelRequest()
            {
                IDList = request.SmallTicketIDList
            };

            var cbhList_Client = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeBonusListAsync(GetConsumeBonusModelRequest);
            if (cbhList_Client.Code == (int)ServiceCode.Success && cbhList_Client.Data != null)
            {
                var cbhList_Model = cbhList_Client.Data.ConsBonusDetailList.Where(x => x.RealAmount > 0);
                smallTicketList = cbhList_Model.Select(x => ModelConverter.ConvertObject<ClientUser.Service.ContractModel.ConsumeBonusDetail, ConsBonusHistoryEntity>(x)).ToList();
            }

            if (smallTicketList == null || !smallTicketList.Any())
            {
                response.Code = ServiceCode.ParamsError;
                response.Message = "当前有小票正在进行退货，该小票无法参与活动，请重新选择！";
                return response;
            }
            // 增加MallName
            foreach (var item in smallTicketList)
            {
                var mallInfo = ibrModel?.JoinMallList?.FirstOrDefault(x => x.ID == item.MallID);
                if (mallInfo != null && string.IsNullOrWhiteSpace(item.MallName))
                {
                    item.MallName = mallInfo.Name;
                }
            }

            #region 1. 如果满赠基础规则是单笔消费，则用户不能一次选择多笔
            if (ibrModel.IsSingleConsume && smallTicketList.Count > 1)
            {
                response.Code = ServiceCode.IncentiveRuleOnlyOneST;
                response.Message = response.Code.Desc();
                return response;
            }
            #endregion

            #region 2. 如果满赠基础规则是每日累计消费，则用户不能一次选择不同天数的小票
            if (ibrModel.IsEverydayHeapConsume)
            {
                var smtDic_EveryDay = smallTicketList.GroupBy(x => x.TradeTime.Value.Date).ToDictionary(x => x.Key);
                if (smtDic_EveryDay.Keys.Count > 1)
                {
                    response.Code = ServiceCode.IncentiveRuleOnlyDailyST;
                    response.Message = response.Code.Desc();
                    return response;
                }
            }
            #endregion

            #region 3. 如果设置了上限，则选择的小票不能超限
            var consumeMaxCheckResponse = SubmitOrder_ConsumeMaxCheck(ibrModel, iarModel, smallTicketList);
            if (consumeMaxCheckResponse.Code != ServiceCode.Success)
            {
                response.Code = consumeMaxCheckResponse.Code;
                response.Message = consumeMaxCheckResponse.Message;
                return response;
            }
            #endregion

            #region 验证所有的消费小票是否可用
            var cbhListRequest = new GetCBHListParam()
            {
                ConsBonusHistoryList = smallTicketList,
                IBRModel = ModelConverter.ConvertObject<IncentiveBaseRule, IncentiveBaseRuleEntity>(ibrModel),
                IARModel = ModelConverter.ConvertObject<IncentiveAdvancedRule, IncentiveAdvancedRuleEntity>(iarModel),
                //MallID = request.MallID,
                MallIDList = ibrModel.JoinMallList.Select(x => x.ID).ToList(),
                UserID = request.UserID
            };
            var cbhList_Full = await IncentiveInfoService.Instance.GetCBHList(cbhListRequest);
            if (cbhList_Full == null || !cbhList_Full.Any())
            {
                response.Code = ServiceCode.ParamsError;
                response.Message = response.Code.Desc() + "[没有找到当前选择的相关小票信息]";
                return response;
            }
            //获取所有可用小票
            var cbhList_B = cbhList_Full.Where(x => x.CBHState == 1);
            if (cbhList_B == null || !cbhList_B.Any())
            {
                response.Code = ServiceCode.ParamsError;
                response.Message = "抱歉，当前选择的所有小票都不能参加此满赠（不满足或已参加）";
                return response;
            }
            cbhList.AddRange(cbhList_B);
            //比较实际过滤之后的小票数量和用户在页面选择的小票数量是否一致
            if (request.SmallTicketIDList.Count() != cbhList.Count())
            {
                response.Code = ServiceCode.PartSmallTicketIsUse;
                response.Message = "[抱歉，当前选中的小票中有部分已参与或不满足条件，无法参加此满赠[01]]";
                return response;
            }
            #endregion

            return response;
        }

        #region 满赠提交订单-用户选择的小票信息获取和可用性验证 - 满赠要求上限验证
        /// <summary>
        /// 满赠提交订单-用户选择的小票信息获取和可用性验证 - 满赠要求上限验证
        /// </summary>
        /// <param name="ibrModel">满赠基础规则实体</param>
        /// <param name="iarModel">满赠高级规则实体</param>
        /// <param name="smallTicketList">用户选择的小票集合</param>
        /// <returns></returns>
        private ResponseModel SubmitOrder_ConsumeMaxCheck(IncentiveBaseRule ibrModel, IncentiveAdvancedRule iarModel
            , List<ConsBonusHistoryEntity> smallTicketList)
        {
            ResponseModel response = new ResponseModel();

            #region 按消费额度
            if (ibrModel.IsConsumeQuota)
            {
                //勾选了 消费金额，且设置了上限
                if (ibrModel.IsConsumeMoney && iarModel.ConsumeMoneyMax > 0)
                {
                    if (smallTicketList.Sum(x => x.RealAmount) > iarModel.ConsumeMoneyMax)
                    {
                        response.Code = ServiceCode.ParamsError;
                        response.Message = string.Format("抱歉，您选择的小票超出了消费金额上限（上限：{0}元）", iarModel.ConsumeMoneyMax);
                        return response;
                    }
                }
                //勾选了 消费积分，且设置了上限
                if (ibrModel.IsConsumeScore && iarModel.ConsumeScoreMax > 0)
                {
                    if (smallTicketList.Sum(x => x.RealBonus) > iarModel.ConsumeScoreMax)
                    {
                        response.Code = ServiceCode.ParamsError;
                        response.Message = string.Format("抱歉，您选择的小票超出了消费积分上限（上限：{0}积分）", iarModel.ConsumeScoreMax);
                        return response;
                    }
                }
            }
            #endregion

            #region 按消费笔数
            if (ibrModel.IsConsumeNumber)
            {
                //勾选了 消费笔数，且设置了上限
                if (iarModel.ConsumeNumberMax > 0 && smallTicketList.Count > iarModel.ConsumeNumberMax)
                {
                    response.Code = ServiceCode.ParamsError;
                    response.Message = string.Format("抱歉，您选择的小票超出了消费笔数上限（上限：{0}笔）", iarModel.ConsumeNumberMax);
                    return response;
                }
            }
            #endregion

            return response;
        }
        #endregion

        #endregion

        #region { 根据用户当前选择的小票，获取其最多可以领取的满赠数量 }
        /// <summary>
        /// 根据用户当前选择的小票，获取其最多可以领取的满赠数量
        /// </summary>
        /// <param name="ibrModel">满赠基础信息实体</param>
        /// <param name="iarModel">满赠详细规则信息实体</param>
        /// <param name="cbhList">用户选择的小票消费记录列表</param>
        /// <returns></returns>
        private int GetMaxCount(IncentiveBaseRule ibrModel, IncentiveAdvancedRule iarModel, IEnumerable<GetCBHListModel> cbhList)
        {
            int maxCount = 0;

            var sumAmount = cbhList.Sum(x => x.RealAmount);
            var sumBonus = cbhList.Sum(x => x.RealBonus);
            var sumCount = cbhList.Count();
            /*
             *注：最多领取数量的计算规则描述如下： 
             * 1. 如果既按消费额度又按消费笔数，则最多可领取数量为两者与用户选择的相关数量比值的最小值（金额除以用户金额，笔数除以用户笔数，取最小倍数）
             * 2. 如果只有消费额度或只有消费笔数，则分别按照其自己的数值计算最多可领取数量
             */
            //按消费额度
            if (ibrModel.IsConsumeQuota)
            {
                //按消费金额
                if (ibrModel.IsConsumeMoney)
                {
                    //舍去小数的整数
                    maxCount = int.Parse(Math.Round((sumAmount / iarModel.ConsumeMoney) - 0.5, MidpointRounding.AwayFromZero).ToString());
                }
                //按消费积分
                if (ibrModel.IsConsumeScore)
                {
                    //舍去小数的整数
                    maxCount = int.Parse(Math.Round((sumBonus / iarModel.ConsumeScore) - 0.5, MidpointRounding.AwayFromZero).ToString());
                }
            }
            //按消费笔数
            if (ibrModel.IsConsumeNumber)
            {
                var count = int.Parse(Math.Round((sumCount / iarModel.ConsumeNumber) - 0.5, MidpointRounding.AwayFromZero).ToString());
                if (!ibrModel.IsConsumeQuota)
                {
                    maxCount = count;
                }
                else
                {
                    if (count < maxCount)
                    {
                        maxCount = count;
                    }
                }
            }
            return maxCount;
        }
        #endregion

        #region { 提交订单接口 - 组装订单实体 }
        /// <summary>
        /// 提交订单接口 - 组装订单实体
        /// </summary>
        /// <param name="nowTime">当前时间</param>
        /// <param name="ibrModel">满赠基础规则实体</param>
        /// <param name="iarModel">满赠高级规则实体</param>
        /// <param name="request">提交订单接口入参</param>
        /// <param name="cbhList">选择使用的小票集合</param>
        /// <param name="cardNo">用户会员卡号</param>
        /// <param name="mobile">用户手机号</param>
        /// <param name="userInfo">用户基本信息Model</param>
        /// <returns></returns>
        private async Task<IncentiveOrder> GetOrderEntity(DateTime nowTime, IncentiveBaseRule ibrModel, IncentiveAdvancedRule iarModel
            , SubmitOrderParam request, List<GetCBHListModel> cbhList, string cardNo, string mobile, ClientUser.Service.ContractModel.UserCModel userInfo)
        {
            IncentiveOrder order = new IncentiveOrder()
            {
                CreateTime = nowTime,
                UpdateTime = nowTime,
                IARID = iarModel.ID,
                IARName = iarModel.Name,
                IBRID = ibrModel.ID,
                MallID = request.MallID,
                MallName = ibrModel.JoinMallList?.FirstOrDefault(x => x.ID == request.MallID)?.Name ?? string.Empty,
                GroupID = ibrModel.GroupID,
                CardNo = cardNo,
                Mobile = mobile,
                ReturnOrderState = Enum.ReturnOrderStateType.None,
                SendState = Enum.OrderSendStateType.SendLater,
                UserID = request.UserID,
                SendIARCount = request.SendIARCount,
                NickName = userInfo.NickName,
                UserName = userInfo.UserName,
                IsSubtractScore = iarModel.IsSubtractScore,
                SubtractScore = iarModel.SubtractScore,
                OrderState = Enum.OrderStateType.ProcessWait, //订单默认状态为等待系统处理
                SmallTicketList = new List<SmallTicket>(),
                State = Enum.StateType.Normal,
                DataSource = request.DataSource,
                LevelType = ibrModel.LevelType,
            };
            order.OrderNumber = await AutoIncrementedService.GetInstance.GetOrderNumber(request.MallID);

            #region 组装消费小票使用记录
            foreach (var cbh in cbhList)
            {
                // 增加MallName
                var mallInfo = ibrModel?.JoinMallList?.FirstOrDefault(x => x.ID == cbh.MallID);
                if (mallInfo != null && string.IsNullOrWhiteSpace(cbh.MallName))
                {
                    cbh.MallName = mallInfo.Name;
                }
                order.SmallTicketList.Add(new SmallTicket()
                {
                    InnerID = cbh.ID,
                    InnerSerialID = cbh.TradeID,
                    OuterSerialID = cbh.TradeSerialNo,
                    CommercialTypeID = cbh.CommercialTypeID,
                    CommercialTypeName = cbh.CommercialTypeName,
                    ShopID = cbh.ShopID,
                    ShopName = cbh.ShopName,
                    Money = cbh.RealAmount,
                    Bonus = cbh.RealBonus,
                    TradeTime = cbh.TradeTime,
                    MallID = cbh.MallID,
                    MallName = cbh.MallName
                });
            }
            #endregion

            return order;
        }
        #endregion

        #region { 提交订单 - 组装订单明细实体 }
        /// <summary>
        /// 提交订单 - 组装订单明细实体
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="iarModel">满赠高级规则实体</param>
        /// <param name="sendIARCount">发放赠品的份数</param>
        /// <param name="orderNumber">订单编号</param>
        /// <returns></returns>
        private List<IncentiveOrderItem> GetOrderItemEntityList(long mallID, IncentiveAdvancedRule iarModel, int sendIARCount, string orderNumber)
        {
            //注：领取一份是一个订单子项
            List<IncentiveOrderItem> itemList = new List<IncentiveOrderItem>();
            for (int sendI = 0; sendI < sendIARCount; sendI++)
            {
                //订单子项
                IncentiveOrderItem item = new IncentiveOrderItem();
                item.MallID = mallID;
                itemList.Add(item);

                #region 赠券
                if (iarModel.IsSendCoupon)
                {
                    if (item.SendCouponList == null)
                    {
                        item.SendCouponList = new List<SendCoupon>();
                    }
                    foreach (var sendCoupon in iarModel.JoinCouponList)
                    {
                        for (int i = 0; i < sendCoupon.SendCount; i++)
                        {
                            //注：每一份券里面的每一张券都是订单中的一条SendCoupon数据
                            item.SendCouponList.Add(new SendCoupon()
                            {
                                ID = Mc.Util.GUDIHelper.GetBy32(),
                                CVRID = sendCoupon.CVRID,
                                CVRName = sendCoupon.Name,
                                PICMID = sendCoupon.PICMID,
                                Type = sendCoupon.Type,
                                SendState = Enum.SendStateType.SendWait
                            });
                        }
                    }
                }
                #endregion

                #region 赠抽奖机会
                if (iarModel.IsSendLottery)
                {
                    if (item.SendLotteryList == null)
                    {
                        item.SendLotteryList = new List<SendLottery>();
                    }
                    foreach (var sendLottery in iarModel.JoinLotteryList)
                    {
                        item.SendLotteryList.Add(new SendLottery()
                        {
                            ID = Mc.Util.GUDIHelper.GetBy32(),
                            BIID = sendLottery.BIID,
                            BIName = sendLottery.Name,
                            LotteryType = sendLottery.LotteryType,
                            Version = sendLottery.Version,
                            LotteryUrl = sendLottery.LotteryUrl,
                            SendCount = sendLottery.SendCount,
                            SendState = Enum.SendStateType.SendWait
                        });
                    }
                }
                #endregion

                #region 赠积分
                if (iarModel.IsSendScore)
                {
                    item.SendScore = new SendScore()
                    {
                        ScoreNumber = string.Format("{0}_{1}", orderNumber, sendI + 1),
                        Score = iarModel.SendScore,
                        SendState = Enum.SendStateType.SendWait
                    };
                }
                #endregion
            }

            return itemList;
        }
        #endregion

        #region { 提交订单 - 将订单相关数据写入数据库中 }
        /// <summary>
        /// 提交订单 - 将订单相关数据写入数据库中
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <param name="itemList">订单子项实体集合</param>
        /// <returns></returns>
        private async Task<ResponseModel> OrderInsert(IncentiveOrder order, List<IncentiveOrderItem> itemList)
        {
            var response = new ResponseModel();

            //订单生成结果
            var orderCreateOK = false;
            //订单主表写入数据库
            order.State = Enum.StateType.Deleted;   //先添加一条删除的，等子订单添加成功后再修改为正常
            orderCreateOK = await orderRepAsync.Insert(order);
            if (!orderCreateOK)
            {
                response.Code = ServiceCode.InsertOrderFail;
                response.Message = response.Code.Desc();
                return response;
            }
            //订单子项写入数据库
            foreach (var item in itemList)
            {
                item.OrderID = order.ID;
                item.OrderNumber = order.OrderNumber;
            }
            orderCreateOK = await orderItemRepAsync.InsertMany(itemList);
            if (!orderCreateOK)
            {
                response.Code = ServiceCode.InsertOrderFail;
                response.Message = response.Code.Desc();
                return response;
            }
            //订单主表状态从删除变更为正常
            orderCreateOK = await orderRepAsync.UpdateState(order.ID);
            if (!orderCreateOK)
            {
                response.Code = ServiceCode.InsertOrderFail;
                response.Message = response.Code.Desc();
                return response;
            }

            return response;
        }
        #endregion

        #region { 提交订单 - 记录订单生命周期 }
        /// <summary>
        /// 提交订单 - 记录订单生命周期
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <returns></returns>
        private async Task AddOrderLifeCycle(IncentiveOrder order)
        {
            OrderLifeCycle orderLifeModel = new OrderLifeCycle()
            {
                MallID = order.MallID,
                OrderID = order.ID,
                OrderNumber = order.OrderNumber,
                OrderOperationType = Enum.OrderOperationType.PlaceAnOrder,
                OperatingID = order.UserID,
                OperatingMsg = "下单",
                OperatingTime = DateTime.Now
            };
            await orderLifeRepAsync.Insert(orderLifeModel);
        }
        #endregion

        #region { 回滚订单 }
        /// <summary>
        /// 回滚订单
        /// </summary>
        /// <param name="deductStoreOK">扣库存结果</param>
        /// <param name="orderCreateOK">orderCreateOK</param>
        /// <param name="ibrID">满赠基础规则ID</param>
        /// <param name="iarID">满赠详细规则ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="sendIARCount">发放的满赠数量（需要回滚的库存）</param>
        /// <param name="nowTime">当前时间</param>
        /// <param name="orderNumber">订单编号</param>
        /// <returns></returns>
        private async Task CallbackOrder(bool deductStoreOK, bool orderCreateOK, long ibrID, long iarID, long mallID
            , int sendIARCount, DateTime nowTime, string orderNumber)
        {
            //订单生成失败但库存扣除成功，用任务来还库存
            if (!orderCreateOK && deductStoreOK)
            {
                await OrderLogService.GetInstance.AddLog(mallID, orderNumber, "订单生成失败，开始添加库存退还任务");
                InventoryRollbackTask irTaskModel = new InventoryRollbackTask()
                {
                    CreateTime = nowTime,
                    ExcuteCount = 0,
                    IARID = iarID,
                    IBRID = ibrID,
                    //MallID = mallID,
                    State = Enum.StateType.Normal,
                    StoreCount = sendIARCount,
                    UpdateTime = nowTime
                };
                await irOrderTaskRepAsync.InsertTask(irTaskModel);
                await OrderLogService.GetInstance.AddLog(mallID, orderNumber, "库存退还任务添加完成");
            }
        }
        #endregion

        #region { 订单创建成功且下单成功时，调整对应统计的数量、以及增加相关后续处理任务 }
        /// <summary>
        /// 订单创建成功且下单成功时，调整对应统计的数量、以及增加相关后续处理任务
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderCreateOK"></param>
        /// <param name="nowTime"></param>
        /// <param name="response"></param>
        /// <returns></returns>
        private async Task OrderSuccessFollowUp(IncentiveOrder order, bool orderCreateOK, DateTime nowTime, SubmitOrderResponse response)
        {
            if (!orderCreateOK || order.OrderState != Enum.OrderStateType.Success) { return; }
            response.Data.IsSuccess = true;

            //调整统计数量
            await OrderStatistics(order, orderCreateOK, nowTime, response);

            //记录满赠成功推送队列任务
            await AddPushMqTask(order);
        }


        /// <summary>
        /// 订单创建成功且下单成功时，调整对应统计的数量
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <param name="orderCreateOK">订单生成结果</param>
        /// <param name="nowTime">当前时间</param>
        /// <param name="response">提交订单response</param>
        /// <returns></returns>
        private async Task OrderStatistics(IncentiveOrder order, bool orderCreateOK, DateTime nowTime, SubmitOrderResponse response)
        {
            await OrderLogService.GetInstance.AddLog(order.MallID, order.OrderNumber, "开始调整对应的统计数量");

            #region 当前满赠的每日统计
            DailyStatisice dailySModel = new DailyStatisice()
            {
                CreateTime = nowTime,
                IARID = order.IARID,
                IBRID = order.IBRID,
                JoinCount = order.SendIARCount,
                MallID = order.MallID,
                ReturnCount = 0,
                CreateDay = GetAppointDaysNumber(nowTime)
            };
            await dailySRepAsync.UpdateOrInsert(dailySModel);
            #endregion

            #region 不分满赠的每日统计
            TotalStatisice totalSModel = new TotalStatisice()
            {
                CreateTime = nowTime,
                CreateDay = GetDaysNumber(),
                JoinCount = order.SendIARCount,
                MallID = order.MallID,
                ReturnCount = 0,
            };
            await totalSRepAsync.UpdateOrInsert(totalSModel);
            #endregion
        }

        /// <summary>
        /// 记录满赠成功推送队列任务
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <returns></returns>
        private async Task AddPushMqTask(IncentiveOrder order)
        {
            IncentivePushMqTask task = new IncentivePushMqTask()
            {
                MallID = order.MallID,
                OrderID = order.ID,
                IncentiveChange = Enum.Other.IncentiveChangeType.Order,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now
            };

            await _incentivePushMqTaskRepoAsync.Add(task);
        }

        /// <summary>获取指定日期的天数</summary>
        /// <returns></returns>
        private long GetAppointDaysNumber(DateTime appointDay)
        {
            return Convert.ToInt64(Math.Floor(appointDay.Subtract(new DateTime(1970, 1, 1)).TotalDays));
        }

        /// <summary>获取当前时间的天数</summary>
        /// <returns></returns>
        private long GetDaysNumber()
        {
            return Convert.ToInt64(Math.Floor(DateTime.Now.Subtract(new DateTime(1970, 1, 1)).TotalDays));
        }

        #endregion

        #endregion

    }
}
