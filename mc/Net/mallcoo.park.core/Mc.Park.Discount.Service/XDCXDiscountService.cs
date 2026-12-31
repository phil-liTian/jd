using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Service.Repository;

using Mc.Mall.Code;
using Mc.Park.Entity;
using MongoDB.Driver;
using Newtonsoft.Json.Linq;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 享道出行
    /// </summary>
    [ParameterCheck]
    public class XDCXDiscountService : BaseDiscountService, IDiscountService
    {
        private DZCommonRightSetRepo dzCommonRightSetRepo = RepositoryContainer.Resolve<DZCommonRightSetRepo>();
        private XDCXDiscountUseInfoRepo xdcxDiscountUseInfoRepo = RepositoryContainer.Resolve<XDCXDiscountUseInfoRepo>();

        public XDCXDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        /// <summary>
        /// 查询优惠 不可叠加券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;//享道出行用户专享权益
            result.Data.ShowType = 0;
            result.Data.Checked = true;

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.MallID == request.MallID);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }
            try
            {
                var useInfo = await xdcxDiscountUseInfoRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UID);
                if (useInfo == null)
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = CodeEnum.Fail.GetDesc() + "：优惠不存在";
                    return result;
                }
                if (useInfo.Status == Park.Enum.Status.Freezed)
                {
                    result.Data.IsShow = true;
                    result.Data.Status = false;
                    result.Data.ListTips = "您已享受过优惠了";
                    result.Data.RightsList.Add(new RightsModel());
                    result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                    result.Message = Code.CodeEnum.RightHasUsed.GetDesc();
                    return result;
                }
                if (useInfo.ExpireTime < DateTime.Now)
                {
                    result.Data.IsShow = false;
                    result.Data.Status = false;
                    result.Data.ListTips = "优惠已过期";
                    result.Data.RightsList.Add(new RightsModel());
                    result.Code = Code.CodeEnum.RightHasExpired.GetValue();
                    result.Message = Code.CodeEnum.RightHasExpired.GetDesc();
                    return result;
                }

                result.Data.IsShow = true;//展示

                RightsModel m = new RightsModel();
                m.OrderRecord = request.OrderRecord;
                m.RightsID = useInfo.ID;
                m.Amount = useInfo.Amount;
                m.Minutes = 0;
                m.RightsType = 0;
                m.RightsName = string.Format("停车专享{0}元优惠", (m.Amount / (double)100.0).ToString("0.##"));
                result.Data.RightsList.Add(m);
            }
            catch (Exception ex)
            {
                result.Data.IsShow = false;
                result.Data.Status = false;
                result.Data.ListTips = "系统异常暂无法为您提供优惠";
                return result;
            }
            return result;
        }

        /// <summary>
        /// 核销停车券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            ParkFeeOrder order = null;
            try
            {
                order = await parkFeeOrderRepo.GetAsync(x => x.ID == request.OrderId, readPreference: ReadPreference.PrimaryPreferred);
                if (order == null || order.ID == 0)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }

                string rightIds = request.RightID;
                double amount = request.Amount;
                int minutes = request.Minutes;
                if (string.IsNullOrEmpty(rightIds))
                {
                    var rightModel = GetRightsInfo(request.OrderRecord, order);
                    rightIds = rightModel.RightsID;
                    amount = rightModel.Amount;
                    minutes = rightModel.Minutes;
                }
                if (!string.IsNullOrWhiteSpace(rightIds) && (amount > 0 || minutes > 0))
                {
                    var useInfo = await xdcxDiscountUseInfoRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UID);
                    if (useInfo == null || useInfo.ID != rightIds)
                    {
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = "优惠不存在";
                    }
                    else if (useInfo.Status == Park.Enum.Status.Freezed || useInfo.ExpireTime < DateTime.Now)
                    {
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = "优惠已使用或已过期";
                    }
                    else
                    {
                        useInfo.Status = Park.Enum.Status.Freezed;
                        useInfo.UpdateTime = DateTime.Now;
                        await xdcxDiscountUseInfoRepo.UpdateOneAsync(x => x.ID == useInfo.ID, useInfo);
                    }
                    //await xdcxDiscountUseInfoRepo.FindOneAndUpdateAsync(u => u.MallID == order.MallID && u.UID == order.UID && u.ID == rightIds,
                    //    u => u.Set(y => y.Status, Park.Enum.Status.Freezed).Set(y => y.UpdateTime, DateTime.Now));
                }
                else
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = $"订单优惠项{request.OrderRecord}为空";
                    return result;
                }
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 回滚停车券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();
            ParkFeeOrder order = null;
            try
            {
                order = await parkFeeOrderRepo.GetAsync(request.OrderId);
                if (order == null)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }

                var rightModel = GetRightsInfo(request.OrderRecord, order);
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID) && (rightModel.Amount > 0 || rightModel.Minutes > 0))
                {
                    var useInfo = await xdcxDiscountUseInfoRepo.GetAsync(x => x.MallID == order.MallID && x.UID == order.UID);
                    if (useInfo == null || useInfo.ID != rightModel.RightsID)
                    {
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = "优惠不存在";
                    }
                    else if (useInfo.Status == Park.Enum.Status.Normal || useInfo.ExpireTime < DateTime.Now)
                    {
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = "优惠已使用或已过期";
                    }
                    else
                    {
                        useInfo.Status = Park.Enum.Status.Normal;
                        useInfo.UpdateTime = DateTime.Now;
                        await xdcxDiscountUseInfoRepo.UpdateOneAsync(x => x.ID == useInfo.ID, useInfo);
                    }
                    //await xdcxDiscountUseInfoRepo.FindOneAndUpdateAsync(u => u.MallID == order.MallID && u.UID == order.UID && u.ID == rightModel.RightsID,
                    //    u => u.Set(y => y.Status, Park.Enum.Status.Normal).Set(y => y.UpdateTime, DateTime.Now));
                }
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }
            return result;
        }
    }
}
