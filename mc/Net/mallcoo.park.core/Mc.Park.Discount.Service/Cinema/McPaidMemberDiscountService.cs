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
    /// 影院 付费会员权益
    /// </summary>
    //[ParameterCheck(false)]
    public class McPaidMemberDiscountService : CinemaServiceBase, IDiscountService
    {
        public McPaidMemberDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;

            if (request.BuyCount <= 0 || request.UID <= 0 || (string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.Mobile)))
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
            if (cinemaDiscount.MemberAllowance == null || cinemaDiscount.MemberAllowance.DiscountType.GetValue() < 1)
            {
                result.Code = CodeEnum.CinemaDiscountNotExist.GetValue();
                result.Message = "付费会员补贴未配置";
                return result;
            }
            if (cinemaDiscount.MemberAllowance.RemainPrize <= 0)
            {
                result.Code = CodeEnum.CinemaDiscountNotExist.GetValue();
                result.Message = "付费会员补贴剩余预算不足";
                return result;
            }

            if (cinemaDiscount.MemberAllowance.IsDeadline && cinemaDiscount.MemberAllowance.StartTime.HasValue && cinemaDiscount.MemberAllowance.EndTime.HasValue)
            {
                if (DateTime.Now < cinemaDiscount.MemberAllowance.StartTime.Value)
                {
                    result.Code = CodeEnum.CinemaDiscountNotExist.GetValue();
                    result.Message = "付费会员补贴优惠未开始";
                    return result;
                }
                if (DateTime.Now > cinemaDiscount.MemberAllowance.EndTime.Value)
                {
                    result.Code = CodeEnum.CinemaDiscountNotExist.GetValue();
                    result.Message = "付费会员补贴优惠已结束";
                    return result;
                }
            }
            //if (cinemaDiscount.MemberAllowanceIsOpen)
            //{
            int amount = 0;
            long count = 0;
            if (cinemaDiscount.MemberAllowance.DiscountType == Mc.Cinema.Enum.DiscountType.Single)
            {
                if (cinemaDiscount.UsedTimesDaily > 0)
                {
                    count = await paidMemberAllowanceUseInfoRepo.GetCount(request.MallID, cinemaConfig.ShopID, request.UID, DateTime.Now.ToString("yyyy-MM-dd"));
                    if (count >= cinemaDiscount.UsedTimesDaily)
                    {
                        result.Code = CodeEnum.RightHasUsed.GetValue();
                        result.Message = CodeEnum.RightHasUsed.GetDesc() + ":单日次数";
                        return result;
                    }
                }
                if (cinemaDiscount.UsedTimesMonthly > 0)
                {
                    count = await paidMemberAllowanceUseInfoRepo.GetCount(request.MallID, cinemaConfig.ShopID, request.UID, null, DateTime.Now.ToString("yyyy-MM"));
                    if (count >= cinemaDiscount.UsedTimesMonthly)
                    {
                        result.Code = CodeEnum.RightHasUsed.GetValue();
                        result.Message = CodeEnum.RightHasUsed.GetDesc() + ":当月次数";
                        return result;
                    }
                }
                amount = (int)cinemaDiscount.PaidMemberDiscount;
                if (cinemaDiscount.MemberAllowance.RemainPrize < amount)
                {
                    result.Data.IsShow = false;
                    result.Code = CodeEnum.CinemaDiscountNotExist.GetValue();
                    result.Message = "付费会员补贴剩余预算不足";
                    return result;
                }
            }
            else
            {
                count = await discountPaidMemberAllowanceUseInfoRepo.GetCount(request.MallID, cinemaConfig.ShopID);
                if (count+request.BuyCount > cinemaDiscount.TicketDiscountNumber)
                {
                    result.Code = CodeEnum.RightHasUsed.GetValue();
                    result.Message = CodeEnum.RightHasUsed.GetDesc() + ":总次数";
                    return result;
                }
                int limit = (cinemaDiscount.TicketDiscountNumber - (int)count) < cinemaDiscount.MemberAllowance.UserDiscountNumber
                    ? (cinemaDiscount.TicketDiscountNumber - (int)count)
                    : cinemaDiscount.MemberAllowance.UserDiscountNumber;

                if (limit >= 0 && limit < request.BuyCount)
                    amount = (int)cinemaDiscount.PaidMemberDiscount * limit;
                else
                {
                    amount = (int)cinemaDiscount.PaidMemberDiscount * request.BuyCount;
                }
                if (cinemaDiscount.MemberAllowance.RemainPrize < amount)
                {
                    result.Data.IsShow = false;
                    result.Code = CodeEnum.CinemaDiscountNotExist.GetValue();
                    result.Message = "付费会员补贴剩余预算不足";
                    return result;
                }
            }
            //var card = cinemaDiscount.MemberAllowance.MemberGradeAllowance.FirstOrDefault(x => x.MemberLevel == request.CardTitle);
            //if (card == null)
            //{
            //    result.Code = Code.CodeEnum.RightConfigNotExsit.GetValue();
            //    result.Message = Code.CodeEnum.RightConfigNotExsit.GetDesc();
            //    return result;
            //}
            var paidMemberInfo = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUIDAsync(new MemberPro.ContractModel.Service.V1.MemberPlus.GetInfoByUIDRequest()
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (paidMemberInfo.Code == 1 && paidMemberInfo.Data != null && paidMemberInfo.Data.MemberPlusStatus == MemberPro.Code.Common.MemberPlusStatusC.Take_Effect)
            {
                RightsModel m = new RightsModel();
                m.OrderRecord = request.OrderRecord;
                m.RightsID = Guid.NewGuid().ToString("N");
                m.Amount = amount;
                m.RightsType = 0;
                m.RightsName = $"付费会员可享受优惠{(m.Amount / (double)100.0).ToString("0.##")}元";
                result.Data.RightsList.Add(m);

                result.Data.ShowType = 0;
                result.Data.IsShow = true;//展示
                result.Data.Status = result.Data.RightsList.Count > 0;
            }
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
                if (cinemaDiscount.MemberAllowance.DiscountType == Cinema.Enum.DiscountType.Ticket)
                {
                    var count = await discountPaidMemberAllowanceUseInfoRepo.GetCount(order.MallID, order.ShopID);
                    if (count+order.BuyCount > cinemaDiscount.TicketDiscountNumber)
                    {
                        result.Code = CodeEnum.RightHasUsed.GetValue();
                        result.Message = CodeEnum.RightHasUsed.GetDesc() + ":总次数";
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
                    var isSuccess = await cinemaDiscountRepo.ModifyMemberAllowance(mallID: order.MallID, shopID: order.ShopID, amount: -(long)amount);
                    if (!isSuccess)
                    {
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = "常规补贴剩余预算不足";
                        return result;
                    }
                    await paidMemberAllowanceUseInfoRepo.InsertAsync(new PaidMemberAllowanceUseInfo(order.MallID, order.ShopID, order.UID, order.Mobile, (decimal)amount, rightIds,buyCount:order.BuyCount));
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

                var rightModel = GetRightsInfo(request.OrderRecord, order);
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID) && (rightModel.Amount > 0 || rightModel.Minutes > 0))
                {
                    await paidMemberAllowanceUseInfoRepo.DeleteOneAsync(u => u.MallID == order.MallID && u.UID == order.UID && u.ShopID == order.ShopID && u.RightsID == rightModel.RightsID);
                    await cinemaDiscountRepo.ModifyMemberAllowance(mallID: order.MallID, shopID: order.ShopID, amount: (long)rightModel.Amount);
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
