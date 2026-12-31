using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static MongoDB.Driver.WriteConcern;

namespace Mc.Park.Discount.Service
{
    // 积分和券，任意使用算次数。两者被同一设置限制
    public class PlateNoOrderServiceBase : BaseDiscountService
    {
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

            string value_1 = plateNo;
            string prefix = "PlateNoOrderCheckUsedInfo" + type + "_" + prefixT;
            if (LockTakeWait(prefix, value_1, 1))
            {
                try
                {
                    if (isNeed)
                    {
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
                    Cache.QualificationDiscountCache.Instance.LockRelease(value_1, prefix);
                }
            }
            else
            {
                result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                result.Message = $"该会员({plateNo})使用权益系统未分配";
            }

            return new Tuple<GetStandardRightsResponse, string>(result, IDResult);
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
                //查询该车牌当天的优惠使用记录
                var useInfoList = await dzDiscountUseInfoRepo.GetRecordList(mallID, parkID, 0, plateNo, orderID: orderID);
                var plateNoInfoList = useInfoList.GroupBy(n => n.OrderID).ToList();
                if (plateNoInfoList.Count >= config.UsedPlateNoDailyLimit)
                {
                    result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                    result.Message = $"该车牌每日权益抵扣次数已达使用上限";
                    return result;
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
