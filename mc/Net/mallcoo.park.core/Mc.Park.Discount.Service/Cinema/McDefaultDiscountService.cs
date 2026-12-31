using Mc.Cinema.Entity;
using Mc.ClientUser.Service.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;
using Mc.Park.ThirdParty;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 影院 常规权益
    /// </summary>
    //[ParameterCheck(false)]
    public class McDefaultDiscountService : CinemaServiceBase, IDiscountService
    {
        public McDefaultDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;

            if (request.BuyCount <= 0 || request.UID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var cinemaConfig = await cinemaConfigRepo.GetAsync(x => x.MallID == request.MallID && x.ShopID == request.ShopID && x.OpenStatus == Cinema.Enum.CinemaOpenStatus.Normal);
            if (cinemaConfig == null)
            {
                result.Code = CodeEnum.CinemaConfigNotExist.GetValue();
                result.Message = CodeEnum.CinemaConfigNotExist.GetDesc();
                return result;
            }
            var cinemaDiscount = await cinemaDiscountRepo.GetAsync(x => x.MallID == request.MallID && x.ShopID == request.ShopID);
            if (cinemaDiscount == null)
            {
                result.Code = CodeEnum.CinemaDiscountNotExist.GetValue();
                result.Message = CodeEnum.CinemaDiscountNotExist.GetDesc();
                return result;
            }
            if (cinemaDiscount.DefaultAllowance == null || cinemaDiscount.DefaultAllowance.DiscountType.GetValue() < 1)
            {
                result.Code = CodeEnum.CinemaDiscountNotExist.GetValue();
                result.Message = "常规补贴未配置";
                return result;
            }
            if (cinemaDiscount.DefaultAllowance.RemainPrize <= 0)
            {
                result.Code = CodeEnum.CinemaDiscountNotExist.GetValue();
                result.Message = "常规补贴剩余预算不足";
                return result;
            }

            if (cinemaDiscount.DefaultAllowance.IsDeadline && cinemaDiscount.DefaultAllowance.StartTime.HasValue && cinemaDiscount.DefaultAllowance.EndTime.HasValue)
            {
                if (DateTime.Now < cinemaDiscount.DefaultAllowance.StartTime.Value)
                {
                    result.Code = CodeEnum.CinemaDiscountNotExist.GetValue();
                    result.Message = "常规补贴优惠未开始";
                    return result;
                }
                if (DateTime.Now > cinemaDiscount.DefaultAllowance.EndTime.Value)
                {
                    result.Code = CodeEnum.CinemaDiscountNotExist.GetValue();
                    result.Message = "常规补贴优惠已结束";
                    return result;
                }
            }
            //if (!string.IsNullOrEmpty(cinemaDiscount.DefaultAllowance.Desc))
            //    result.Data.RuleName = cinemaDiscount.DefaultAllowance.Desc;

            //if (cinemaDiscount.DefaultAllowanceIsOpen)
            //{
            int amount = 0;
            long count = 0;
            if (cinemaDiscount.DefaultAllowance.DiscountType == Mc.Cinema.Enum.DiscountType.Single)
            {
                if (cinemaDiscount.DefaultAllowance.UsedTimesDaily > 0)
                {
                    count = await defaultAllowanceUseInfoRepo.GetCount(request.MallID, cinemaConfig.ShopID, request.UID, DateTime.Now.ToString("yyyy-MM-dd"));
                    if (count >= cinemaDiscount.DefaultAllowance.UsedTimesDaily)
                    {
                        result.Code = CodeEnum.RightHasUsed.GetValue();
                        result.Message = CodeEnum.RightHasUsed.GetDesc() + ":当日次数";
                        return result;
                    }
                }
                if (cinemaDiscount.DefaultAllowance.UsedTimesMonthly > 0)
                {
                    count = await defaultAllowanceUseInfoRepo.GetCount(request.MallID, cinemaConfig.ShopID, request.UID, null, DateTime.Now.ToString("yyyy-MM"));
                    if (count >= cinemaDiscount.DefaultAllowance.UsedTimesMonthly)
                    {
                        result.Code = CodeEnum.RightHasUsed.GetValue();
                        result.Message = CodeEnum.RightHasUsed.GetDesc() + ":当月次数";
                        return result;
                    }
                }
                amount = (int)cinemaDiscount.DefaultAllowance.Discount;
                if (cinemaDiscount.DefaultAllowance.RemainPrize < amount)
                {
                    result.Code = CodeEnum.CinemaDiscountNotExist.GetValue();
                    result.Message = "常规补贴剩余预算不足";
                    return result;
                }
            }
            else
            {
                count = await defaultAllowanceUseInfoRepo.GetCount(request.MallID, cinemaConfig.ShopID);
                if (count >= cinemaDiscount.DefaultAllowance.TicketDiscountNumber)
                {
                    result.Code = CodeEnum.RightHasUsed.GetValue();
                    result.Message = CodeEnum.RightHasUsed.GetDesc() + ":总次数";
                    return result;
                }
                //if (cinemaDiscount.DefaultAllowance.UserDiscountNumber > request.BuyCount)
                //    amount = (int)cinemaDiscount.DefaultAllowance.Discount * request.BuyCount;
                //else
                //    amount = (int)cinemaDiscount.DefaultAllowance.Discount * cinemaDiscount.DefaultAllowance.UserDiscountNumber;

                int limit = (cinemaDiscount.DefaultAllowance.TicketDiscountNumber - (int)count) < cinemaDiscount.DefaultAllowance.UserDiscountNumber
                ? (cinemaDiscount.DefaultAllowance.TicketDiscountNumber - (int)count)
                : cinemaDiscount.DefaultAllowance.UserDiscountNumber;

                if (limit >= 0 && limit < request.BuyCount)
                    amount = (int)cinemaDiscount.DefaultAllowance.Discount * limit;
                else
                {
                    amount = (int)cinemaDiscount.DefaultAllowance.Discount * request.BuyCount;
                }
                if (cinemaDiscount.DefaultAllowance.RemainPrize < amount)
                {
                    result.Data.IsShow = false;
                    result.Code = CodeEnum.CinemaDiscountNotExist.GetValue();
                    result.Message = "常规补贴剩余预算不足";
                    return result;
                }
            }

            RightsModel m = new RightsModel();
            m.OrderRecord = request.OrderRecord;
            m.RightsID = Guid.NewGuid().ToString("N");
            m.Amount = amount;
            m.RightsType = 0;
            m.RightsName = $"购票可享受优惠{(m.Amount / (double)100.0).ToString("0.##")}元";
            result.Data.RightsList.Add(m);
            //}

            result.Data.ShowType = 0;
            result.Data.IsShow = true;//展示
            result.Data.Status = result.Data.RightsList.Count > 0;
            return result;
        }

        /// <summary>
        /// 核销积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            CinemaOrder order = null;
            try
            {
                order = await cinemaOrderRepo.GetAsync(x => x.ID == request.OrderId, readPreference: ReadPreference.PrimaryPreferred);
                if (order == null || order.ID == 0)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }
                var cinemaDiscount = await cinemaDiscountRepo.GetAsync(x => x.MallID == request.MallID && x.ShopID == order.ShopID);
                if (cinemaDiscount == null)
                {
                    result.Code = CodeEnum.CinemaDiscountNotExist.GetValue();
                    result.Message = CodeEnum.CinemaDiscountNotExist.GetDesc();
                    return result;
                }
                if (cinemaDiscount.DefaultAllowance.DiscountType == Cinema.Enum.DiscountType.Ticket)
                {
                    var count = await defaultAllowanceUseInfoRepo.GetCount(request.MallID, cinemaDiscount.ShopID);
                    if (count >= cinemaDiscount.DefaultAllowance.TicketDiscountNumber)
                    {
                        result.Code = CodeEnum.DiscountCountBeyond.GetValue();
                        result.Message = CodeEnum.DiscountCountBeyond.GetDesc() + ":发放优惠票数";
                        return result;
                    }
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
                    var isSuccess = await cinemaDiscountRepo.ModifyDefaultAllowance(mallID: order.MallID, shopID: order.ShopID, amount: -(long)amount);
                    if (!isSuccess)
                    {
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = "常规补贴剩余预算不足";
                        return result;
                    }
                    await defaultAllowanceUseInfoRepo.InsertAsync(new DefaultAllowanceUseInfo(order.MallID, order.ShopID, order.UID, order.Mobile, (decimal)amount, rightIds));

                    await Insert_Budget(mallid: order.MallID, shopid: order.ShopID, cinemaID: order.CinemaID, useType: 4,
                                            adjustmentAmount: -(long)amount, creatorID: 0, creator: "use");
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
        /// 回滚积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();
            CinemaOrder order = null;
            try
            {
                order = await cinemaOrderRepo.GetAsync(request.OrderId);
                if (order == null)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }
                var cinemaDiscount = await cinemaDiscountRepo.GetAsync(x => x.MallID == order.MallID && x.ShopID == order.ShopID);
                if (cinemaDiscount.DefaultAllowance.DiscountType == Cinema.Enum.DiscountType.Ticket)
                {
                    var count = await defaultAllowanceUseInfoRepo.GetCount(request.MallID, cinemaDiscount.ShopID);
                    if (count >= cinemaDiscount.DefaultAllowance.TicketDiscountNumber)
                    {
                        result.Code = CodeEnum.DiscountCountBeyond.GetValue();
                        result.Message = CodeEnum.DiscountCountBeyond.GetDesc() + ":发放优惠票数";
                        return result;
                    }
                }

                var rightModel = GetRightsInfo(request.OrderRecord, order);
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID) && (rightModel.Amount > 0 || rightModel.Minutes > 0))
                {
                    await defaultAllowanceUseInfoRepo.DeleteOneAsync(u => u.MallID == order.MallID && u.UID == order.UID && u.ShopID == order.ShopID && u.RightsID == rightModel.RightsID);
                    await cinemaDiscountRepo.ModifyDefaultAllowance(mallID: order.MallID, shopID: order.ShopID, amount: (long)rightModel.Amount);
                    await Insert_Budget(mallid: order.MallID, shopid: order.ShopID, cinemaID: order.CinemaID, useType: 4,
                                            adjustmentAmount: (long)rightModel.Amount, creatorID: 0, creator: "use");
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
