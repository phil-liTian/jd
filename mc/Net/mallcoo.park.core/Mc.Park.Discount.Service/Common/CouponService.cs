using Mc.Coupon.API.ClientCode;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.CouponCenter.Enum;
using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel;
using Nest;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    public class CouponService
    {
        /// <summary>
        /// 每次最多处理数量
        /// </summary>
        private const int maxCountPerTime = 50;
        private const int pageSize = 200;

        public static async Task<ResponseModel> CouponRollBack(long UID, string ChangePeople, CouponChangeChannelV2 couponChangeChannelV2
            , List<CouponInfo_CancelVerifiParam> couponInfoList, CouponChangePlatformV2 couponChangePlatformV2 = CouponChangePlatformV2.Web)
        {
            ResponseModel res = new ResponseModel();

            if (couponInfoList?.Count > 0)
            {
                if (couponInfoList.Count <= 50)
                {
                    var couponPostResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelVerifi(new CancelVerifiParam()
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
                        var tempRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelVerifi(new CancelVerifiParam()
                        {
                            ChangeChannel = couponChangeChannelV2,
                            ChangePlatform = couponChangePlatformV2,
                            ChangePeopleID = UID,
                            ChangePeople = ChangePeople,
                            CouponInfoList = nList,
                        });
                        if (tempRes.Code == APIClientCode.Success)
                        {
                            hasSuc.AddRange(nList);
                        }
                        else if (tempRes.Code == APIClientCode.StateNotUseException)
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

        /// <summary>
        /// 已选券相关信息验证
        /// 类型，金额，时长，用户信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="vcodeList"></param>
        /// <param name="amount"></param>
        /// <param name="minutes"></param>
        /// <returns></returns>
        public static async Task<DeductStandardRightsResponse> CheckCouponInfo(long mallID, long uid, List<string> vcodeList
            , double amount, long minutes, bool checkRule = false, List<string> ruleList = null)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse() { Code = -1 };

            // 通过券码获取对应信息
            // 检查类型，金额，时长，用户信息
            try
            {
                var couponList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(new GetMyCouponListParam()
                {
                    MallID = mallID,
                    UserID = uid,
                    VCodeList = vcodeList,
                    MinID = 0,
                    PageSize = pageSize
                });
                if (couponList.Code == Coupon.API.ClientCode.APIClientCode.Failure || (couponList.Code == Coupon.API.ClientCode.APIClientCode.Success && couponList.Data == null))
                {
                    result.Code = Coupon.API.ClientCode.APIClientCode.Failure.GetValue();
                    result.Message = "失败";
                    return result;
                }
                //
                var couponDataList = couponList.Data;
                if (couponDataList.Count != vcodeList.Count)
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = "核销失败-2";
                    return result;
                }
                #region 检查券模板
                if (checkRule)
                {
                    if (ruleList?.Count > 0) 
                    {
                        var selectedRule = couponDataList.Select(x => x.RuleNo).ToList();
                        var unionResult = ruleList.Union(selectedRule).ToList();
                        if (unionResult.Count != ruleList.Count) 
                        {
                            // 检查模板，存在非模板的券码则失败
                            result.Code = CodeEnum.Fail.GetValue();
                            result.Message = "核销失败-5";
                            return result;
                        }
                    }
                    else
                    {
                        // 检查模板，可用模板传入为空
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = "核销失败-4";
                        return result;
                    }
                }
                #endregion
                double totalAmount = 0;
                long totalMunite = 0;
                for (int i = 0; i < couponDataList.Count; i++)
                {
                    var item = couponDataList[i];
                    if (item.Type != CouponCenter.Enum.CardVoucherType.ParkingTicket)
                    {
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = "核销失败-1";
                        return result;
                    }
                    if (item.InsteadMoney > 0)
                    {
                        totalAmount = totalAmount + Math.Round(item.InsteadMoney * 100);
                    }
                    else
                    {
                        totalMunite = totalMunite + item.InsteadTime;
                    }
                }
                if (totalAmount != amount || totalMunite != minutes)
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = "核销失败-3";
                    return result;
                }
                result.Code = 1;
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = ex.Message;
                return result;
            }
            finally
            {
                try
                {
                    if (result.Code != 1)
                    {
                        Mallcoo.Extensions.NLogFactory.Instance.Warn($"[CouponService-CheckCouponInfo]{result.Message}|{mallID}|{uid}|{(vcodeList?.Count > 0 ? String.Join(", ", vcodeList) : "")}");
                    }
                }
                catch { }
            }
            return result;
        }

    }
}
