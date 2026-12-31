using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;
using MongoDB.Driver;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 车牌限制类型 1：停车券；2：积分；3：积分pro；4：停车优惠pro；
    /// </summary>
    public class LimitRightServiceBase : BaseDiscountService
    {
        public DZMemberRightUseInfoRepo dzMemberRightUseInfoRepo = RepositoryContainer.Resolve<DZMemberRightUseInfoRepo>();

        protected async Task<LimitRightSet> GetRightSet(long mallID, long parkID)
        {
            var rightsSet = await limitRightSetRepo.GetAsync(x => x.MallID == mallID && x.ParkID == parkID);
            return rightsSet;
        }

        protected async Task<long> GetPlateCount(long mallID, long parkID, string plateNo)
        {
            var memberRights = await memberProRightsLogRepo.CountAsync(x => x.MallID == mallID && x.ParkID == parkID && x.PlateNo == plateNo && x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date && x.Status == Enum.Status.Freezed, readPreference: MongoDB.Driver.ReadPreference.Primary);
            return memberRights;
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
        protected async Task<GetStandardRightsResponse> CheckDiscountUsedInfo(long mallID, long parkID, string plateNo, long uid
           , long CardID, string cardNo, string mobile, string orderRecord
            , MemberProSetting setLog = null, MemberProConfig discountInfo = null

            , string prefixT = "", string type = "", int typeNum = 1
            , Func<ParkFeeOrder, string, string, int, int, Task<string>> func = null, bool isNeed = true
            , ParkFeeOrder order = null, string rightID = "", string id = "", int munites = 0)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse() { Code = 1 };
            result.Data = new RightsRuleModel();

            string value = uid.ToString();
            string value_1 = plateNo;
            string prefix = "LimitCheckDiscountUsedInfo" + type + "_" + prefixT;
            if (Cache.QualificationDiscountCache.Instance.LockTake(value, prefix, 1))
            {
                if (Cache.QualificationDiscountCache.Instance.LockTake(value_1, prefix, 1))
                {
                    try
                    {
                        #region 查看已存在记录
                        if(isNeed)
                        {
                            if (typeNum== 4)
                            {
                                var hasLog = await memberProRightsLogRepo.GetModel(mallID, parkID, uid);
                                if (hasLog != null)
                                {
                                    DateTime now = DateTime.Now;
                                    var dateCreate = new DateTime(now.Year, now.Month, now.Day);
                                    if (hasLog.CreateTime < dateCreate)
                                    {
                                        await memberProRightsLogRepo.FindOneAndUpdateAsync(x => x.ID == hasLog.ID, x =>
                                        x.Set(u => u.Status, Mc.Park.Enum.Status.Deleted).Set(u => u.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                                        hasLog = null;
                                    }
                                    else if (munites > 0 && (int)((now - hasLog.EnterTime).TotalMinutes) != munites)
                                    {
                                        // 涉及停车时长，需要更新下时长
                                        await memberProRightsLogRepo.FindOneAndUpdateAsync(x => x.ID == hasLog.ID, x =>
                                       x.Set(u => u.Status, Mc.Park.Enum.Status.Deleted).Set(u => u.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                                        hasLog = null;
                                    }
                                    else
                                    {
                                        if (hasLog.GetHashCode() != getDiscountHashCode(discountInfo))
                                        {
                                            hasLog = await memberProRightsLogRepo.FindOneAndUpdateAsync(x => x.ID == hasLog.ID, x =>
                                            x.Set(u => u.UseType, discountInfo.LimitType).Set(u => u.Num, discountInfo.LimitNumber)
                                            .Set(u => u.Desc, discountInfo.Desc).Set(u => u.PlateNo, plateNo).Set(u => u.EnterTime, DateTime.Now.AddMinutes(-munites))
                                            .Set(u => u.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                                        }
                                        else if (hasLog.PlateNo != plateNo)
                                        {
                                            // 如果车牌有变化，需要调整
                                            hasLog = await memberProRightsLogRepo.FindOneAndUpdateAsync(x => x.ID == hasLog.ID, x => x.Set(u => u.PlateNo, plateNo)
                                           .Set(u => u.UpdateTime, DateTime.Now).Set(u => u.EnterTime, DateTime.Now.AddMinutes(-munites)), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                                        }

                                        result.Data.Status = true;
                                        result.Data.IsShow = true;
                                        RightsModel m = new RightsModel();
                                        m.OrderRecord = orderRecord;
                                        m.RightsID = hasLog.ID;
                                        m.Amount = hasLog.UseType == 0 ? hasLog.Num : 0;
                                        m.Minutes = hasLog.UseType == 1 ? hasLog.Num : 0;
                                        m.RightsType = hasLog.UseType;
                                        m.RightsName = !string.IsNullOrWhiteSpace(hasLog.Desc) ? hasLog.Desc : "";
                                        result.Data.RightsList.Add(m);
                                        result.Data.IsIntellegent = setLog.IsIntellegent;
                                        result.Data.IntellegentType = 1;
                                        return result;
                                    }
                                }
                            }
                        }

                        #endregion
                        // 车牌检测
                        var checkByPlate = await CheckByPlate(mallID, parkID, uid, plateNo, typeNum, type);
                        if (checkByPlate.Code != 1)
                        {
                            result.Data.IsShow = true;
                            result.Data.Status = false;
                            result.Data.ListTips = "该车牌今日已使用会员权益优惠";
                            result.Data.RightsList.Add(new RightsModel());
                            result.Code = checkByPlate.Code;
                            result.Message = checkByPlate.Message;
                            return result;
                        }
                        // 会员检测
                        var checkUserOnePlateRes = await Validate(setLog, CardID, mallID, parkID, uid, typeNum);
                        if (checkUserOnePlateRes.Code != 1)
                        {
                            result.Data.IsShow = true;
                            result.Data.Status = false;
                            result.Data.ListTips = !string.IsNullOrWhiteSpace(checkUserOnePlateRes.Message) ? checkUserOnePlateRes.Message : "您已经享受过优惠了";
                            result.Data.RightsList.Add(new RightsModel());
                            result.Code = checkUserOnePlateRes.Code;
                            result.Message = checkUserOnePlateRes.Message;
                            return result;
                        }

                        // 查询时产生使用记录
                        if (isNeed)
                        {
                            if (typeNum == 4)
                            {
                                var tempModel = await InsertMemberProUseInfo(discountInfo, mallID, parkID, uid, cardNo, mobile, plateNo, munites);
                                RightsModel mm = new RightsModel();
                                mm.OrderRecord = orderRecord;
                                mm.RightsID = tempModel.ID;
                                mm.RightsType = tempModel.UseType;
                                mm.Amount = tempModel.UseType == 0 ? tempModel.Num : 0;
                                mm.Minutes = tempModel.UseType == 1 ? tempModel.Num : 0;
                                mm.RightsName = tempModel.Desc;
                                result.Data.RightsList.Add(mm);
                            }
                        }
                        if (order != null && func != null)
                        {
                            result.Message = await func(order, rightID, id, typeNum, munites);
                        }
                    }
                    catch (Exception ex) {
                        result.Code = Code.CodeEnum.Exception.GetValue();
                        result.Message = ex.Message;
                    }
                    finally
                    {
                        Cache.QualificationDiscountCache.Instance.LockRelease(value, prefix);
                        Cache.QualificationDiscountCache.Instance.LockRelease(value_1, prefix);
                    }
                }
                else
                {
                    Cache.QualificationDiscountCache.Instance.LockRelease(value, prefix);
                    result.Code = Code.CodeEnum.ResourceNoEnough.GetValue();
                    result.Message = $"该会员({plateNo})使用权益系统未分配";
                }
            }
            else
            {
                result.Code = Code.CodeEnum.ResourceNoEnough.GetValue();
                result.Message = $"该会员({uid})使用权益系统未分配";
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
        protected async Task<DiscountService.ContractModel.ResponseModel> CheckByPlate(long mallID, long parkID, long uid, string plateNo, int typeNum, string type = "")
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel() { Code = 1 };
            //查询该车牌当天的优惠使用记录
            // 分类型typeNum
            var plateNoSet = await GetRightSet(mallID, parkID);
            if (plateNoSet != null && plateNoSet.PlateNoLimit?.Count > 0)
            {
                var modelRight = plateNoSet.PlateNoLimit.FirstOrDefault(x => x.LimitType == typeNum);
                if (modelRight != null && modelRight.IsLimitPlate)
                {
                    long usedCount = 0;
                    if (typeNum == 1)
                    {
                        usedCount = await dzDiscountUseInfoRepo.CountAsync(x => x.MallID == mallID && x.ParkID == parkID && x.PlateNo == plateNo && x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date && x.Identify == type, readPreference: MongoDB.Driver.ReadPreference.Primary);
                    }
                    else if (typeNum == 2)
                    {
                        usedCount = await parkBonusLogRepo.CountAsync(x => x.MallID == mallID && x.ParkID == parkID && x.PlateNo == plateNo && x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date, readPreference: MongoDB.Driver.ReadPreference.Primary);
                    }
                    else if (typeNum == 3)
                    {
                        usedCount = await parkBonusProLogRepo.CountAsync(x => x.MallID == mallID && x.ParkID == parkID && x.PlateNo == plateNo && x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date, readPreference: MongoDB.Driver.ReadPreference.Primary);
                    }
                    else if (typeNum == 4)
                    {
                        usedCount = await memberProRightsLogRepo.CountAsync(x => x.MallID == mallID && x.ParkID == parkID && x.PlateNo == plateNo && x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date && x.Status == Enum.Status.Freezed, readPreference: MongoDB.Driver.ReadPreference.Primary);
                    }
                    if (usedCount >= modelRight.LimitPlateCount)
                    {
                        result.Code = CodeEnum.RightHasUsed.GetValue();
                        result.Message = "该车牌今日已使用会员权益优惠";
                        return result;
                    }


                }
            }
            return result;
        }

        /// <summary>
        /// 验证限制次数
        /// </summary>
        /// <param name="memberConfig"></param>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="uid"></param>
        /// <param name="UUID"></param>
        /// <returns></returns>
        private async Task<DiscountService.ContractModel.ResponseModel> Validate(MemberProSetting setLog, long CardID, long mallID, long parkID, long uid, int typeNum)
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel { Code = 1 };

            if (typeNum == 4)
            {
                try
                {
                    var discountInfo = setLog.MemberProConfigs.FirstOrDefault(x => x.CardGradeID == CardID);
                    // 验证每日，再验证周期
                    DateTime now = DateTime.Now;
                    DateTime today = new DateTime(now.Year, now.Month, now.Day);
                    // 每日次数
                    var count = await memberProRightsLogRepo.GetUseNumber(mallID, parkID, uid, today, today.AddDays(1).AddSeconds(-1));
                    if (count >= discountInfo.MaxNumber)
                    {
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = "您已经享受过优惠了";
                        return result;
                    }
                    DateTime startTime = today;
                    DateTime endTime = today;
                    #region 时间
                    if (discountInfo.CycleType == 1)
                    {
                        endTime = today.AddDays(1).AddSeconds(-1);
                    }
                    else if (discountInfo.CycleType == 2)
                    {
                        int week = (int)DateTime.Today.DayOfWeek;
                        if (week == 0) week = 7; //周日
                        startTime = now.Date.AddDays(-(week - 1));
                        endTime = startTime.AddDays(7).AddSeconds(-1);
                    }
                    else if (discountInfo.CycleType == 3)
                    {
                        startTime = new DateTime(now.Year, now.Month, 1);
                        endTime = startTime.AddMonths(1).AddSeconds(-1);
                    }
                    #endregion
                    var countCycle = await memberProRightsLogRepo.GetUseNumber(mallID, parkID, uid, startTime, endTime);
                    if (countCycle >= discountInfo.CycleNumber)
                    {
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = "您已经享受过优惠了";
                        return result;
                    }
                }
                catch (Exception ex) { }
                finally
                {
                }
            }
            
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="memberProConfig"></param>
        /// <returns></returns>
        private static int getDiscountHashCode(MemberProConfig memberProConfig)
        {
            return string.Concat(memberProConfig.LimitType, memberProConfig.LimitNumber, memberProConfig.Desc).GetHashCode();
        }

        /// <summary>
        /// 插入记录
        /// </summary>
        /// <returns></returns>
        protected async Task<MemberProRightsLog> InsertMemberProUseInfo(MemberProConfig discountInfo, long mallid, long parkid, long uid
            , string cardNo, string mobile, string plateNo, int munites)
        {
            var tempModel = new MemberProRightsLog()
            {
                MallID = mallid,
                ParkID = parkid,
                UID = uid,
                CardNo = cardNo,
                Desc = discountInfo.Desc,
                Mobile = mobile,
                Num = discountInfo.LimitNumber,
                UseType = discountInfo.LimitType,
                CreateTime = DateTime.Now,
                PlateNo = plateNo,
                Status = Mc.Park.Enum.Status.Normal,
                EnterTime = DateTime.Now.AddMinutes(-munites),
            };
            await memberProRightsLogRepo.InsertAsync(tempModel);
            return tempModel;
        }

        protected async Task<bool> InsertBounusUseInfo(ParkFeeOrder order, string rightID, string configID, int typeNum)
        {
            var logItem = new ParkBonusProLog(order.MallID, order.OrderTradeNo, order.ParkID, order.UID, order.OpenId, configID, double.Parse(rightID));
            logItem.Mobile = order.MemberInfo.Mobile;
            logItem.PlateNo = !string.IsNullOrWhiteSpace(order.PlateNo) ? order.PlateNo : order.Barcode;
            await parkBonusProLogRepo.InsertAsync(logItem);
            return logItem != null;
        }

        protected async Task<string> ChangeStatus(ParkFeeOrder order, string rightID, string configID, int typeNum, int munites = 0)
        {
            string plateNo = !string.IsNullOrWhiteSpace(order.PlateNo) ? order.PlateNo : order.Barcode;
            if (typeNum == 1)
            {
                DZDiscountUseInfo useInfo = new DZDiscountUseInfo()
                {
                    MallID = order.MallID,
                    ParkID = order.ParkID,
                    OrderID = order.ID,
                    UID = order.UID,
                    Mobile = order.MemberInfo.Mobile,
                    PlateNo = plateNo.ToUpper(),
                    Identify = configID, // 用来区分不同的类型
                    CreateTime = DateTime.Now,
                    CreateDate = DateTime.Now.Date.ToString("yyyy-MM-dd"),
                    EnterTime = DateTime.Now.AddMinutes(-munites),
                };
                var model = await dzDiscountUseInfoRepo.FindOneAndUpdateAsync(x => x.MallID == order.MallID && x.ParkID == order.ParkID && x.OrderID == order.ID, useInfo, true);
                return model != null ? model.ID : "";
            }
            else if (typeNum == 2)
            {
                var logItem = new ParkBonusLog(order.MallID, order.ParkID, order.UID, order.OpenId, double.Parse(rightID));
                logItem.Mobile = order.MemberInfo.Mobile;
                logItem.PlateNo = plateNo.ToUpper();
                await parkBonusLogRepo.InsertAsync(logItem);
                return logItem != null ? logItem.ID : "";
            }
            else if (typeNum == 3)
            {
                var logItem = new ParkBonusProLog(order.MallID, order.OrderTradeNo, order.ParkID, order.UID, order.OpenId, configID, double.Parse(rightID));
                logItem.Mobile = order.MemberInfo.Mobile;
                logItem.PlateNo = plateNo.ToUpper();
                await parkBonusProLogRepo.InsertAsync(logItem);
                return logItem != null ? logItem.ID : "";
            }
            else if (typeNum == 4)
            {
                var model = await memberProRightsLogRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == rightID && x.Status == Enum.Status.Normal,
                       updateExp: u => u.Set(x => x.Status, Mc.Park.Enum.Status.Freezed).Set(x => x.UseTime, DateTime.Now).Set(x => x.OrderTradeNo, order.OrderTradeNo)
                   , writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                return model != null ? model.ID : "";
            }
            return "";
        }

        protected async Task<bool> CheckOtherDiscount(int munites, long mallId, long parkId, string plateNo, int typeNum, DateTime? entryTime = null)
        {
            bool hasOther = true;
            DateTime enterTime = DateTime.Now.AddMinutes(-munites);
            if (entryTime.HasValue)
            {
                enterTime = entryTime.Value;
            }
            int num = 2;
            DateTime startTime = enterTime.AddMinutes(-num);
            DateTime endTime = enterTime.AddMinutes(num);
            if (1 == typeNum || 4 == typeNum)
            {
                hasOther = await memberProRightsLogRepo.ExistsAsync(x => x.PlateNo == plateNo && x.MallID == mallId && x.ParkID == parkId && x.EnterTime >= startTime && x.EnterTime <= endTime && x.Status == Enum.Status.Freezed);
                if (!hasOther)
                {
                    hasOther = await dzDiscountUseInfoRepo.ExistsAsync(x => x.PlateNo == plateNo && x.MallID == mallId && x.ParkID == parkId && x.EnterTime >= startTime && x.EnterTime <= endTime);
                }
            }
            return hasOther;
        }

        public void WriteNLog(string msg)
        {
            try
            {
                Mallcoo.Extensions.NLogFactory.Instance.Warn(msg);
            }
            catch (Exception)
            {
            }
        }
    }
}
