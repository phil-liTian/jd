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
using Org.BouncyCastle.Asn1.Ocsp;
using RabbitMQ.Client.Framing.Impl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    public class DayLimitServiceBase : BaseDiscountService
    {
        private static DZCommonRightSetRepo dZCommonRightSetRepo = RepositoryContainer.Resolve<DZCommonRightSetRepo>();
        private static DiscountUseLogRepo discountUseLogRepo = RepositoryContainer.Resolve<DiscountUseLogRepo>();


        public async Task<DZCommonRightSet> getModel(long mallID, long parkID)
        {
            var model = await dZCommonRightSetRepo.GetAsync(x => x.MallID == mallID && x.ParkID == parkID);
            if (null == model)
            {
                return null;
            }
            if (model.DayLimitSets != null)
            {
                return model;
            }
            return null;
        }

        public async Task<DiscountUseLog> getDiscountUseLog(long mallID, long parkID, string plateNo, string type)
        {
            DateTime now = DateTime.Now;
            DateTime startTime = DateTime.Now.Date;
            DateTime endTime = DateTime.Now.Date.AddDays(1).AddSeconds(-1);
            var model = await discountUseLogRepo.GetDiscountUseLog(mallID, parkID, plateNo, startTime, endTime, type);
            return model;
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
        protected async Task<Tuple<GetStandardRightsResponse, string>> CheckDiscountInfo(long mallID, long parkID, string plateNo, double amount
            , DZCommonRightSet setLog, string mobile, string orderRecord, string prefixT = ""
            ,string type = "", bool isNeed = true, ParkFeeOrder order = null, string rightID = "")
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse() { Code = 1 };
            string IDResult = string.Empty;
            result.Data = new RightsRuleModel();
            Tuple<GetStandardRightsResponse, string> resultR = new Tuple<GetStandardRightsResponse, string>(result, IDResult);
            
            string value_1 = plateNo;
            string prefix = "DayLimitCheckDiscount" + "_" + mallID + "_" + parkID  + "_" + type;
            if (Cache.QualificationDiscountCache.Instance.LockTake(value_1, prefix, 1))
            {
                try
                {
                    int dayLimit = setLog.DayLimitSets.ProBonusAmount;
                    switch (type)
                    {
                        case "DayLimitBonusPro":
                            dayLimit = setLog.DayLimitSets.ProBonusAmount;
                            break;
                        case "DayLimitCoupon":
                            dayLimit = setLog.DayLimitSets.CouponAmount;
                            break;
                    }
                    // 上限校验
                    var plateDayLimit = await getDiscountUseLog(mallID, parkID, plateNo, type);
                    if (null != plateDayLimit)
                    {
                        dayLimit = Math.Max(dayLimit - plateDayLimit.Amount, 0);
                    }
                    // 进行操作
                    var res = await CheckByPlate(mallID, parkID, plateNo, type, (int)amount, plateDayLimit, dayLimit);
                    if (res.Code != 1)
                    {
                        result.Code = res.Code;
                        result.Message = res.Message;
                        return new Tuple<GetStandardRightsResponse, string>(result, IDResult);
                    }
                    if (order != null && null != res.Data)
                    {
                        IDResult = res.Data.ID;
                    }
                }
                catch (Exception ex)
                {
                    result.Code = Code.CodeEnum.Exception.GetValue();
                    result.Message = ex.Message;
                }
                finally
                {
                    Cache.QualificationDiscountCache.Instance.LockRelease(value_1, prefix);
                }
            }
            else
            {
                result.Code = Code.CodeEnum.ResourceNoEnough.GetValue();
                result.Message = $"该会员({plateNo})使用权益系统未分配";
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
        protected async Task<DiscountService.ContractModel.ResponseModel<DiscountUseLog>> CheckByPlate(long mallID, long parkID, string plateNo, string type, int amount, DiscountUseLog log, int upperAmount)
        {
            DiscountService.ContractModel.ResponseModel<DiscountUseLog> result = new DiscountService.ContractModel.ResponseModel<DiscountUseLog>() { Code = 1 };
            DateTime now = DateTime.Now;
            DateTime startTime = DateTime.Now.Date;
            DateTime endTime = DateTime.Now.Date.AddDays(1).AddSeconds(-1);
            // 判断是否超过
            if (amount > upperAmount)
            {
                result.Code = 1101;
                result.Data = log;
                return result;
            }
            if (null == log)
            {
                #region 添加记录
                log = new DiscountUseLog();
                log.MallID = mallID;
                log.ParkID = parkID;
                log.PlateNo = plateNo;
                log.Type = type;
                log.Amount = amount;
                log.CreateTime = DateTime.Now;
                log.UpdateTime = DateTime.Now;
                #endregion
                await discountUseLogRepo.InsertAsync(log);
            }
            else
            {
                log = await discountUseLogRepo.AddLogAmount(mallID, parkID, plateNo, startTime, endTime, type, amount);
            }
            result.Data = log;
            return result;
        }

        protected async Task RollBackAmount(string id, int amount)
        {
            if (!string.IsNullOrWhiteSpace(id) && amount > 0)
            {
                await discountUseLogRepo.ChangeLogAmount(id, amount);
            }
        }

        protected async Task RollBackAmount(long mallID, long parkID, string plateNo, string type, int amount, DateTime startTime, DateTime endTime)
        {
            if (amount > 0)
            {
                await discountUseLogRepo.AddLogAmount(mallID, parkID, plateNo, startTime, endTime, type, amount, true);
            }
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
