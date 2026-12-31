using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.CouponCenter.Enum;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Park.DiscountService.ContractModel;
using Mc.Promotion.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Task.Core.PromotionTask
{
    /// <summary>
    /// 公共使用
    /// </summary>
    public static class CommonService
    {
        /// <summary>
        /// 每次最多处理数量
        /// </summary>
        private const int maxCountPerTime = 50;
        /// <summary>
        /// 券使用权益
        /// </summary>
        private static CouponUseInfoRepository useCouponReop = RepositoryContainer.Resolve<CouponUseInfoRepository>();
        private static ActivityDiscountRefundRecordRepo discountRefundRecordRepo = RepositoryContainer.Resolve<ActivityDiscountRefundRecordRepo>();

        #region 回滚权益
        /// <summary>
        /// 回滚权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<RollbackStandardRightsResponse> RollbackDiscounts(PromotionOrder order)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse() { Code = 0 };

            /*try
            {
                if (!string.IsNullOrEmpty(order.OrderRecord) && !string.IsNullOrEmpty(order.OrderRightsID) && order.BenefitAmout > 0)
                {
                    var couponInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam>();
                    order.OrderRightsID.Split(',').ToList().ForEach(x => couponInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam() { MallID = order.MallID, VCode = x, CancelDesc = "业务流程失败撤销" }));
                    var couponPostResponse = await CouponRollBack(order.UserID, "活动优惠核心", CouponCenter.Enum.CouponChangeChannelV2.Activity, couponInfoList);
                    result.Code = couponPostResponse.Code;
                    result.Message = couponPostResponse.Message;

                    if (result.Code == 1)
                    {
                        order.OrderRightsID.Split(',').ToList().ForEach(x =>
                                useCouponReop.DeleteOneAsync(u => u.MallID == order.MallID && u.UID == order.UserID && u.CouponCode == x));
                    }
                }
            }
            catch (Exception ex)
            {
                result.Code = (int)Code.CodeEnum.TimeOut;
                result.Message = ex.Message;
            }*/
            try
            {
                var discountResult = await Park.DiscountCore.Client.ServiceClient.GetInstance.RollBackDiscounts(new Park.DiscountCore.ContractModel.RollBackDiscountRequest
                {
                    MallID = order.MallID,
                    BusiType = 3,
                    //BusiID = order.PromotionID.ToString(),
                    BusinessID = order.ID.ToString(),
                    UID = order.UserID
                });
                if (!(discountResult != null && discountResult.Code == 1 && discountResult.Data != null && discountResult.Data.IsSuc))
                {
                    await AddActivityDiscount(order);
                }
                else
                {
                    order.OrderRightsID.Split(',').ToList().ForEach(x =>
                            useCouponReop.DeleteOneAsync(u => u.MallID == order.MallID && u.UID == order.UserID && u.CouponCode == x));
                }
            }
            catch(Exception ex)
            {
                await AddActivityDiscount(order,desc:ex.Message);
            }

            return result;
        }
        #endregion

        #region 回滚券
        private static async Task<ResponseModel> CouponRollBack(long UID, string ChangePeople, CouponChangeChannelV2 couponChangeChannelV2
            , List<CouponInfo_CancelVerifiParam> couponInfoList, CouponChangePlatformV2 couponChangePlatformV2 = CouponChangePlatformV2.Web)
        {
            ResponseModel res = new ResponseModel();

            if (couponInfoList?.Count > 0)
            {
                if (couponInfoList.Count <= 50)
                {
                    var couponPostResponse = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelVerifi(new CancelVerifiParam()
                    {
                        ChangeChannel = couponChangeChannelV2,
                        ChangePlatform = couponChangePlatformV2,
                        ChangePeopleID = UID,
                        ChangePeople = ChangePeople,
                        CouponInfoList = couponInfoList,
                    });
                    res.Code = (int)couponPostResponse.Code;
                    res.Message = couponPostResponse.Message;
                }
                else
                {
                    var totalCount = couponInfoList.Count;
                    var count = totalCount / maxCountPerTime + (totalCount % maxCountPerTime == 0 ? 0 : 1);
                    bool isTrue = true;
                    StringBuilder sbString = new StringBuilder();
                    List<CouponInfo_CancelVerifiParam> hasSuc = new List<CouponInfo_CancelVerifiParam>();
                    for (int i = 1; i <= count && isTrue; i++)
                    {
                        var maxCount = Math.Min(maxCountPerTime, (totalCount - (i - 1) * maxCountPerTime));
                        var nList = couponInfoList.GetRange((i - 1) * maxCountPerTime, maxCount);
                        var tempRes = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelVerifi(new CancelVerifiParam()
                        {
                            ChangeChannel = couponChangeChannelV2,
                            ChangePlatform = couponChangePlatformV2,
                            ChangePeopleID = UID,
                            ChangePeople = ChangePeople,
                            CouponInfoList = nList,
                        });
                        if (tempRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            hasSuc.AddRange(nList);
                        }
                        else if (tempRes.Code == Coupon.API.ClientCode.APIClientCode.StateNotUseException)
                        {

                        }
                        else
                        {
                            isTrue = false;
                            sbString.AppendFormat($"{tempRes.Message}");
                        }
                    }

                    res.Code = isTrue ? 1 : -1;
                    res.Message = sbString.ToString();
                }
            }
            return res;
        }
        #endregion

        #region 增加记录
        private static async System.Threading.Tasks.Task AddActivityDiscount(PromotionOrder order, string desc = "")
        {
            await discountRefundRecordRepo.InsertAsync(new ActivityDiscountRefundRecord
            {
                MallID = order.MallID,
                BusiType = 3,
                PromotionID = order.PromotionID,
                OrderID = order.ID,
                UserID = order.UserID,
                TryCount = 3,
                RetryOverCount = 3,
                Desc = desc,
                Status = PromotionTaskStatus.Queue,
                CreateTime = DateTime.Now
            });
        }
        #endregion
    }
}
