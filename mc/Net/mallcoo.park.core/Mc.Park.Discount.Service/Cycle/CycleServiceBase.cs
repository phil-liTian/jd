using Mc.Mall.Code;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Service.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Mc.Park.Entity.DZCommonRightSet;

namespace Mc.Park.Discount.Service
{
    public class CycleServiceBase : BaseDiscountService
    {
        DZMemberRightUseInfoRepo dzMemberRightUseInfoRepo = RepositoryContainer.Resolve<DZMemberRightUseInfoRepo>();

        /// <summary>
        /// 获取配置信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <returns></returns>
        protected async Task<DZCommonRightSet> GetRightSet(long mallID, long parkID)
        {
            var rightsSet = await dzCommonRightsSetRepo.GetAsync(x => x.MallID == mallID && x.ParkID == parkID);
            return rightsSet;
        }

        /// <summary>
        /// 获取当前用户本车场正常纪录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        protected async Task<JMRightUseInfo> GetRightUseInfo(long mallID, long parkID, long uid)
        {
            var rightsSet = await jmRightUseInfoRepo.GetAsync(x => x.MallID == mallID && x.ParkID == parkID && x.UID == uid && x.Status == Park.Enum.Status.Normal);
            return rightsSet;
        }

        protected async Task<DZMemberRightUseInfo> GetNormalRight(long mallID, long parkID, long uid)
        {
            DZMemberRightUseInfo memberRights = await dzMemberRightUseInfoRepo.GetAsync(x => x.MallID == mallID && x.ParkID == parkID && x.UID == uid && x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date && x.Status == Park.Enum.Status.Normal);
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
        protected async Task<DiscountService.ContractModel.ResponseModel> CheckDiscountUsedInfo(long mallID, long parkID, string plateNo, long uid, CycleLimitSet setModel
            ,string prefixT = "", string type = "", Func<ParkFeeOrder, string, Task<bool>> func = null, bool isNeed = true, ParkFeeOrder order = null, string rightID = "")
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel() { Code = 1 };

            string value = uid.ToString();
            string value_1 = plateNo;
            string prefix = "CycleCheckDiscountUsedInfo" + type + "_" + prefixT;
            if (Cache.QualificationDiscountCache.Instance.LockTake(value, prefix, 1))
            {
                if (Cache.QualificationDiscountCache.Instance.LockTake(value_1, prefix, 1))
                {
                    try
                    {
                        if (isNeed)
                        {
                            DateTime now = DateTime.Now;
                            DateTime startTime = DateTime.Now;
                            DateTime endTime = DateTime.Now;
                            switch (setModel.CycleLimitType)
                            {
                                case 1:
                                    startTime = DateTime.Now.Date;
                                    endTime = DateTime.Now.Date.AddDays(1).AddSeconds(-1);
                                    break;
                                case 2:
                                    int week = (int)now.DayOfWeek;
                                    if (week == 0) week = 7; //周日
                                    startTime = now.Date.AddDays(-(week - 1));
                                    endTime = startTime.AddDays(7).AddSeconds(-1);
                                    break;
                                case 3:
                                    startTime = new DateTime(now.Year, now.Month, 1);
                                    endTime = startTime.AddMonths(1).AddSeconds(-1);
                                    break;
                                case 4:
                                    startTime = new DateTime(now.Year, 1, 1);
                                    endTime = new DateTime(now.Year, 12, 31, 23, 59, 59);
                                    break;
                            }
                            var checkUserOnePlateRes = await CheckByUser(mallID, parkID, uid, plateNo, setModel.CycleLimitCount, startTime, endTime, order?.OrderTradeNo);
                            if (checkUserOnePlateRes.Code != 1)
                            {
                                return checkUserOnePlateRes;
                            }

                            var checkByPlate = await CheckByPlate(mallID, parkID, uid, plateNo, setModel.CycleLimitCount, startTime, endTime, order?.OrderTradeNo);
                            if (checkByPlate.Code != 1)
                            {
                                return checkByPlate;
                            }
                        }
                        if (order != null && func != null)
                        {
                            await func(order, rightID);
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
                    result.Code = Code.CodeEnum.Exception.GetValue();
                    result.Message = $"该会员({plateNo})使用权益系统未分配";
                }
            }
            else
            {
                result.Code = Code.CodeEnum.Exception.GetValue();
                result.Message = $"该会员({uid})使用权益系统未分配";
            }

            
            return result;
        }

        /// <summary>
        /// 限制单人
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="plateNo"></param>
        /// <param name="useLimit"></param>
        /// <returns></returns>
        protected async Task<DiscountService.ContractModel.ResponseModel> CheckByUser(long mallID, long parkID, long uid, string plateNo, int useLimit, DateTime startTime, DateTime endTime, string orderTradeNo)
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel() { Code = 1 };
            var useRecord = await jmRightUseInfoRepo.GetRecordList(mallID, parkID, uid, "", startTime , endTime, orderTradeNo: orderTradeNo);
            if (useRecord?.Count > 0)
            {
                List<string> plateNoList = new List<string>();
                var useRecordModel = useRecord.Where(x => x.PlateNo == plateNo).FirstOrDefault();
                if (useRecordModel != null)//同车牌不判权益
                {
                }
                else 
                {
                    foreach (var item in useRecord)
                    {
                        if (!plateNoList.Contains(item.PlateNo))
                        {
                            plateNoList.Add(item.PlateNo);
                        }
                    }
                    if (plateNoList.Count >= useLimit)
                    {
                        result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                        result.Message = $"不可为该车辆使用";
                    }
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
        protected async Task<DiscountService.ContractModel.ResponseModel> CheckByPlate(long mallID, long parkID, long uid, string plateNo, int useLimit, DateTime startTime, DateTime endTime, string orderTradeNo)
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel() { Code = 1 };
            //查询该车牌当天的优惠使用记录
            var useInfoList = await jmRightUseInfoRepo.GetRecordList(mallID, parkID, 0, plateNo, startTime, endTime, orderTradeNo: orderTradeNo);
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
                if (uidList.Count >= useLimit)
                {
                    result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                    result.Message = $"您的车辆已享受过优惠了";
                    return result;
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

    }
}
