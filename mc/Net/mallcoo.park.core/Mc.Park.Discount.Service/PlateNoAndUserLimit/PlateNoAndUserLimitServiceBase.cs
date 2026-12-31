using Mallcoo;
using Mc.Mall.Code;
using Mc.Park.Discount.Service.Util;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Entity.QualificationDiscount;
using Mc.Park.Service.Repository;
using MongoDB.Driver;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    public class PlateNoAndUserLimitService : BaseDiscountService
    {
        protected PlateNoAndUserLimitRightRepo plateNoAndUserLimitRightRepo = RepositoryContainer.Resolve<PlateNoAndUserLimitRightRepo>();


        public async Task<PlateNoAndUserLimitRight> GetModel(long mallId, long parkId)
        {
          return await plateNoAndUserLimitRightRepo.GetAsync(x => x.MallID == mallId && x.ParkID == parkId);
        }

        public async Task DeleteDiscountUseInfo(ParkFeeOrder order, int type)
        {
            await jmRightUseInfoRepo.DeleteOneAsync(x => x.MallID == order.MallID && x.ParkID == order.ParkID && x.OrderTradeNo == order.OrderTradeNo && x.UID == order.UID);
        }

        public async Task DeleteLimitRecord(string id)
        {
            await jmRightUseInfoRepo.DeleteOneAsync(x => x.ID == id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="isNeedCheck"></param>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        public async Task<bool> CanUseBindCar(bool isNeedCheck, long mallID, long uid, string plateNo)
        {
            if (!string.IsNullOrWhiteSpace(plateNo))
            {
                return false;
            }
            if (isNeedCheck)
            {
                var bindModel = await bindCarInfoRepo.GetAsync(x => x.MallID == mallID && x.UID == uid && x.PlateNo == plateNo && !x.IsDel, readPreference: ReadPreference.Primary);
                return bindModel != null;
            }
            return isNeedCheck;
        }

        protected async Task<Tuple<GetStandardRightsResponse, string>> CheckDiscountUsedInfo(long mallID, long parkID, PlateNoAndUserLimitRight config, string plateNo, long uid, long cardTypeID, string prefixT = "",
          string type = "", Func<ParkFeeOrder, InsertXtdDiscountUseInfoModel, Task<JMRightUseInfo>> func = null, ParkFeeOrder order = null, string rightID = "", InsertXtdDiscountUseInfoModel insertModel = null)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse() { Code = 1, Data = new RightsRuleModel() };
            string IDResult = string.Empty;
            Tuple<GetStandardRightsResponse, string> resultR = new Tuple<GetStandardRightsResponse, string>(result, IDResult);

            string value = uid.ToString();
            string value_1 = plateNo;
            string prefix = "PUDiscountUsedInfo" + type + "_" + prefixT;
            if (LockTakeWait(prefix, value, 1))
            {
                if (LockTakeWait(prefix, value_1, 1))
                {
                    try
                    {
                        // 会员
                        var checkUserOnePlateRes = await CheckByUser(mallID, parkID, uid, plateNo, cardTypeID, config, (order != null ? order.OrderTradeNo : ""));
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
                        var checkByPlate = await CheckByPlate(mallID, parkID, uid, plateNo, config, (order != null ? order.OrderTradeNo : ""));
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
        /// 限制单人 每天
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="plateNo"></param>
        /// <param name="useLimit"></param>
        /// <returns></returns>
        protected async Task<DiscountService.ContractModel.ResponseModel> CheckByUser(long mallID, long parkID, long uid, string plateNo, long cardTypeID, PlateNoAndUserLimitRight config, string orderTradeNo)
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel() { Code = 1 };
            // 按会员卡等级配置，限制
            long useLimitByCard = 0;
            if (config.UserLimitSettingConfigs?.Count > 0)
            {
                #region 按会员卡等级配置，限制
                var cardIDItem = config.UserLimitSettingConfigs.FirstOrDefault(x => x.CardTypeID == cardTypeID);
                if (cardIDItem != null)
                {
                    if (cardIDItem.LimitType == 1)
                    {
                        useLimitByCard = cardIDItem.LimitValue;
                        DateTime now = DateTime.Now;
                        DateTime todayStart = new DateTime(now.Year, now.Month, now.Day);
                        DateTime todayEnd = todayStart.AddDays(1).AddSeconds(-1);
                        var useRecord = await jmRightUseInfoRepo.GetRecordList(mallID, parkID, uid, "", todayStart, todayEnd, orderTradeNo: orderTradeNo);
                        if (useRecord?.Count > 0)
                        {
                            List<string> plateNoList = new List<string>();
                            var useRecordModel = useRecord.Where(x => x.PlateNo == plateNo).FirstOrDefault();
                            var userInfoList = useRecord.GroupBy(n => n.OrderTradeNo).ToList();
                            if (userInfoList.Count >= cardIDItem.LimitValue)
                            {
                                result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                                result.Message = $"已超出可使用优惠次数";
                            }
                        }
                    }

                }
                #endregion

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
        protected async Task<DiscountService.ContractModel.ResponseModel> CheckByPlate(long mallID, long parkID, long uid, string plateNo, PlateNoAndUserLimitRight config, string orderTradeNo)
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel() { Code = 1 };
            // 单车权益使用限制
            if (config.PlateNoLimitSettingConfigs?.Count > 0)
            {
                bool isLimit = false;
                int userLimitValue = 0;
                var listLimitConfigs = config.PlateNoLimitSettingConfigs.OrderBy(x => x.LimitSort);
                DateTime now = DateTime.Now;
                for (var i = 0; i < config.PlateNoLimitSettingConfigs.Count; i++)
                {
                    var item = config.PlateNoLimitSettingConfigs[i];
                    isLimit = item.LimitType == 1;
                  
                    if (item.LimitSort == 0)
                    {
                        if (now >= item.StartTime.Value && now <= item.EndTime.Value.AddDays(1).AddSeconds(-1))
                        {
                            if (item.LimitType == 1)
                            {
                                userLimitValue = item.LimitValue;
                            }
                            break;
                        }
                    }
                    else if (item.LimitSort == 1)
                    {
                        var validateDateRange = new ValidateDateRange();
                        bool isHoliday = await validateDateRange.IsHolidayByCommon();
                        if (!isHoliday)
                        {
                            if (item.LimitType == 1)
                            {
                                userLimitValue = item.LimitValue;
                            }
                            break;
                        }
                    }
                    else if (item.LimitSort == 2)
                    {
                        var validateDateRange = new ValidateDateRange();
                        bool isHoliday = await validateDateRange.IsHolidayByCommon();
                        if (isHoliday)
                        {
                            if (item.LimitType == 1)
                            {
                                userLimitValue = item.LimitValue;
                            }
                            break;
                        }
                    }
                }

                if (isLimit)
                {
                    // 每天车牌 / 每天会员
                    //查询该车牌当天的优惠使用记录
                    var useInfoList = await jmRightUseInfoRepo.GetRecordList(mallID, parkID, 0, plateNo, orderTradeNo: orderTradeNo);
                    if (useInfoList?.Count > 0)
                    {
                        List<string> userList = new List<string>();
                        var useRecordModel = useInfoList.Where(x => x.UID == uid).FirstOrDefault();
                        var plateNoInfoList = useInfoList.GroupBy(n => n.OrderTradeNo).ToList();
                        if (plateNoInfoList.Count >= userLimitValue)
                        {
                            result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                            result.Message = $"已超出可使用优惠次数";
                        }
                    }
                }
            }

            return result;
        }


        /// <summary>
        /// 获取使用记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="parkId"></param>
        /// <param name="uid"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public async Task<List<JMRightUseInfo>> GetRecordList(long mallId, long parkId, long uid, int type)
        {
            return await jmRightUseInfoRepo.GetListAsync(x => x.MallID == mallId && x.ParkID == parkId && x.UID == uid && x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date);
        }

        /// <summary>
        /// 插入记录,注意订单号排重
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
            useInfo.DiscountType = 2;
            useInfo.Identify = useModel.identify;
            useInfo.Status = Park.Enum.Status.Freezed;
            var model = await jmRightUseInfoRepo.FindOneAndUpdateAsync(x => x.MallID == order.MallID && x.ParkID == order.ParkID && x.OrderTradeNo == order.OrderTradeNo, useInfo, true);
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
