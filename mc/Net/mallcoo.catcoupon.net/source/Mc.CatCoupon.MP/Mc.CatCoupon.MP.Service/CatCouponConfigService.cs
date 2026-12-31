using Mc.CatCoupon.ContractModel;
using Mc.CatCoupon.Entity;
using Mc.CatCoupon.MP.Repository;
using Mc.CatCoupon.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.CatCoupon.MP.Service
{
    /// <summary>
    /// 操作记录
    /// </summary>
    [DependencyIoc(typeof(CatCouponConfigService))]
    public class CatCouponConfigService
    {
        /// <summary>
        /// 猫管家操作记录仓储
        /// </summary>
        private CatCouponConfigRespository catCouponConfigAsync
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<CatCouponConfigRespository>(); }
        }

        public async Task<CatCouponConfig> GetByMallID(long mallID)
        {
            return await catCouponConfigAsync.Get(mallID);
        }

        /// <summary>
        /// 通过商场ID修改长效二维码天数
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="days">长效二维码天数</param>
        /// <returns></returns>
        public async Task ModifyQrCodeTime(long mallID, int days)
        {
            var config = await catCouponConfigAsync.Get(mallID);
            if (config == null)
            {
                var newConfig = new CatCouponConfig()
                {
                    MallID = mallID,
                    LongDayQRCode = days
                };
                await catCouponConfigAsync.AddQrCodeTime(newConfig);
            }
            else
            {
                await catCouponConfigAsync.ModifyQrCodeTime(mallID: mallID, days: days);
            }

        }



        #region 获取商场小程序

        /// <summary>
        /// 根据MallId获取商场小程序
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<MiniAppDetailModel>> GetMiniAppListByMallId(long mallId)
        {

            List<MiniAppDetailModel> result = new List<MiniAppDetailModel>();
            Mallcoo.LiteApp.Service.ContractModel.Std.DTO.GetWxMiniAppRequest request = new Mallcoo.LiteApp.Service.ContractModel.Std.DTO.GetWxMiniAppRequest()
            {
                MallID = mallId,
                IsPublish = true
            };
            //获取商场下的小程序
            var wxapplistResponse = await Mallcoo.LiteApp.API.Client.Std.LiteAppServiceClient.GetInstance.AcquireWxMiniAppListAsync(request);

            MiniAppDetailModel miniAppDetail = null;

            if (wxapplistResponse != null && wxapplistResponse.Code == Mallcoo.LiteApp.Code.Std.ApiReponseCode.Success && wxapplistResponse.Data.Count > 0)
            {
                foreach (var item in wxapplistResponse.Data)
                {
                    miniAppDetail = new MiniAppDetailModel();
                    miniAppDetail.AppID = item.AppID;
                    miniAppDetail.MiniId = item.MiniId;
                    miniAppDetail.Name = item.Name;
                    miniAppDetail.Version = item.Version;
                    result.Add(miniAppDetail);
                }
            }
            return result;
        }
        #endregion
    }
}
