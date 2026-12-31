using Mc.Mall.Code;
using Mc.OPService.ContractModel.WxCard;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Service.Repository;
using Nest;
using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Asn1.Ocsp;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static MongoDB.Driver.WriteConcern;

namespace Mc.Park.Discount.Service
{
    public class XtdServiceBase : BaseDiscountService
    {
        /// <summary>
        /// 获取配置信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <returns></returns>
        protected async Task<XTDParkBonusSetting> GetRightSet(long mallID, long parkID)
        {
            var rightsSet = await xtdParkBonusSettingRepo.GetAsync(x => x.MallID == mallID && x.ParkID == parkID);
            return rightsSet;
        }

        /// <summary>
        /// 检查使用情况
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="plateNo"></param>
        /// <param name="uid"></param>
        /// <param name="useLimit"></param>
        /// <param name="prefixT"></param>
        /// <param name="func"></param>
        /// <param name="isNeed"></param>
        /// <param name="order"></param>
        /// <param name="rightID"></param>
        /// <returns></returns>
        protected async Task<Tuple<GetStandardRightsResponse, string>> CheckDiscountUsedInfo(XTDParkBonusSetting config, string plateNo, long uid, long cardID, bool bonusCheck = false, int bonusNum = 0, string prefixT = "", 
            string type = "", Func<ParkFeeOrder, InsertXtdDiscountUseInfoModel, Task<DZDiscountUseInfo>> func = null, bool isNeed = true, ParkFeeOrder order = null, string rightID = "", InsertXtdDiscountUseInfoModel insertModel = null)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse() { Code = 1, Data = new RightsRuleModel() };
            string IDResult = string.Empty;
            Tuple<GetStandardRightsResponse, string> resultR = new Tuple<GetStandardRightsResponse, string>(result, IDResult);

            string value = uid.ToString();
            string value_1 = plateNo;
            string prefix = "XTDCheckDiscountUsedInfo" + type + "_" + prefixT;
            if (LockTakeWait(prefix, value, 1))
            //if (Cache.QualificationDiscountCache.Instance.LockTake(value, prefix, 1))
            {
                if (LockTakeWait(prefix, value_1, 1))
                //if (Cache.QualificationDiscountCache.Instance.LockTake(value_1, prefix, 1))
                {
                    try
                    {
                        if (isNeed)
                        {
                            // 会员今日使用数量
                            long useLimit = 0;
                            DateTime now = DateTime.Now;

                            // 积分配置的次数限制
                            if (bonusCheck)
                            {
                                useLimit = await dzDiscountUseInfoRepo.XtdUsedCountByUID(config.MallID, config.ParkID, uid, now, "xtd_bonus");
                                if (useLimit >= bonusNum)
                                {
                                    result.Data.IsShow = true;
                                    result.Data.Status = false;
                                    result.Data.ListTips = "已超出可使用优惠次数";
                                    result.Data.RightsList.Add(new RightsModel());
                                    result.Code = Code.CodeEnum.DayUseLimit.GetValue();
                                    result.Message = Code.CodeEnum.DayUseLimit.GetDesc();
                                    return new Tuple<GetStandardRightsResponse, string>(result, IDResult);
                                }
                            }

                            // 会员
                            var checkUserOnePlateRes = await CheckByUser(config.MallID, config.ParkID, uid, cardID, config, (order != null ? order.ID : 0));
                            if (checkUserOnePlateRes.Code != 1)
                            {
                                result.Data.IsShow = true;
                                result.Data.Status = false;
                                result.Data.ListTips = !string.IsNullOrWhiteSpace(checkUserOnePlateRes.Message) ? checkUserOnePlateRes.Message : "您已经享受过优惠了";
                                result.Data.RightsList.Add(new RightsModel());
                                result.Code = checkUserOnePlateRes.Code;
                                result.Message = checkUserOnePlateRes.Message;
                                return new Tuple<GetStandardRightsResponse, string>(result, IDResult);
                            }

                            // 车牌
                            var checkByPlate = await CheckByPlate(config.MallID, config.ParkID, uid, plateNo, config, (order != null ? order.ID : 0));
                            if (checkByPlate.Code != 1)
                            {
                                result.Data.IsShow = true;
                                result.Data.Status = false;
                                result.Data.ListTips = !string.IsNullOrWhiteSpace(checkByPlate.Message) ? checkByPlate.Message : "该车牌今日已使用会员权益优惠";
                                result.Data.RightsList.Add(new RightsModel());
                                result.Code = checkByPlate.Code;
                                result.Message = checkByPlate.Message;
                                return new Tuple<GetStandardRightsResponse, string>(result, IDResult);
                            }
                        }
                        if (order != null && func != null && insertModel != null)
                        {
                            IDResult = (await func(order, insertModel)).ID;
                        }
                    }
                    catch (Exception ex) { }
                    finally
                    {
                        Cache.QualificationDiscountCache.Instance.LockRelease(value, prefix);
                        Cache.QualificationDiscountCache.Instance.LockRelease(value_1, prefix);
                    }
                }
                else
                {
                    Cache.QualificationDiscountCache.Instance.LockRelease(value, prefix);
                    result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                    result.Message = $"该会员({plateNo})使用权益系统未分配";
                }
            }
            else
            {
                result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                result.Message = $"该会员({uid})使用权益系统未分配";
            }

            return new Tuple<GetStandardRightsResponse, string>(result, IDResult);
        }

        /// <summary>
        /// 限制单人
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="plateNo"></param>
        /// <param name="useLimit"></param>
        /// <returns></returns>
        protected async Task<DiscountService.ContractModel.ResponseModel> CheckByUser(long mallID, long parkID, long uid, long cardID, XTDParkBonusSetting config, long orderID)
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel() { Code = 1 };
            // 按会员卡等级配置，限制
            long useLimitByCard = 0;
            if (config.IsLimitRight)
            {
                #region 按会员卡等级配置，限制
                if (config.IsLimitByCard)
                {
                    var cardIDItem = config.XTDParkBonusCardRuleSetList.FirstOrDefault(x => x.CardGradeID == cardID);
                    if (cardIDItem != null)
                    {
                        useLimitByCard = cardIDItem.UsedDailyLimit;
                    }
                }
                else
                {
                    useLimitByCard = config.LimitUserRightsNum;
                }
                #endregion
                if (useLimitByCard > 0)
                {
                    var useRecord = await dzDiscountUseInfoRepo.RecordListByUserCount(mallID, parkID, uid, orderID: orderID);
                    if (useRecord >= useLimitByCard)
                    {
                        result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                        result.Message = $"已超出可使用优惠次数";
                    }
                }
                else
                {
                    result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                    result.Message = $"已超出可使用优惠次数";
                }
            }
           
            return result;
        }

        /// <summary>
        /// 限制车牌
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="parkID"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        protected async Task<DiscountService.ContractModel.ResponseModel> CheckByPlate(long mallID, long parkID, long uid, string plateNo, XTDParkBonusSetting config, long orderID)
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel() { Code = 1 };
            // 单车权益使用限制
            if (config.IsLimitPlateNoRight)
            {
                // 每天车牌 / 每天会员
                if (config.IsUsedPlateNoDailyLimit || (config.IsLimitPlateNoDailyLimit && config.LimitPlateNoDailyLimit >= 0))
                {
                    //查询该车牌当天的优惠使用记录
                    var useInfoList = await dzDiscountUseInfoRepo.GetRecordList(mallID, parkID, 0, plateNo, orderID: orderID);
                    var plateNoInfoList = useInfoList.GroupBy(n => n.OrderID).ToList();
                    if(config.IsUsedPlateNoDailyLimit && plateNoInfoList.Count >= config.UsedPlateNoDailyLimit)
                    {
                        result.Code = Code.CodeEnum.DayPlatNoLimit.GetValue();
                        result.Message = $"已超出可使用优惠次数";
                        return result;
                    }
                    if (config.IsLimitPlateNoDailyLimit)
                    {
                        List<long> uidList = new List<long>();
                        if (useInfoList?.Count > 0)
                        {
                            foreach (var useInfo in useInfoList)
                            {
                                if (useInfo.UID == uid)
                                {
                                    continue;
                                }
                                else if (!uidList.Contains(useInfo.UID))
                                {
                                    uidList.Add(useInfo.UID);
                                }
                            }
                            //判断车辆限制的用户数
                            if (uidList.Count >= config.LimitPlateNoDailyLimit)
                            {
                                result.Code = Code.CodeEnum.DayPlatNoLimit.GetValue();
                                result.Message = $"已超出可使用优惠次数";
                                return result;
                            }
                        }
                    }
                }

                // 每月会员
                if (config.IsLimitPlateNoDailyLimit && config.LimitPlateNoMonthLimit >= 0)
                {
                    DateTime currentDate = DateTime.Now;
                    DateTime firstDayOfMonth = new DateTime(currentDate.Year, currentDate.Month, 1);
                    DateTime lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
                    DateTime startOfMonth = new DateTime(firstDayOfMonth.Year, firstDayOfMonth.Month, 1, 0, 0, 0);
                    DateTime endOfMonth = new DateTime(lastDayOfMonth.Year, lastDayOfMonth.Month, lastDayOfMonth.Day, 23, 59, 59);

                    var logsMonth = await dzDiscountUseInfoRepo.RecordListByMonth(mallID, parkID, plateNo, startOfMonth, endOfMonth, orderID: orderID);
                    if (logsMonth?.Count > 0)
                    {
                        // 排除当前会员，其他已使用了多少会员。
                        var countMonth = logsMonth.Where(x => x.UID != uid).GroupBy(x => x.UID).Count();
                        if (countMonth >= config.LimitPlateNoMonthLimit)
                        {
                            result.Code = Code.CodeEnum.MonthUseLimit.GetValue();
                            result.Message = $"已超出可使用优惠次数";
                            return result;
                        }
                    }
                }
            }
            
            return result;
        }

        /// <summary>
        /// 插入记录,注意订单号排重
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        protected async Task<bool> InsertDiscountUseInfo(ParkFeeOrder order, string rightID)
        {
            JMRightUseInfo useInfo = new JMRightUseInfo();
            useInfo.MallID = order.MallID;
            useInfo.ParkID = order.ParkID;
            useInfo.PlateNo = order.PlateNo;
            useInfo.UID = order.UID;
            useInfo.OrderTradeNo = order.OrderTradeNo;
            useInfo.RightID = rightID;
            useInfo.Status = Park.Enum.Status.Freezed;
            var model = await jmRightUseInfoRepo.FindOneAndUpdateAsync(x => x.MallID == order.MallID && x.ParkID == order.ParkID && x.OrderTradeNo == order.OrderTradeNo, useInfo, true);
            return model == null;
        }

        /// <summary>
        /// 获取配置信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <returns></returns>
        protected async Task<TimeLimitBonusProSetting> GetRightSetV2(long mallID, long parkID)
        {
            var rightsSet = await timeLimitBonusProSettingRepo.GetModel(mallID, parkID);
            return rightsSet;
        }


        protected async Task<Tuple<GetStandardRightsResponse, string>> CheckDiscountUsedInfoV2(TimeLimitBonusProSetting config, string plateNo, long uid, long cardID, string prefixT = "",
           string type = "", Func<ParkFeeOrder, InsertXtdDiscountUseInfoModel, Task<DZDiscountUseInfo>> func = null, bool isNeed = true, ParkFeeOrder order = null, string rightID = "", InsertXtdDiscountUseInfoModel insertModel = null)
        {

            GetStandardRightsResponse result = new GetStandardRightsResponse() { Code = 1, Data = new RightsRuleModel() };
            string IDResult = string.Empty;
            Tuple<GetStandardRightsResponse, string> resultR = new Tuple<GetStandardRightsResponse, string>(result, IDResult);

            string value = uid.ToString();
            string value_1 = plateNo;
            string prefix = "XTDCheckDiscountUsedInfo" + type + "_" + prefixT;
            if (LockTakeWait(prefix, value, 1))
            //if (Cache.QualificationDiscountCache.Instance.LockTake(value, prefix, 1))
            {
                if (LockTakeWait(prefix, value_1, 1))
                //if (Cache.QualificationDiscountCache.Instance.LockTake(value_1, prefix, 1))
                {
                    try
                    {
                        if (isNeed)
                        {
                            // 会员今日使用数量
                            DateTime now = DateTime.Now;

                            // 会员
                            var checkUserOnePlateRes = await CheckByUserV2(config.MallID, config.ParkID, uid, cardID, config, (order != null ? order.ID : 0));
                            if (checkUserOnePlateRes.Code != 1)
                            {
                                result.Data.IsShow = true;
                                result.Data.Status = false;
                                result.Data.ListTips = !string.IsNullOrWhiteSpace(checkUserOnePlateRes.Message) ? checkUserOnePlateRes.Message : "您已经享受过优惠了";
                                result.Data.RightsList.Add(new RightsModel());
                                result.Code = checkUserOnePlateRes.Code;
                                result.Message = checkUserOnePlateRes.Message;
                                return new Tuple<GetStandardRightsResponse, string>(result, IDResult);
                            }

                            // 车牌
                            var checkByPlate = await CheckByPlateV2(config.MallID, config.ParkID, uid, plateNo, config, (order != null ? order.ID : 0));
                            if (checkByPlate.Code != 1)
                            {
                                result.Data.IsShow = true;
                                result.Data.Status = false;
                                result.Data.ListTips = !string.IsNullOrWhiteSpace(checkByPlate.Message) ? checkByPlate.Message : "该车牌今日已使用会员权益优惠";
                                result.Data.RightsList.Add(new RightsModel());
                                result.Code = checkByPlate.Code;
                                result.Message = checkByPlate.Message;
                                return new Tuple<GetStandardRightsResponse, string>(result, IDResult);
                            }
                        }
                        if (order != null && func != null && insertModel != null)
                        {
                            IDResult = (await func(order, insertModel)).ID;
                        }
                    }
                    catch (Exception ex) { }
                    finally
                    {
                        Cache.QualificationDiscountCache.Instance.LockRelease(value, prefix);
                        Cache.QualificationDiscountCache.Instance.LockRelease(value_1, prefix);
                    }
                }
                else
                {
                    Cache.QualificationDiscountCache.Instance.LockRelease(value, prefix);
                    result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                    result.Message = $"该会员({plateNo})使用权益系统未分配";
                }
            }
            else
            {
                result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                result.Message = $"该会员({uid})使用权益系统未分配";
            }

            return new Tuple<GetStandardRightsResponse, string>(result, IDResult);
        }


        /// <summary>
        /// 限制单人
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="plateNo"></param>
        /// <param name="useLimit"></param>
        /// <returns></returns>
        protected async Task<DiscountService.ContractModel.ResponseModel> CheckByUserV2(long mallID, long parkID, long uid, long cardID, TimeLimitBonusProSetting config, long orderID)
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel() { Code = 1 };
            // 按会员卡等级配置，限制
            long useLimitByCard = 0;
            if (config.IsLimitRight)
            {
                #region 按会员卡等级配置，限制
                if (config.IsLimitByCardRight)
                {
                    var cardIDItem = config.XTDParkBonusCardRuleSetList.FirstOrDefault(x => x.CardGradeID == cardID);
                    if (cardIDItem != null)
                    {
                        useLimitByCard = cardIDItem.UsedDailyLimit;
                    }
                }
                else
                {
                    useLimitByCard = config.LimitUserRightsNum;
                }
                #endregion
                if (useLimitByCard > 0)
                {
                    var useRecord = await dzDiscountUseInfoRepo.RecordListByUserCount(mallID, parkID, uid, orderID: orderID);
                    if (useRecord >= useLimitByCard)
                    {
                        result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                        result.Message = $"该会员使用权益已达到使用上限";
                    }
                }
                else
                {
                    result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                    result.Message = $"该会员使用权益已达使用上限";
                }
            }

            return result;
        }

        /// <summary>
        /// 限制车牌
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="parkID"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        protected async Task<DiscountService.ContractModel.ResponseModel> CheckByPlateV2(long mallID, long parkID, long uid, string plateNo, TimeLimitBonusProSetting config, long orderID)
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel() { Code = 1 };
            // 单车权益使用限制
            if (config.IsLimitPlateNoRight)
            {
                // 每天车牌 / 每天会员
                if (config.IsUsedPlateNoDailyLimit || (config.IsLimitPlateNoDailyLimit && config.LimitPlateNoDailyLimit >= 0))
                {
                    //查询该车牌当天的优惠使用记录
                    var useInfoList = await dzDiscountUseInfoRepo.GetRecordList(mallID, parkID, 0, plateNo, orderID: orderID);
                    var plateNoInfoList = useInfoList.GroupBy(n => n.OrderID).ToList();
                    if (config.IsUsedPlateNoDailyLimit && plateNoInfoList.Count >= config.UsedPlateNoDailyLimit)
                    {
                        result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                        result.Message = $"该车牌每天使用权益已达到使用上限";
                        return result;
                    }
                    if (config.IsLimitPlateNoDailyLimit)
                    {
                        List<long> uidList = new List<long>();
                        if (useInfoList?.Count > 0)
                        {
                            foreach (var useInfo in useInfoList)
                            {
                                if (useInfo.UID == uid)
                                {
                                    continue;
                                }
                                else if (!uidList.Contains(useInfo.UID))
                                {
                                    uidList.Add(useInfo.UID);
                                }
                            }
                            //判断车辆限制的用户数
                            if (uidList.Count >= config.LimitPlateNoDailyLimit)
                            {
                                result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                                result.Message = $"该车牌使用权益已达到使用上限";
                                return result;
                            }
                        }
                    }
                }

                // 每月会员
                if (config.IsLimitPlateNoDailyLimit && config.LimitPlateNoMonthLimit >= 0)
                {
                    DateTime currentDate = DateTime.Now;
                    DateTime firstDayOfMonth = new DateTime(currentDate.Year, currentDate.Month, 1);
                    DateTime lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
                    DateTime startOfMonth = new DateTime(firstDayOfMonth.Year, firstDayOfMonth.Month, 1, 0, 0, 0);
                    DateTime endOfMonth = new DateTime(lastDayOfMonth.Year, lastDayOfMonth.Month, lastDayOfMonth.Day, 23, 59, 59);

                    var logsMonth = await dzDiscountUseInfoRepo.RecordListByMonth(mallID, parkID, plateNo, startOfMonth, endOfMonth, orderID: orderID);
                    if (logsMonth?.Count > 0)
                    {
                        // 排除当前会员，其他已使用了多少会员。
                        var countMonth = logsMonth.Where(x => x.UID != uid).GroupBy(x => x.UID).Count();
                        if (countMonth >= config.LimitPlateNoMonthLimit)
                        {
                            result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                            result.Message = $"该车牌每月使用权益已达到使用上限";
                            return result;
                        }
                    }
                }
            }

            return result;
        }


        private bool LockTakeWait(string prefix, string value, int lockExpirySeconds = 1, double waitLockSeconds = 1.1)
        {
            //间隔等待50毫秒
            int waitIntervalMs = 50;

            DateTime begin = DateTime.Now;

            while (true)
            {
                //循环获取取锁
                if (Cache.QualificationDiscountCache.Instance.LockTake(value, prefix, lockExpirySeconds))
                {
                    return true;
                }

                //不等待锁则返回
                if (waitLockSeconds == 0) break;

                //超过等待时间，则不再等待
                if ((DateTime.Now - begin).TotalSeconds >= waitLockSeconds) break;

                System.Threading.Thread.Sleep(waitIntervalMs);
            }
            return false;

        }

        protected async Task<DZDiscountUseInfo> InsertXtdDiscountUseInfo(ParkFeeOrder order, InsertXtdDiscountUseInfoModel infoModel)
        {
            var plateNo = !string.IsNullOrWhiteSpace(order.PlateNo) ? order.PlateNo : order.Barcode;
            DZDiscountUseInfo useInfo = new DZDiscountUseInfo()
            {
                MallID = order.MallID,
                ParkID = order.ParkID,
                OrderID = order.ID,
                UID = order.UID,
                Mobile = order.MemberInfo.Mobile,
                PlateNo = plateNo.ToUpper(),
                Type = infoModel.type,
                Identify = infoModel.identify,
                Minutes = infoModel.minutes, // 记录时转为分钟
                Amount = infoModel.amount,
                RightsName = infoModel.rightIds,// 券
                OrderRecord = infoModel.orderRecord,
                CreateTime = DateTime.Now,
                CreateDate = DateTime.Now.Date.ToString("yyyy-MM-dd")
            };
            var model = await dzDiscountUseInfoRepo.FindOneAndUpdateAsync(x => x.MallID == order.MallID && x.ParkID == order.ParkID && x.OrderID == order.ID, useInfo, true);
            return model;
        }

        protected class InsertXtdDiscountUseInfoModel
        {
            public string rightID { get; set; }
            public int minutes { get; set; }
            public int amount { get; set; }
            public string rightIds { get; set; }
            public string orderRecord { get; set; }
            public string identify { get; set; }
            public int type { get; set; }
        }


        public void WriteNLog(string msg)
        {
            try
            {
                Mallcoo.Extensions.NLogFactory.Instance.Error(msg);
            }
            catch (Exception)
            {
            }
        }
    }
}
