using Mallcoo;
using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Entity.QualificationDiscount;
using Mc.Park.Service;
using Mc.Park.Service.ContractModel;
using Mc.Park.Service.Repository;
using Mc.Park.ThirdParty;
using Mc.Park.ThirdParty.Util;
using MongoDB.Driver;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    public class CBServiceBase : BaseDiscountService
    {
        private static DZCommonRightSetRepo dZCommonRightSetRepo = RepositoryContainer.Resolve<DZCommonRightSetRepo>();

        private int discountType = 6;

        public async Task<DZCommonRightSet> getModel(long mallID, long parkID)
        {
            var model = await dZCommonRightSetRepo.GetAsync(x => x.MallID == mallID && x.ParkID == parkID);
            if (null == model)
            {
                return null;
            }
            if (model.CBMobileSet != null)
            {
                return model;
            }
            return null;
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
        protected async Task<Tuple<GetStandardRightsResponse, string>> CheckDiscountUsedInfo(long mallID, long parkID, string plateNo, long uid
            ,DZCommonRightSet setLog, string mobile, string orderRecord, string prefixT = "", Func<ParkFeeOrder, InsertXtdDiscountUseInfoModel, Task<JMRightUseInfo>> func = null
            ,string type = "", bool isNeed = true, ParkFeeOrder order = null, string rightID = "", InsertXtdDiscountUseInfoModel insertModel = null)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse() { Code = 1 };
            string IDResult = string.Empty;
            result.Data = new RightsRuleModel();
            Tuple<GetStandardRightsResponse, string> resultR = new Tuple<GetStandardRightsResponse, string>(result, IDResult);

            string value = uid.ToString();
            string value_1 = plateNo;
            string prefix = "CBCheckDiscountUsedInfo" + type + "_" + prefixT;
            if (Cache.QualificationDiscountCache.Instance.LockTake(value, prefix, 1))
            {
                if (Cache.QualificationDiscountCache.Instance.LockTake(value_1, prefix, 1))
                {
                    try
                    {
                        // 车牌检测
                        var checkByPlate = await CheckByPlate(mallID, parkID, mobile, plateNo, setLog, (order == null ? "" : order.OrderTradeNo));
                        if (checkByPlate.Code != 1)
                        {
                            result.Data.IsShow = true;
                            result.Data.Status = false;
                            result.Data.ListTips = "该车牌已使用会员权益优惠";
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
                    catch (Exception ex)
                    {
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
        protected async Task<DiscountService.ContractModel.ResponseModel> CheckByPlate(long mallID, long parkID, string mobile, string plateNo, DZCommonRightSet config, string orderTradeNo)
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel() { Code = 1 };
            // 按哪类限制
            int dayLimitCount = config.CBMobileSet.DayLimitCount;
            int monthLimitCount = config.CBMobileSet.MonthLimitCount;

            DateTime now = DateTime.Now;
            DateTime startTime = DateTime.Now.Date;
            DateTime endTime = DateTime.Now.Date.AddDays(1).AddSeconds(-1);
          
            DateTime startTime_month = new DateTime(now.Year, now.Month, 1);
            DateTime endTime_month = startTime.AddMonths(1).AddSeconds(-1);
            // 排查车牌号
            var logListPlateNo = await jmRightUseInfoRepo.GetRecordLogList(mallID, parkID, "", plateNo, "", startTime_month, endTime_month, orderTradeNo: orderTradeNo, discountType: discountType);
            if (logListPlateNo?.Count > 0)
            {
                // 获取当天的记录
                var logDay = logListPlateNo.Where(x => x.CreateTime >= startTime && x.CreateTime <= endTime).ToList();
                if (logDay?.Count > 0)
                {
                    // 根据手机号排重，保留每组第一条记录（或指定记录）
                    var distinctByMobileDay = logDay
                        .GroupBy(x => x.Mobile) // 按手机号分组
                        .Select(group => group.First()) // 取每组第一条记录（可替换为 Last()/FirstOrDefault() 等）
                        .ToList(); // 转换为列表便于后续操作
                    if (distinctByMobileDay.Any(x => x.Mobile == mobile))
                    {
                        // 存在当前手机号的记录
                        return result;
                    }
                    if (distinctByMobileDay.Count >= dayLimitCount)
                    {
                        result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                        result.Message = $"车牌号({plateNo})当天已被（{distinctByMobileDay.Count}）手机号使用";
                        return result;
                    }
                }
                // 根据手机号排重，保留每组第一条记录（或指定记录）
                var distinctByMobileMonth = logListPlateNo
                    .GroupBy(x => x.Mobile) // 按手机号分组
                    .Select(group => group.First()) // 取每组第一条记录（可替换为 Last()/FirstOrDefault() 等）
                    .ToList(); // 转换为列表便于后续操作
                if (distinctByMobileMonth.Any(x => x.Mobile == mobile))
                {
                    // 存在当前手机号的记录
                    return result;
                }
                if (distinctByMobileMonth.Count >= monthLimitCount)
                {
                    result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                    result.Message = $"车牌号({plateNo})当月已被（{distinctByMobileMonth.Count}）手机号使用";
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
