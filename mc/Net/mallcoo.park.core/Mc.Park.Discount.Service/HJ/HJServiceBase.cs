using MallCoo.Framework.MongoDB;
using Mc.Cinema.Enum;
using Mc.Mall.Code;
using Mc.OPService.ContractModel.WxCard;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Service.Repository;
using Mc.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    public class HJServiceBase : BaseDiscountService
    {
        HJLimitRightSetRepo hjLimitRightSetRepo = RepositoryContainer.Resolve<HJLimitRightSetRepo>();

        private int discountType = 3;

        /// <summary>
        /// 获取配置信息
        /// </summary>
        /// <returns></returns>
        protected async Task<HJLimitRightSet> GetRightSet(long mallID, long parkID)
        {
            var rightsSet = await hjLimitRightSetRepo.GetAsync(x => x.MallID == mallID && x.ParkID == parkID, sortExp: x => x.CreateTime, sortType: SortType.Descending);
            return rightsSet;
        }

        protected async Task<Tuple<GetStandardRightsResponse, string>> CheckDiscountUsedInfo(long mallID, long parkID, HJLimitRightSet config, string plateNo, long uid, string cardCode, string prefixT = "",
           string type = "", Func<ParkFeeOrder, InsertXtdDiscountUseInfoModel, Task<JMRightUseInfo>> func = null, ParkFeeOrder order = null, string rightID = "", InsertXtdDiscountUseInfoModel insertModel = null)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse() { Code = 1, Data = new RightsRuleModel() };
            string IDResult = string.Empty;
            Tuple<GetStandardRightsResponse, string> resultR = new Tuple<GetStandardRightsResponse, string>(result, IDResult);
             
            string value = uid.ToString();
            string value_1 = type + "_" + plateNo;
            string prefix = "HJCheckDiscountUsedInfo"+ "_" + prefixT;
            if (LockTakeWait(prefix, value, 1))
            {
                if (LockTakeWait(prefix, value_1, 1))
                {
                    try
                    {
                        // 会员
                        var checkUserOnePlateRes = await CheckByUser(mallID, parkID, uid, plateNo, cardCode, config, (order != null ? order.OrderTradeNo : ""), type);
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
                        var checkByPlate = await CheckByPlate(mallID, parkID, uid, plateNo, config, (order != null ? order.OrderTradeNo : ""), type);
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
        /// 限制一个车牌一天被使用多少次
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="plateNo"></param>
        /// <param name="useLimit"></param>
        /// <returns></returns>
        protected async Task<DiscountService.ContractModel.ResponseModel> CheckByUser(long mallID, long parkID, long uid, string plateNo, string cardCode, HJLimitRightSet config, string orderTradeNo, string type)
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel() { Code = 1 };
            // 按哪类限制
            bool isLimit = false;
            int useLimit = 0;
            if (type == "member")
            {
                if (config.IsLimitMemberCount)
                {
                    isLimit = true;
                    useLimit = config.LimitMemberRightCount;
                }
            }
            else if (type == "bonusPro")
            {
                if (config.IsLimitBonus)
                {
                    isLimit = true;
                    useLimit = config.LimitBonusCount;
                }
            }
            if (isLimit)
            {
                DateTime now = DateTime.Now;
                DateTime startOfDay = new DateTime(now.Year, now.Month, now.Day);
                DateTime endOfDay = startOfDay.AddDays(1).AddSeconds(-1);
                var useRecord = await jmRightUseInfoRepo.GetRecordListByType(mallID, parkID, 0, plateNo, startOfDay, endOfDay, orderTradeNo: orderTradeNo, typeName: type, discountType: discountType);
                if (useRecord?.Count > 0)
                {
                    List<long> userList = new List<long>();
                    var useRecordModel = useRecord.Where(x => x.UID == uid).FirstOrDefault();
                    if (useRecordModel != null)//同用户不判权益
                    {
                    }
                    else
                    {
                        var plateNoInfoList = useRecord.GroupBy(n => n.OrderTradeNo).ToList();
                        foreach (var item in plateNoInfoList)
                        {
                            foreach (var person in item)
                            {
                                if (!userList.Contains(person.UID))
                                {
                                    userList.Add(person.UID);
                                }
                            }
                        }
                        if (userList.Count >= useLimit)
                        {
                            result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                            result.Message = $"车牌今日已使用过该权益了";
                        }
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// 限制一辆车x天内可以被x个会员缴费使用
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="parkID"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        protected async Task<DiscountService.ContractModel.ResponseModel> CheckByPlate(long mallID, long parkID, long uid, string plateNo, HJLimitRightSet config, string orderTradeNo, string type)
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel() { Code = 1 };
            // 按哪类限制
            bool isLimit = config.IsLimitMemberCount;
            int useLimit = config.MemberLimitCount;
            if (isLimit)
            {
                DateTime now = DateTime.Now;
                int days = config.DayLimitCount;
                DateTime startOfDay = now.Date.AddDays(-days + 1);
                DateTime endOfDay = now.Date.AddDays(1).AddSeconds(-1);
                var useRecord = await jmRightUseInfoRepo.GetRecordListByType(mallID, parkID, 0, plateNo, startOfDay, endOfDay, orderTradeNo: orderTradeNo, typeName: "", discountType: discountType, isExclude: false);
                if (useRecord?.Count > 0)
                {
                    List<long> userList = new List<long>();
                    var useRecordModel = useRecord.Where(x => x.UID == uid).FirstOrDefault();
                    if (useRecordModel != null)//同用户不判权益
                    {
                    }
                    else
                    {
                        var plateNoInfoList = useRecord.GroupBy(n => n.OrderTradeNo).ToList();
                        foreach (var item in plateNoInfoList)
                        {
                            foreach (var person in item)
                            {
                                if (!userList.Contains(person.UID))
                                {
                                    userList.Add(person.UID);
                                }
                            }
                        }
                        if (userList.Count >= useLimit)
                        {
                            result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                            result.Message = $"车牌已被{userList.Count}个会员使用过权益了";
                        }
                    }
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
            useInfo.Status = Park.Enum.Status.Freezed;
            var model = await jmRightUseInfoRepo.FindOneAndUpdateAsync(x => x.MallID == order.MallID && x.ParkID == order.ParkID && x.OrderTradeNo == order.OrderTradeNo && x.Identify == useModel.identify, useInfo, true);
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


        public bool canTest(string mobile)
        {
            return mobile == "15201934781" || mobile == "152019347810";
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
            if (isNeedCheck)
            {
                var bindModel = await bindCarInfoRepo.GetAsync(x => x.MallID == mallID && x.UID == uid && x.PlateNo == plateNo && !x.IsDel, readPreference: ReadPreference.Primary);
                return bindModel != null;
            }
            return isNeedCheck;
        }


    }
}
