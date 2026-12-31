using CustomConsole.Util;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomConsole
{
    public class MarketingProductRelatedCouponTaskJ
    {
        public static async System.Threading.Tasks.Task ImportCoupons(string filePath, long mallid = 10658)
        {
            var data = ExcelHelper.ExcelToDataTable("Sheet1", filePath, true);
            foreach (DataRow row in data.Rows)
            {
                var userId = long.Parse(row[14].ToString());
                var vcode = row[8].ToString();
                var usedCouponRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCVIDetailByIDAndUserAsync(new GetCVIDetailByIDAndUserParam
                {
                    MallID = mallid,
                    UserID = userId,
                    VCode = vcode
                });
                
                if (usedCouponRes != null && usedCouponRes.Data != null)
                {
                    var usedCoupon = usedCouponRes.Data;
                    var useCoupon = new Mc.Custom.ClientApp.Service.ContractModel.Coupons.MQCouponUseNotifyRequest
                    {
                        MallType = "WYGroupCouponUse",
                        Data = new Mc.Custom.ClientApp.Service.ContractModel.Coupons.MQCouponUseNotifyModel
                        {
                            MallID = mallid,
                            UserID = userId,
                            CouponID = usedCoupon.ID,
                            CVRID= usedCoupon.CardVoucherRuleID,
                            Name = usedCoupon.Name,
                            OperatorMallID = mallid,
                            OperatorShopID = usedCoupon.OperatorShopID,
                            OperatorShopName = usedCoupon.OperatorShopName,
                            OperatorMallName = usedCoupon.OperatorMallName,
                            OperatorName = usedCoupon.OperatorName,
                            OperatorTime = usedCoupon.OperatorTime,
                            Type = usedCoupon.Type,
                            Verification = usedCoupon.Verification,
                            VerificationSource = usedCoupon.ApplyChannelList.FirstOrDefault(),
                            SendTime = usedCoupon.CreateTime,
                            VCode  = usedCoupon.VCode
                        }
                    };
                    await Mc.Custom.Client.APIClient.GetInstance.MQCouponUseNotify(useCoupon);
                    Console.WriteLine("同步成功-"+ vcode);
                }
                else
                {
                    Console.WriteLine("核销的券不存在");
                }
            }
        }
    }
}
