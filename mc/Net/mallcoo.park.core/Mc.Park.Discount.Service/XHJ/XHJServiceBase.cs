using Mallcoo;
using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Entity.QualificationDiscount;
using Mc.Park.Service.Repository;
using Nest;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    public class XHJServiceBase : BaseDiscountService
    {
        private int discountType = 5;

        public async Task<XHJMemberRightSet> GetMemberRightSet(long mallId, long parkId)
        {
          return await xhjMemberRightSetRepo.GetAsync(x => x.MallID == mallId && x.ParkID == parkId);
        }

        public async Task<XHJParkCouponSet> GetCouponRightSet(long mallId, long parkId)
        {
            return await xhjParkCouponSetRepo.GetAsync(x => x.MallID == mallId && x.ParkID == parkId);
        }

        public async Task<XHJBonusRightSet> GetBonusRightSet(long mallId, long parkId)
        {
            return await xhjBonusRightSetRepo.GetAsync(x => x.MallID == mallId && x.ParkID == parkId);
        }

        public async Task<DZCommonRightSet> GetModel(long mallId, long parkId)
        {
          return await dzCommonRightsSetRepo.GetAsync(x => x.MallID == mallId && x.ParkID == parkId);
        }

        /// <summary>
        /// 绑定关系：手机号和车牌捆绑
        /// </summary>
        /// <returns></returns>
        protected async Task<Tuple<GetStandardRightsResponse, string>> MemberRightCheckDiscountUsedInfo(long mallID, long parkID, XHJMemberRightSet config, string plateNo, string mobile, string cardCode, string prefixT = "",
            string type = "", Func<ParkFeeOrder, InsertXtdDiscountUseInfoModel, Task<JMRightUseInfo>> func = null, ParkFeeOrder order = null, string rightID = "", InsertXtdDiscountUseInfoModel insertModel = null, int recordType = 0)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse() { Code = 1, Data = new RightsRuleModel() };
            string IDResult = string.Empty;
            Tuple<GetStandardRightsResponse, string> resultR = new Tuple<GetStandardRightsResponse, string>(result, IDResult);

            string value = mobile;
            string value_1 = plateNo;
            string prefix = "xhjCheckDiscountUsedInfo" + "_" + type;
            if (LockTakeWait(prefix, value, 1))
            {
                if (LockTakeWait(prefix, value_1, 1))
                {
                    try
                    {
                        // 检查当前手机号是否白名单
                        var mobileBlank = await xhjBlankRecordRepo.GetModel(mobile, mallID, parkID, recordType);
                        if (mobileBlank == null)
                        {
                            // 车牌
                            var checkByPlate = await CheckByPlate(mallID, parkID, mobile, plateNo, config, (order != null ? order.OrderTradeNo : ""), type);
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
                    result.Message = $"该会员({mobile})使用权益系统未分配!";
                }
            }
            else
            {
                result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                result.Message = $"该会员({mobile})使用权益系统未分配";
            }

            return new Tuple<GetStandardRightsResponse, string>(result, IDResult);
        }

        /// <summary>
        /// 限制车辆被多少个会员使用
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="parkID"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        protected async Task<DiscountService.ContractModel.ResponseModel> CheckByPlate(long mallID, long parkID, string mobile, string plateNo, XHJMemberRightSet config, string orderTradeNo, string typeName)
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel() { Code = 1 };
            // 按哪类限制
            int isLimit = config.LimitMemberType;
            DateTime now = DateTime.Now;
            DateTime startTime = DateTime.Now.Date;
            DateTime endTime = DateTime.Now.Date.AddDays(1).AddSeconds(-1);
            List<JMRightUseInfo> logList = new List<JMRightUseInfo>();
            if (isLimit == 1)
            {
                // 每日使用次数
                logList = await jmRightUseInfoRepo.GetRecordLogList(mallID, parkID, mobile, "", typeName, startTime, endTime, orderTradeNo: orderTradeNo, discountType: discountType);
                if (logList?.Count >= config.LimitMemberCount)
                {
                    result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                    result.Message = $"手机号({mobile})已使用{logList?.Count}次权益了【{config.LimitMemberCount}】";
                    return result;
                }
            }
            int limitType = config.LimitType;
            switch (limitType)
            {
                case 0:
                    startTime = DateTime.Now.Date;
                    endTime = DateTime.Now.Date.AddDays(1).AddSeconds(-1);
                    break;
                case 1:
                    int week = (int)now.DayOfWeek;
                    if (week == 0) week = 7; //周日
                    startTime = now.Date.AddDays(-(week - 1));
                    endTime = startTime.AddDays(7).AddSeconds(-1);
                    break;
                case 2:
                    startTime = new DateTime(now.Year, now.Month, 1);
                    endTime = startTime.AddMonths(1).AddSeconds(-1);
                    break;
            }
            // 排查手机号
            logList = await jmRightUseInfoRepo.GetRecordLogList(mallID, parkID, mobile, "", typeName, startTime, endTime, orderTradeNo: orderTradeNo, discountType: discountType);
            if (logList?.Count > 0)
            {
                // 存在当前车牌的记录
                var item = logList.FirstOrDefault(x => x.PlateNo == plateNo);
                if (item != null)
                {
                    return result;
                }
                else
                {
                    result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                    result.Message = $"手机号({mobile})已与其他车牌绑定";
                    return result;
                }
            }
            // 排查车牌号
            var logListPlateNo = await jmRightUseInfoRepo.GetRecordLogList(mallID, parkID, "", plateNo, typeName, startTime, endTime, orderTradeNo: orderTradeNo, discountType: discountType);
            if (logListPlateNo?.Count > 0)
            {
                // 存在当前手机号的记录
                var item = logList.FirstOrDefault(x => x.Mobile == mobile);
                if (item != null)
                {
                    return result;
                }
                else
                {
                    result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                    result.Message = $"车牌号({plateNo})已与其他手机号绑定";
                    return result;
                }
            }
            return result;
        }


        /// <summary>
        /// 绑定关系：手机号和车牌捆绑
        /// </summary>
        /// <returns></returns>
        protected async Task<Tuple<GetStandardRightsResponse, string>> CouponRightCheckDiscountUsedInfo(long mallID, long parkID, XHJParkCouponSet config, string plateNo, string mobile, long cardTypeId, string prefixT = "",
            string type = "", Func<ParkFeeOrder, InsertXtdDiscountUseInfoModel, Task<JMRightUseInfo>> func = null, ParkFeeOrder order = null, string rightID = "", InsertXtdDiscountUseInfoModel insertModel = null, int recordType = 0)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse() { Code = 1, Data = new RightsRuleModel() };
            string IDResult = string.Empty;
            Tuple<GetStandardRightsResponse, string> resultR = new Tuple<GetStandardRightsResponse, string>(result, IDResult);

            string value = mobile;
            string value_1 = plateNo;
            string prefix = "xhjCheckDiscountUsedInfo" + "_" + type;
            if (LockTakeWait(prefix, value, 1))
            {
                if (LockTakeWait(prefix, value_1, 1))
                {
                    try
                    {
                        // 检查当前手机号是否白名单
                        var mobileBlank = await xhjBlankRecordRepo.GetModel(mobile, mallID, parkID, recordType);
                        if (mobileBlank == null)
                        {
                            // 车牌
                            var checkByPlate = await CheckByPlateCoupon(mallID, parkID, mobile, plateNo, cardTypeId, config, (order != null ? order.OrderTradeNo : ""), type);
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
                    result.Message = $"该会员({mobile})使用权益系统未分配!";
                }
            }
            else
            {
                result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                result.Message = $"该会员({mobile})使用权益系统未分配";
            }

            return new Tuple<GetStandardRightsResponse, string>(result, IDResult);
        }

        /// <summary>
        /// 限制车辆被多少个会员使用
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="parkID"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        protected async Task<DiscountService.ContractModel.ResponseModel> CheckByPlateCoupon(long mallID, long parkID, string mobile, string plateNo, long cardTypeId, XHJParkCouponSet config, string orderTradeNo, string typeName)
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel() { Code = 1 };
            // 按哪类限制
            int isLimit = config.LimitMemberType;
            DateTime now = DateTime.Now;
            DateTime startTime = DateTime.Now.Date;
            DateTime endTime = DateTime.Now.Date.AddDays(1).AddSeconds(-1);
            List<JMRightUseInfo> logList = new List<JMRightUseInfo>();
            // 检查卡等级
            if (config.CardLimitList?.Count > 0)
            {
                var cardType = config.CardLimitList.FirstOrDefault(x => x.CardTypeID == cardTypeId);
                if (cardType != null)
                {
                    return result;
                }
            }
            if (isLimit == 1)
            {
                // 每日使用次数
                logList = await jmRightUseInfoRepo.GetRecordLogList(mallID, parkID, mobile, "", typeName, startTime, endTime, orderTradeNo: orderTradeNo, discountType: discountType);
                if (logList?.Count >= config.LimitMemberCount)
                {
                    result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                    result.Message = $"手机号({mobile})已使用{logList?.Count}次权益了【{config.LimitMemberCount}】";
                    return result;
                }
            }
            int limitType = config.LimitType;
            switch (limitType)
            {
                case 0:
                    startTime = DateTime.Now.Date;
                    endTime = DateTime.Now.Date.AddDays(1).AddSeconds(-1);
                    break;
                case 1:
                    int week = (int)now.DayOfWeek;
                    if (week == 0) week = 7; //周日
                    startTime = now.Date.AddDays(-(week - 1));
                    endTime = startTime.AddDays(7).AddSeconds(-1);
                    break;
                case 2:
                    startTime = new DateTime(now.Year, now.Month, 1);
                    endTime = startTime.AddMonths(1).AddSeconds(-1);
                    break;
            }
            // 排查手机号
            logList = await jmRightUseInfoRepo.GetRecordLogList(mallID, parkID, mobile, "", typeName, startTime, endTime, orderTradeNo: orderTradeNo, discountType: discountType);
            if (logList?.Count > 0)
            {
                // 存在当前车牌的记录
                var item = logList.FirstOrDefault(x => x.PlateNo == plateNo);
                if (item != null)
                {
                    return result;
                }
                else
                {
                    result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                    result.Message = $"手机号({mobile})已与其他车牌绑定";
                    return result;
                }
            }
            // 排查车牌号
            var logListPlateNo = await jmRightUseInfoRepo.GetRecordLogList(mallID, parkID, "", plateNo, typeName, startTime, endTime, orderTradeNo: orderTradeNo, discountType: discountType);
            if (logListPlateNo?.Count > 0)
            {
                // 存在当前手机号的记录
                var item = logList.FirstOrDefault(x => x.Mobile == mobile);
                if (item != null)
                {
                    return result;
                }
                else
                {
                    result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                    result.Message = $"车牌号({plateNo})已与其他手机号绑定";
                    return result;
                }
            }
            return result;
        }

        /// <summary>
        /// 绑定关系：手机号和车牌捆绑
        /// </summary>
        /// <returns></returns>
        protected async Task<Tuple<GetStandardRightsResponse, string>> BonusRightCheckDiscountUsedInfo(long mallID, long parkID, XHJBonusRightSet config, string plateNo, string mobile, long cardTypeId, string prefixT = "",
            string type = "", Func<ParkFeeOrder, InsertXtdDiscountUseInfoModel, Task<JMRightUseInfo>> func = null, ParkFeeOrder order = null, string rightID = "", InsertXtdDiscountUseInfoModel insertModel = null, int recordType = 0)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse() { Code = 1, Data = new RightsRuleModel() };
            string IDResult = string.Empty;
            Tuple<GetStandardRightsResponse, string> resultR = new Tuple<GetStandardRightsResponse, string>(result, IDResult);

            string value = mobile;
            string value_1 = plateNo;
            string prefix = "xhjCheckDiscountUsedInfo" + "_" + type;
            if (LockTakeWait(prefix, value, 1))
            {
                if (LockTakeWait(prefix, value_1, 1))
                {
                    try
                    {
                        // 检查当前手机号是否白名单
                        var mobileBlank = await xhjBlankRecordRepo.GetModel(mobile, mallID, parkID, recordType);
                        if (mobileBlank == null)
                        {
                            // 车牌
                            var checkByPlate = await CheckByPlateBonus(mallID, parkID, mobile, plateNo, cardTypeId, config, (order != null ? order.OrderTradeNo : ""), type);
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
                    result.Message = $"该会员({mobile})使用权益系统未分配!";
                }
            }
            else
            {
                result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                result.Message = $"该会员({mobile})使用权益系统未分配";
            }

            return new Tuple<GetStandardRightsResponse, string>(result, IDResult);
        }

        /// <summary>
        /// 限制车辆被多少个会员使用
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="parkID"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        protected async Task<DiscountService.ContractModel.ResponseModel> CheckByPlateBonus(long mallID, long parkID, string mobile, string plateNo, long cardTypeId, XHJBonusRightSet config, string orderTradeNo, string typeName)
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel() { Code = 1 };
            // 按哪类限制
            int isLimit = config.LimitMemberType;
            DateTime now = DateTime.Now;
            DateTime startTime = DateTime.Now.Date;
            DateTime endTime = DateTime.Now.Date.AddDays(1).AddSeconds(-1);
            List<JMRightUseInfo> logList = new List<JMRightUseInfo>();
            // 检查卡等级
            if (config.CardLimitList?.Count > 0)
            {
                var cardType = config.CardLimitList.FirstOrDefault(x => x.CardTypeID == cardTypeId);
                if (cardType != null)
                {
                    return result;
                }
            }
            // 积分去掉这块每日的限制
            //if (isLimit == 1)
            //{
            //    // 每日使用次数
            //    logList = await jmRightUseInfoRepo.GetRecordLogList(mallID, parkID, mobile, "", typeName, startTime, endTime, orderTradeNo: orderTradeNo, discountType: discountType);
            //    if (logList?.Count >= config.LimitMemberCount)
            //    {
            //        result.Code = Code.CodeEnum.RightHasUsed.GetValue();
            //        result.Message = $"手机号({mobile})已使用{logList?.Count}次权益了【{config.LimitMemberCount}】";
            //        return result;
            //    }
            //}
            int limitType = config.LimitType;
            switch (limitType)
            {
                case 0:
                    startTime = DateTime.Now.Date;
                    endTime = DateTime.Now.Date.AddDays(1).AddSeconds(-1);
                    break;
                case 1:
                    int week = (int)now.DayOfWeek;
                    if (week == 0) week = 7; //周日
                    startTime = now.Date.AddDays(-(week - 1));
                    endTime = startTime.AddDays(7).AddSeconds(-1);
                    break;
                case 2:
                    startTime = new DateTime(now.Year, now.Month, 1);
                    endTime = startTime.AddMonths(1).AddSeconds(-1);
                    break;
            }
            // 排查手机号
            logList = await jmRightUseInfoRepo.GetRecordLogList(mallID, parkID, mobile, "", typeName, startTime, endTime, orderTradeNo: orderTradeNo, discountType: discountType);
            if (logList?.Count > 0)
            {
                // 存在当前车牌的记录
                var item = logList.FirstOrDefault(x => x.PlateNo == plateNo);
                if (item != null)
                {
                    return result;
                }
                else
                {
                    result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                    result.Message = $"手机号({mobile})已与其他车牌绑定";
                    return result;
                }
            }
            // 排查车牌号
            var logListPlateNo = await jmRightUseInfoRepo.GetRecordLogList(mallID, parkID, "", plateNo, typeName, startTime, endTime, orderTradeNo: orderTradeNo, discountType: discountType);
            if (logListPlateNo?.Count > 0)
            {
                // 存在当前手机号的记录
                var item = logList.FirstOrDefault(x => x.Mobile == mobile);
                if (item != null)
                {
                    return result;
                }
                else
                {
                    result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                    result.Message = $"车牌号({plateNo})已与其他手机号绑定";
                    return result;
                }
            }
            return result;
        }

        /// <summary>
        /// 插入记录
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        protected async Task<JMRightUseInfo> InsertDiscountUseInfo(ParkFeeOrder order, InsertXtdDiscountUseInfoModel useModel)
        {
            JMRightUseInfo useInfo = new JMRightUseInfo();
            useInfo.MallID = order.MallID;
            useInfo.ParkID = order.ParkID;
            useInfo.PlateNo = order.PlateNo;
            useInfo.UID = order.UID;
            useInfo.OrderTradeNo = order.OrderTradeNo;
            useInfo.RightID = useModel.rightIds;
            useInfo.DiscountType = discountType;
            useInfo.Identify = useModel.identify;
            useInfo.DiscountName = useModel.discountName;
            useInfo.Status = Park.Enum.Status.Freezed;
            useInfo.Mobile = useModel.mobile;
            var model = await jmRightUseInfoRepo.FindOneAndUpdateAsync(x => x.MallID == order.MallID && x.ParkID == order.ParkID && x.OrderTradeNo == order.OrderTradeNo && x.DiscountName == useModel.discountName && x.DiscountType == discountType, useInfo, true);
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
            public string discountName { get; set; }
            public int type { get; set; }
            public string mobile { get; set; }
        }

        protected void WriteNLog(string msg)
        {
            try
            {
                Mallcoo.Extensions.NLogFactory.Instance.Error(msg);
            }
            catch (Exception)
            {
            }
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
    }
}
