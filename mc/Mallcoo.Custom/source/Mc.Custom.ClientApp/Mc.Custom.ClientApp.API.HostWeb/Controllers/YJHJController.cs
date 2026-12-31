using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.YJHJ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// ///宜家荟聚
    /// </summary>
    public class YJHJController : BaseApiController
    {
        private YJHJService yjhjService => new YJHJService();

        /// <summary>
        /// 获取开票列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<InvoiceSearchResponse> GetInvoiceList(InvoiceSearchRequest request)
        {
            var res = await yjhjService.GetInvoiceList(request);
            return res;
        }


        #region 荟聚 北京荟聚-停车场权益使用限制定制开发

        /// <summary>
        /// 查询 车辆可享受会员权益优惠(开发平台接口使用)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PlatePromotionResponse> GetPromotionByPlateNoForOpen(PlatePromotionRequest request)
        {
            var res = await yjhjService.GetPromotionByPlateNoForOpen(request);
            return res;
        }

        /// <summary>
        /// 查询 车辆可享受会员权益优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        //[CheckUserToken]
        public async Task<Park.DiscountService.ContractModel.GetStandardRightsResponse> GetPromotionByPlateNo(Park.DiscountService.ContractModel.GetStandardRightsRequest request)
        {
            //request.UID = UID;
            var res = await yjhjService.GetPromotionByPlateNo(request, false);
            return res;
        }

        /// <summary>
        /// 核销 会员权益优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Park.DiscountService.ContractModel.DeductStandardRightsResponse> UsePromotionByRightID(Park.DiscountService.ContractModel.DeductStandardRightsRequest request)
        {
            var res = await yjhjService.UsePromotionByPlateNo(request, false);
            return res;
        }


        /// <summary>
        /// 查询 车辆节假日可享受会员权益优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        //[CheckUserToken]
        public async Task<Park.DiscountService.ContractModel.GetStandardRightsResponse> GetHolidayPromotionByPlateNo(Park.DiscountService.ContractModel.GetStandardRightsRequest request)
        {
            //request.UID = UID;
            var res = await yjhjService.GetPromotionByPlateNo(request, true);
            return res;
        }



        /// <summary>
        /// 核销 节假日会员权益优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Park.DiscountService.ContractModel.DeductStandardRightsResponse> UseHolidayPromotionByRightID(Park.DiscountService.ContractModel.DeductStandardRightsRequest request)
        {
            var res = await yjhjService.UsePromotionByPlateNo(request, true);
            return res;
        }

        /// <summary>
        /// 回滚 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Park.DiscountService.ContractModel.RollbackStandardRightsResponse> CancelUsePromotionByRightID(Park.DiscountService.ContractModel.RollbackStandardRightsRequest request)
        {
            var res = await yjhjService.CancelUsePromotionByPlateNo(request);
            return res;
        }

        #endregion

        #region 荟聚 北京荟聚-停车场权益使用限制定制开发 V2 【定制后台版本】
        /// <summary>
        /// 查询 车辆可享受会员权益优惠 V2
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        //[CheckUserToken]
        public async Task<Park.DiscountService.ContractModel.GetStandardRightsResponse> GetPromotionByPlateNoV2(Park.DiscountService.ContractModel.GetStandardRightsRequest request)
        {
            //request.UID = UID;
            var res = await yjhjService.GetPromotionByPlateNoV2(request);
            return res;
        }

        /// <summary>
        /// 核销 会员权益优惠  V2
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Park.DiscountService.ContractModel.DeductStandardRightsResponse> UsePromotionByRightIDV2(Park.DiscountService.ContractModel.DeductStandardRightsRequest request)
        {
            var res = await yjhjService.UsePromotionByPlateNoV2(request);
            return res;
        }
        #endregion



        #region 宜家荟聚双会员

        public async Task<ResponseModel<BindMallCardResponse>> BindMallCard(BindMallCardRequest request)
        {
            return await yjhjService.BindMallCard(request);
        }
        public async Task<ResponseModel<bool>> UnBindMallCard(UnBindMallCardRequest request)
        {
            return await GetResult2(yjhjService.UnBindMallCard, request);
        }

        /// <summary>
        /// 猫酷发起绑定宜家双会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        public async Task<ResponseModel<bool>> BingYJMemberCard(BindUnBindYJMemberCardRequest request)
        {
            return await GetResult2(yjhjService.BingYJMemberCard, request);
        }
        public async Task<ResponseModel<bool>> BingYJMemberCardOpen(BindUnBindYJMemberCardRequest request)
        {
            return await GetResult2(yjhjService.BingYJMemberCard, request);
        }

        /// <summary>
        /// 猫酷发起解绑宜家双会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        public async Task<ResponseModel<bool>> UnBingYJMemberCard(BindUnBindYJMemberCardRequest request)
        {
            return await GetResult2(yjhjService.UnBingYJMemberCard, request);
        }
        public async Task<ResponseModel<bool>> UnBingYJMemberCardOpen(BindUnBindYJMemberCardRequest request)
        {
            return await GetResult2(yjhjService.UnBingYJMemberCard, request);
        }

        public async Task<bool> RefreshChangeDoubleCardLog(RefreshChangeDoubleCardLogRequest request)
        {
            return await yjhjService.RefreshChangeDoubleCardLog(request);
        }

        public async Task<bool> RefreshChangeDoubleCardLogAppInfo(BindUnBindYJMemberCardRequest request)
        {
            return await yjhjService.RefreshChangeDoubleCardLogAppInfo(request);
        }

        /// <summary>
        /// 当前用户是否是双会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        public async Task<ResponseModel<string>> IsDoubleMember(BaseMallIdUIDRequest request)
        {
            return await GetResult2(yjhjService.IsDoubleMember, request);
        }

        #endregion


        #region 搜商户 搜商品
        /// <summary>
        /// 搜商户 搜商品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetShopListResponse> GetShopList(GetShopListRequest request)
        {
            var res = await yjhjService.GetShopList(request);
            return res;
        }
        #endregion
    }
}
