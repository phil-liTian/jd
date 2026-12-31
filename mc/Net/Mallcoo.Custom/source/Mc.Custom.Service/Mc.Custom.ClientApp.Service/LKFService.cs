using Mc.Custom.ClientApp.Service.ContractModel.LKF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Mc.Mall.Code;

namespace Mc.Custom.ClientApp.Service
{
    public class LKFService
    {
        public async static Task<QueryConsumeResponse> QueryConsume(QueryConsumeRequest request)
        {
            var result = new QueryConsumeResponse();
            var mallCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = request.UID
            });

            if (mallCard.Code == (int)CodeEnum.Success)
            {
                //GetSaleList（会员编号，开始时间，结束时间）【时间格式 yyyy-MM-dd】
                var anyResult = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(request.MallID, "GetSaleList", new List<string>()
                {
                    mallCard.Data.RefID,
                    request.ConsumeStartTime,
                    request.ConsumeEndTime
                }));

                if (anyResult.m == 1)
                {
                    var res = JsonConvert.DeserializeAnonymousType(anyResult.d, new { GetVipSaleItemResult = false, Msg = "", VipSaleItems = new { VipSaleItem = new List<VipSaleItem>() } });
                    result.Data = res.VipSaleItems.VipSaleItem;
                }
                else
                {
                    result.Code = 0;
                    result.Message = anyResult._e;
                }
            }
            else
            {
                result.Code = mallCard.Code;
                result.Message = mallCard.Message;
            }
            return result;
        }

        public async static Task<EntityCouponResponse> EntityCoupon(EntityCouponRequest request)
        {
            var result = new EntityCouponResponse();

            var mallCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = request.UID
            });

            if (mallCard.Code == (int)CodeEnum.Success)
            {
                //GetMemberCoupon（会员编号）
                var anyResult = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(request.MallID, "GetMemberCoupon", new List<string>()
                {
                    mallCard.Data.RefID
                }));

                if (anyResult.m == 1)
                {
                    var res = JsonConvert.DeserializeAnonymousType(anyResult.d, new { VipId = "", VipCode = "", Coupons = new { Coupon = new List<ContractModel.LKF.EntityCouponModel>() } });
                    result.Data = res.Coupons.Coupon;
                }
                else
                {
                    result.Code = 0;
                    result.Message = anyResult._e;
                }
            }
            else
            {
                result.Code = mallCard.Code;
                result.Message = mallCard.Message;
            }
            return result;
        }
    }
}
