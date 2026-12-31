using Mc.CatCoupon.ContractModel;
using Mc.CatCoupon.Util;
using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using MongoDB.Driver;

namespace Mc.CatCoupon.MP.Service
{
    /// <summary>
    /// 卡券信息服务
    /// </summary>
    [DependencyIoc(typeof(CardVoucherInfoService))]
    public class CardVoucherInfoService
    {

        public async Task<Tuple<PutInCouponBatchModel, string>> InitPutIn(long mallID, long operatorID, string operatorName, List<CatCoupon.ContractModel.PutInCoupon> putInList )
        {
            try
            {
                var param = new PutInCouponsParam()
                {
                    MallID = mallID,
                    UserID = operatorID,
                    UserName = operatorName,
                    AddPutInCoupon = putInList.Select(x => ConvertData(x)).ToList()
                };

                var response = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(param);
                if (response != null && response.Code == Coupon.API.ClientCode.APIClientCode.Success && response.Data != null )
                {
                    return new Tuple<PutInCouponBatchModel, string>(response.Data, response.Message);
                }
            }
            catch (Exception ex)
            {
                Util.Log.Error("CardVoucherRuleService GetList 发生异常：" + ex.ToString());
            }
            return new Tuple<PutInCouponBatchModel, string>(null, ""); 
        }

        private PutInCouponEntity ConvertData(PutInCoupon putInCoupon)
        {
            return new PutInCouponEntity()
            {
                ID = putInCoupon.ID,
                CardVoucherRuleID = putInCoupon.CardVoucherRuleID,
                Type = (Mc.CouponCenter.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CouponCenter.Enum.CardVoucherType), ((int)putInCoupon.Type).ToString()),
                PutInChannelID = putInCoupon.PutInChannelID,
                StoreCount = putInCoupon.StoreCount,
                EPMaxGet = putInCoupon.EPMaxGet,
                IsEPMaxGetInfinite = putInCoupon.IsEPMaxGetInfinite,
                EDMaxGet = putInCoupon.EDMaxGet,
                IsEDMaxGetInfinite = putInCoupon.IsEDMaxGetInfinite,
                EPEDMaxGet = putInCoupon.EPEDMaxGet,
                IsEPEDMaxGetInfinite = putInCoupon.IsEPEDMaxGetInfinite,
                ThirdPartyID = putInCoupon.ThirdPartyID,
                ThirdPartyName = putInCoupon.ThirdPartyName,
                ThirdPartyItemID = putInCoupon.ThirdPartyItemID
            };
        }
    }
}