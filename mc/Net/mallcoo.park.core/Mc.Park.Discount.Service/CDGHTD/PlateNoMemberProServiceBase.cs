using Mc.Mall.Code;
using Mc.OPService.ContractModel.WxCard;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Service.Repository;
using MongoDB.Driver;
using Nest;
using Org.BouncyCastle.Asn1.Ocsp;
using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    public class PlateNoMemberProServiceBase : BaseDiscountService
    {
        public CustomizedMemberRightSetRepo customizedMemberRightSetRepo = RepositoryContainer.Resolve<CustomizedMemberRightSetRepo>();
        public DZMemberRightUseInfoRepo dzMemberRightUseInfoRepo = RepositoryContainer.Resolve<DZMemberRightUseInfoRepo>();
        public MemberProSettingRepo memberProSettingRepo = RepositoryContainer.Resolve<MemberProSettingRepo>();
        public MemberProRightsLogRepo memberProRightsLogRepo = RepositoryContainer.Resolve<MemberProRightsLogRepo>();

        protected async Task<CustomizedMemberRightSet> GetPlateNoRightSet(long mallID, long parkID)
        {
            var rightsSet = await customizedMemberRightSetRepo.GetAsync(x => x.MallID == mallID && x.ParkID == parkID);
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
            , MemberProSetting setLog, long CardID, string cardNo, string mobile, MemberProConfig discountInfo, string orderRecord, string prefixT = "", string type = "", Func<ParkFeeOrder, string, Task<bool>> func = null, bool isNeed = true, ParkFeeOrder order = null, string rightID = "")
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse() { Code = 1 };
            result.Data = new RightsRuleModel();

            string value = uid.ToString();
            string value_1 = plateNo;
            string prefix = "CDGHTDCheckDiscountUsedInfo" + type + "_" + prefixT;
            if (Cache.QualificationDiscountCache.Instance.LockTake(value, prefix, 1))
            {
                if (Cache.QualificationDiscountCache.Instance.LockTake(value_1, prefix, 1))
                {
                    try
                    {
                        #region 查看已存在记录
                        if(isNeed)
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
                                else
                                {
                                    if (hasLog.GetHashCode() != getDiscountHashCode(discountInfo))
                                    {
                                        hasLog = await memberProRightsLogRepo.FindOneAndUpdateAsync(x => x.ID == hasLog.ID, x =>
                                        x.Set(u => u.UseType, discountInfo.LimitType).Set(u => u.Num, discountInfo.LimitNumber)
                                        .Set(u => u.Desc, discountInfo.Desc).Set(u => u.PlateNo, plateNo)
                                        .Set(u => u.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                                    }
                                    else if (hasLog.PlateNo != plateNo)
                                    {
                                        // 如果车牌有变化，需要调整
                                        hasLog = await memberProRightsLogRepo.FindOneAndUpdateAsync(x => x.ID == hasLog.ID, x => x.Set(u => u.PlateNo, plateNo)
                                       .Set(u => u.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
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

                        #endregion
                        // 车牌检测
                        var checkByPlate = await CheckByPlate(mallID, parkID, uid, plateNo);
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
                        var checkUserOnePlateRes = await Validate(setLog, CardID, mallID, parkID, uid);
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

                        if (isNeed)
                        {
                            var tempModel = await InsertUseInfo(discountInfo, mallID, parkID, uid, cardNo, mobile, plateNo);
                            RightsModel mm = new RightsModel();
                            mm.OrderRecord = orderRecord;
                            mm.RightsID = tempModel.ID;
                            mm.RightsType = tempModel.UseType;
                            mm.Amount = tempModel.UseType == 0 ? tempModel.Num : 0;
                            mm.Minutes = tempModel.UseType == 1 ? tempModel.Num : 0;
                            mm.RightsName = tempModel.Desc;
                            result.Data.RightsList.Add(mm);
                        }
                        if (order != null && func != null)
                        {
                            await func(order, rightID);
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
        protected async Task<DiscountService.ContractModel.ResponseModel> CheckByPlate(long mallID, long parkID, long uid, string plateNo)
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel() { Code = 1 };
            //查询该车牌当天的优惠使用记录
            var plateNoSet = await GetPlateNoRightSet(mallID, parkID);
            if (plateNoSet != null && plateNoSet.IsLimitPlate)
            {
                var memberRightsCount = await memberProRightsLogRepo.CountAsync(x => x.MallID == mallID && x.ParkID == parkID && x.PlateNo == plateNo && x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date && x.Status == Enum.Status.Freezed, readPreference: MongoDB.Driver.ReadPreference.Primary);
                if (memberRightsCount >= plateNoSet.LimitPlateCount)
                {
                    result.Code = CodeEnum.RightHasUsed.GetValue();
                    result.Message = "该车牌今日已使用会员权益优惠";
                    return result;
                }
            }

            //var useInfoList = await jmRightUseInfoRepo.GetRecordList(mallID, parkID, 0, plateNo, orderTradeNo: orderTradeNo);
            //List<long> uidList = new List<long>();
            //if (useInfoList?.Count > 0)
            //{
            //    foreach (var useInfo in useInfoList)
            //    {
            //        if (useInfo.UID == uid)
            //        {
            //            continue;
            //        }
            //        else if (!uidList.Contains(useInfo.UID))
            //        {
            //            uidList.Add(useInfo.UID);
            //        }
            //    }
            //    //判断车辆限制的用户数
            //    if (uidList.Count >= useLimit)
            //    {
            //        result.Code = Code.CodeEnum.RightHasUsed.GetValue();
            //        result.Message = $"该车牌({plateNo})使用权益已达到使用上限"; ;
            //        return result;
            //    }
            //}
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
        private async Task<DiscountService.ContractModel.ResponseModel> Validate(MemberProSetting setLog, long CardID, long mallID, long parkID, long uid)
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel { Code = 1 };

            string value = uid.ToString();
            string prefix = "MemberProFactory_Prefix";
            if (Cache.QualificationDiscountCache.Instance.LockTake(value, prefix, 1))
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
                    Cache.QualificationDiscountCache.Instance.LockRelease(value, prefix);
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
        protected async Task<MemberProRightsLog> InsertUseInfo(MemberProConfig discountInfo, long mallid, long parkid, long uid
            , string cardNo, string mobile, string plateNo)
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
                Status = Mc.Park.Enum.Status.Normal
            };
            await memberProRightsLogRepo.InsertAsync(tempModel);
            return tempModel;
        }


        protected async Task<bool> ChangeStatus(ParkFeeOrder order, string rightID)
        {
           var model = await memberProRightsLogRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == rightID && x.Status == Enum.Status.Normal,
                       updateExp: u => u.Set(x => x.Status, Mc.Park.Enum.Status.Freezed).Set(x => x.UseTime, DateTime.Now).Set(x => x.OrderTradeNo, order.OrderTradeNo)
                   , writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
            return model == null;
        }
    }
}
