using Mc.Mall.Code;
using Mc.Park.Enum;
using Mc.Park.Entity;
using Mc.Park.Service.AuthEnterTask;
using Mc.Park.ThirdParty;
using Mc.PayCenter.Protocol;
using MongoDB.Driver;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Park.Enum.Task;
using Mc.PayCenter.Protocol.Std;

namespace Mc.Park.Service
{
    /// <summary>
    /// 支付宝订单任务
    /// </summary>
    public class AliPayOrderNodeTaskService : BasicParkService
    {
        private static ConcurrentDictionary<long, AlipayParkService> parkAliPaySerivceInstanceDictionary = new ConcurrentDictionary<long, AlipayParkService>();
        private static ConcurrentDictionary<long, AlipayParkService> parkAliPaySerivceOrderInstanceDictionary = new ConcurrentDictionary<long, AlipayParkService>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="authChannels"></param>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="plateNo"></param>
        /// <param name="inTime"></param>
        /// <param name="bindCarID"></param>
        /// <param name="globalSerailNumber"></param>
        /// <returns></returns>
        public async Task AddTask(ParkFeeOrder order)
        {
            try
            {
                var park = await parkRepo.getParkThirdPayParkID(order.ParkID);
                if (!string.IsNullOrWhiteSpace(park.ThirdPayParkID))
                {
                    if (IsAliPayType(order.PayType))
                    {
                        await aliPayOrderNodeTaskRepo.InsertAsync(new AliPayOrderTask()
                        {
                            MallID = order.MallID,
                            MCPID = order.ParkID,
                            ThirdPayParkID = park.ThirdPayParkID,
                            PlateNo = order.PlateNo,
                            OrderTradeNo = order.OrderTradeNo
                        });
                    }
                }
            }
            catch {}
        }


        #region

        public async Task OrderTask()
        {
            List<ProcessState> list = new List<ProcessState>()
            {
                ProcessState.Wait,
                ProcessState.NeedRetry
            };
            var taskList = await aliPayOrderNodeTaskRepo.GetOrderList(DateTime.Now.AddHours(-24), list);
            foreach (var item in taskList)
            {
                try
                {
                    if (item.NextRunTime > DateTime.Now)
                        continue;
                    var entity = await aliPayOrderNodeTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID && x.Version == item.Version && list.Contains(x.ProcessState)
                    , x => x.Inc(u => u.Version, 1)
                    , writeConcern: WriteConcern.Acknowledged);
                    if (entity == null)
                    {
                        continue;
                    }
                    AlipayParkService alipayParkService = null;
                    AlipayParkService alipayParkServiceOrder = null;

                    ParkFeeOrder order = await parkFeeOrderRepo.GetAsync(x => x.OrderTradeNo == item.OrderTradeNo);
                    if (order == null)
                    {
                        await HandleErrorInfo(item, "订单不存在", -1);
                        continue;
                    }

                    #region 场内支付

                    var tempParkingPay = false;
                    if (item.ParkingPayStatus == Status.Normal)
                    {
                        if (!parkAliPaySerivceInstanceDictionary.ContainsKey(item.MallID))
                        {
                            alipayParkService = new AlipayParkService(mallID: item.MallID, appid: "", privatekey: "", publickey: "");
                            parkAliPaySerivceInstanceDictionary.TryAdd(item.MallID, alipayParkService);
                        }
                        else
                        {
                            alipayParkService = parkAliPaySerivceInstanceDictionary[item.MallID];
                        }
                        tempParkingPay = await ParkingPayHandle(item, alipayParkService, order);
                    }
                    else
                    {
                        tempParkingPay = true;
                    }

                    #endregion

                    #region 蚂蚁同步

                    var tempMY = false;
                    if (item.MYStatus == Status.Normal)
                    {
                        // 在线，支付宝订单才需要同步订单
                        if (!(order.PayChannel == 0 && IsAliPayType(order.PayType)))
                        {
                            tempMY = true;
                        }
                        else
                        {
                            bool needAuthToken = false;
                            string authToken = string.Empty;
                            if (order.PayType == Mc.Park.Enum.PayType.AliMinPay)
                            {
                                needAuthToken = true;
                                var payAccount = await GetPayCenterAccount(order.MallID, order.ParkID, order.PayCenterAppID, PayCenter.Enum.Std.PayChannel.AliMinPay);
                                var MchAppId = payAccount.MchAppId;
                                Mc.OPService.ContractModel.AccessTokenRequest request = new Mc.OPService.ContractModel.AccessTokenRequest()
                                {
                                    appID = MchAppId,
                                    PlatForm = Mc.OPService.Enum.PlatForm.Ali
                                };
                                var response = await Mc.OPService.Client.APIClient.GetInstance.GetMiniAccessTokenAsync(request);

                                if (response.Code == Mc.OPService.Code.CodeEnum.Success)
                                {
                                    authToken = response.Data;
                                    string appid = string.Empty;
                                    if (ConfigUtil.EnvironmentType == 0)
                                    {
                                        appid = "2021002170686218";
                                    }
                                    alipayParkServiceOrder = new AlipayParkService(0, item.MallID, appid, authToken);
                                }
                                else
                                {
                                    tempMY = false;
                                }
                            }
                            else if (order.PayType == Mc.Park.Enum.PayType.AliJsPay)
                            {
                                var payAccount = await GetPayCenterAccount(order.MallID, order.ParkID, order.PayCenterAppID, PayCenter.Enum.Std.PayChannel.AliJsPay);
                                alipayParkServiceOrder = new AlipayParkService(0, item.MallID, payAccount.AppId, authToken, payAccount.PrivateKey, payAccount.PublicKey);
                            }
                            tempMY = await MYHandle(item, alipayParkServiceOrder, order, needAuthToken);
                        }
                    }
                    else
                    {
                        tempMY = true;
                    }

                    #endregion
                    if ((tempParkingPay && item.ParkingPayStatus == Status.Normal) || (tempMY && item.MYStatus == Status.Normal))
                    {
                        await aliPayOrderNodeTaskRepo.UpdateStatus(item.ID, tempParkingPay, tempMY);
                    }
                    else
                    {
                        if (!tempParkingPay)
                        {
                            await HandleErrorInfo(item, "场内支付失败", 0);
                        }
                        if (!tempMY)
                        {
                            await HandleErrorInfo(item, "订单同步不存在", 1);
                        }
                    }
                }
                catch (Exception ex)
                {
                    await HandleErrorInfo(item, ex.Message);
                }
            }
        }

        #region 支付宝任务

        public async Task OrderTaskByMallID()
        {
            List<ProcessState> list = new List<ProcessState>()
            {
                ProcessState.Wait,
                ProcessState.NeedRetry
            };
            List<long> mallIDlist = new List<long>();
            #region
            mallIDlist.Add(12284);
            mallIDlist.Add(10540);
            var mallIDRes = await aliMYMallIDSetsRepo.GetListAsync(limit: 1);
            if (mallIDRes?.Count > 0)
            {
                var firstModel = mallIDRes.First();
                if (firstModel.MallIDList?.Count > 0)
                {
                    mallIDlist = firstModel.MallIDList;
                }
            }
            #endregion
            var isProduct = ConfigUtil.EnvironmentType == 2;
            var taskList = await aliPayOrderNodeTaskRepo.GetOrderListByMallIDs(isProduct, mallIDlist, DateTime.Now.AddHours(-24), list);
            foreach (var item in taskList)
            {
                try
                {
                    if (item.NextRunTime > DateTime.Now)
                        continue;
                    var entity = await aliPayOrderNodeTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID && x.Version == item.Version && list.Contains(x.ProcessState)
                    , x => x.Inc(u => u.Version, 1)
                    , writeConcern: WriteConcern.Acknowledged);
                    if (entity == null)
                    {
                        continue;
                    }
                    AlipayParkService alipayParkService = null;
                    AlipayParkService alipayParkServiceOrder = null;

                    ParkFeeOrder order = await parkFeeOrderRepo.GetAsync(x => x.OrderTradeNo == item.OrderTradeNo);
                    if (order == null)
                    {
                        await HandleErrorInfo(item, "订单不存在", -1);
                        continue;
                    }

                    #region 场内支付

                    var tempParkingPay = false;
                    if (item.ParkingPayStatus == Status.Normal)
                    {
                        if (!parkAliPaySerivceInstanceDictionary.ContainsKey(item.MallID))
                        {
                            alipayParkService = new AlipayParkService(mallID: item.MallID, appid: "", privatekey: "", publickey: "");
                            parkAliPaySerivceInstanceDictionary.TryAdd(item.MallID, alipayParkService);
                        }
                        else
                        {
                            alipayParkService = parkAliPaySerivceInstanceDictionary[item.MallID];
                        }
                        tempParkingPay = await ParkingPayHandle(item, alipayParkService, order);
                    }
                    else
                    {
                        tempParkingPay = true;
                    }

                    #endregion

                    #region 蚂蚁同步

                    var tempMY = false;
                    if (item.MYStatus == Status.Normal)
                    {
                        // 在线，支付宝订单才需要同步订单
                        if (!(order.PayChannel == 0 && IsAliPayType(order.PayType)))
                        {
                            tempMY = true;
                        }
                        else
                        {
                            bool needAuthToken = false;
                            string authToken = string.Empty;
                            if (order.PayType == Mc.Park.Enum.PayType.AliMinPay)
                            {
                                needAuthToken = true;
                                var payAccount = await GetPayCenterAccount(order.MallID, order.ParkID, order.PayCenterAppID, PayCenter.Enum.Std.PayChannel.AliMinPay);
                                var MchAppId = payAccount.MchAppId;
                                Mc.OPService.ContractModel.AccessTokenRequest request = new Mc.OPService.ContractModel.AccessTokenRequest()
                                {
                                    appID = MchAppId,
                                    PlatForm = Mc.OPService.Enum.PlatForm.Ali
                                };
                                var response = await Mc.OPService.Client.APIClient.GetInstance.GetMiniAccessTokenAsync(request);

                                if (response.Code == Mc.OPService.Code.CodeEnum.Success)
                                {
                                    authToken = response.Data;
                                    string appid = string.Empty;
                                    if (ConfigUtil.EnvironmentType == 0)
                                    {
                                        appid = "2021002170686218";
                                    }
                                    alipayParkServiceOrder = new AlipayParkService(0, item.MallID, appid, authToken);
                                }
                                else
                                {
                                    tempMY = false;
                                }
                            }
                            else if (order.PayType == Mc.Park.Enum.PayType.AliJsPay)
                            {
                                var payAccount = await GetPayCenterAccount(order.MallID, order.ParkID, order.PayCenterAppID, PayCenter.Enum.Std.PayChannel.AliJsPay);
                                alipayParkServiceOrder = new AlipayParkService(0, item.MallID, payAccount.AppId, authToken, payAccount.PrivateKey, payAccount.PublicKey);
                            }
                            tempMY = await MYHandle(item, alipayParkServiceOrder, order, needAuthToken);
                        }
                    }
                    else
                    {
                        tempMY = true;
                    }

                    #endregion
                    if ((tempParkingPay && item.ParkingPayStatus == Status.Normal) || (tempMY && item.MYStatus == Status.Normal))
                    {
                        await aliPayOrderNodeTaskRepo.UpdateStatus(item.ID, tempParkingPay, tempMY);
                    }
                    else
                    {
                        if (!tempParkingPay)
                        {
                            await HandleErrorInfo(item, "场内支付失败", 0);
                        }
                        if (!tempMY)
                        {
                            await HandleErrorInfo(item, "订单同步不存在", 1);
                        }
                    }
                }
                catch (Exception ex)
                {
                    await HandleErrorInfo(item, ex.Message);
                }
            }
        }

        public async Task AliPayOrderTaskClear()
        {
            var taskList = await aliPayOrderNodeTaskRepo.GetClearOrderList(DateTime.Now.AddDays(-3));
            if (taskList?.Count > 0)
            {
                var ids = taskList.Select(x => x.ID).ToList();
                await aliPayOrderNodeTaskRepo.DeleteManyAsync(x => ids.Contains(x.ID));
            }
        }


        #endregion

        /// <summary>
        /// 获取商户账号信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pid"></param>
        /// <returns></returns>
        public async Task<PayCenterAccountProtol> GetPayCenterAccount(long mallID, long pid, string appId, PayCenter.Enum.Std.PayChannel payChannel)
        {
            PayCenterAccountProtol res = new PayCenterAccountProtol();

            PayAccountCommonRequest payRequest = new PayAccountCommonRequest()
            {
                MallId = mallID,
                appId = appId,
                PayTarget = 3,
                Channel = payChannel.GetValue(),
                RouteParam = new Dictionary<string, string>() { }
            };
            payRequest.RouteParam = new Dictionary<string, string>();
            payRequest.RouteParam.Add("ParkID", pid.ToString());
            payRequest.RouteParam.Add("parkingid", pid.ToString());
            var account = await Mc.PayCenter.Client.PayService.Instance.GetPayAccountCommonAsync(payRequest);

            if (account.Code == 1 && account.Data != null && account.Data != null)
            {
                if (payChannel == PayCenter.Enum.Std.PayChannel.AliMinPay && account.Data.AliMinPayAccount != null)
                {
                    res.MchAppId = account.Data.AliMinPayAccount.MchAppId;
                }
                else if (payChannel == PayCenter.Enum.Std.PayChannel.AliJsPay && account.Data.AliPayAccount != null)
                {
                    res.PrivateKey = account.Data.AliPayAccount.PrivateKey;
                    res.PublicKey = account.Data.AliPayAccount.PublicKey;
                    res.AppId = account.Data.AliPayAccount.AppId;

                }
            }
            return res;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="taskItem"></param>
        /// <param name="alipayParkService"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        private async Task<bool> ParkingPayHandle(AliPayOrderTask taskItem, AlipayParkService alipayParkService, ParkFeeOrder order)
        {
            bool isFlag = false;
            try
            {
                var enterInfo = await enterInfoRepo.GetAsync(x => x.MallID == taskItem.MallID && x.ParkID == taskItem.MCPID
                   && x.PlateNo == taskItem.PlateNo && x.GlobalSerialNumber == order.SerialNumber);
                if (enterInfo != null && enterInfo.AuthDetail != null && enterInfo.AuthDetail?.Count > 0)
                {
                    var authDetail = enterInfo.AuthDetail.FirstOrDefault(x => x.AuthChannel == AuthChannel.AliPay);
                    if (authDetail != null)
                    {
                        var park = await parkRepo.GetAsync(x => x.ID == taskItem.MCPID);
                        var temp = await alipayParkService.PaymentInfo(taskItem.MallID, taskItem.ThirdPayParkID, taskItem.PlateNo, authDetail.ThirdID
                             , order.PayTime.HasValue ? order.PayTime.Value : DateTime.Now, park != null ? (int)park.DelayTime : 15);
                        if (temp != null && temp.Code != 1)
                        {
                            return isFlag;
                        }
                    }
                }
                isFlag = true;
            }
            catch {}
            return isFlag;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="taskItem"></param>
        /// <param name="alipayParkService"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        private async Task<bool> MYHandle(AliPayOrderTask taskItem, AlipayParkService alipayParkService, ParkFeeOrder order, bool needAuthToken = false)
        {
            bool isFlag = false;
            try
            {
                if (alipayParkService == null)
                {
                    return isFlag;
                }
                var temp = await alipayParkService.OrderParkingSync(order, needAuthToken);
                if (temp != null && temp.Code != 1)
                {
                    return isFlag;
                }
                isFlag = true;
            }
            catch {}
            return isFlag;
        }

        private bool IsAliPayType(PayType payType)
        {
            bool isFlag = false;

            switch (payType)
            {
                case Mc.Park.Enum.PayType.AliPay:
                case Mc.Park.Enum.PayType.AliPayWap:
                case Mc.Park.Enum.PayType.AliAppPay:
                case Mc.Park.Enum.PayType.AliWapPay:
                case Mc.Park.Enum.PayType.AliJsPay:
                case Mc.Park.Enum.PayType.AliMinPay:
                    isFlag = true;
                    break;
            }

            return isFlag;
        }

        /// <summary>
        /// 设置Task重试
        /// </summary>
        /// <param name="item"></param>
        /// <param name="Message"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        private async Task HandleErrorInfo(AliPayOrderTask item, string Message, int type = 0, int maxCount = 5)
        {
            AliPayOrderTask entityT = null;
            if (type == 0)
            {
                entityT = await aliPayOrderNodeTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID,
                            x => x.Set(u => u.ProcessState, ProcessState.NeedRetry)
                            .Inc(u => u.ParkingPayRunCount, 1)
                            .Set(u => u.Error, Message)
                            .Set(u => u.NextRunTime, item.NextRunTime.AddSeconds(10))
                            .Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);

                // 超过执行次数，直接设置为已完成
                if (entityT.ParkingPayRunCount > maxCount)
                {
                    entityT = await aliPayOrderNodeTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x.Set(m => m.ParkingPayStatus, Park.Enum.Status.Deleted));
                }
            }
            else if (type == 1)
            {
                entityT = await aliPayOrderNodeTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID,
                            x => x.Set(u => u.ProcessState, ProcessState.NeedRetry)
                            .Inc(u => u.MYRunCount, 1)
                            .Set(u => u.Error, Message)
                            .Set(u => u.NextRunTime, item.NextRunTime.AddSeconds(10))
                            .Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);

                // 超过执行次数，直接设置为已完成
                if (entityT.MYRunCount > maxCount)
                {
                    entityT = await aliPayOrderNodeTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x.Set(m => m.MYStatus, Park.Enum.Status.Deleted));
                }
            }
            else if (type == -1)
            {
                entityT = await aliPayOrderNodeTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID,
                            x => x.Set(u => u.ProcessState, ProcessState.Completed)
                            .Set(u => u.MYStatus, Park.Enum.Status.Deleted)
                            .Set(u => u.ParkingPayStatus, Park.Enum.Status.Deleted)
                            .Set(u => u.Error, Message)
                            .Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
            }

            if (entityT != null && entityT.ProcessState != ProcessState.Completed && entityT.ParkingPayStatus == Park.Enum.Status.Deleted && entityT.MYStatus == Park.Enum.Status.Deleted)
            {
                await aliPayOrderNodeTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x.Set(m => m.ProcessState, ProcessState.Completed));
            }
        }

        #endregion

    }

    /// <summary>
    /// 
    /// </summary>
    public class PayCenterAccountProtol
    {
        public string PrivateKey { get; set; }
        public string PublicKey { get; set; }

        public string MchAppId { get; set; }

        public string AppId { get; set; }
    }
}
