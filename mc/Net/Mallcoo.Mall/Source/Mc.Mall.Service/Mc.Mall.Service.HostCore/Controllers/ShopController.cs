using Mc.Mall.Service.ContractModel;
using Mc.Mall.Service.ContractModel.Shop;
using Mc.Mall.Service.HostCore.Filter;
using Mc.Mall.Service.ShopCorrelationInfo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Mall.Service.HostCore.Controllers
{
    [TracingLog]
    public class ShopController : BaseApiController
    {
        private static ShopInfoService shopInfoService = new ShopInfoService();

        private static ShopCorrelationService shopCorrelationSer = new ShopCorrelationService();

        /// <summary>
        /// 获取商户列表（支持分页）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<GetShopListResponse> GetShopPageList(GetShopPageListRequest request)
        {
            return ShopInfoService.GetList(request);
        }

        /// <summary>
        /// 获取商户列表(后台分页)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<GetShopListWithTotalResponse> GetShopListWithTotal([FromBody]GetShopListWithTotalRequest request)
        {
            return shopInfoService.GetListWithTotal(request);
        }

        /// <summary>
        /// 获取商户信息
        /// </summary>
        /// <returns>返回shopID,shopName列表</returns>
        [HttpPost]
        public Task<GetShopListResponse> GetShopList(GetShopListRequest request)
        {
            return ShopInfoService.GetShopList(request);
        }

        /// <summary>
        /// 获取商户信息
        /// </summary>
        [HttpPost]
        public Task<GetShopInfoResponse> GetShopInfo(GetShopInfoRequest request)
        {
            return ShopInfoService.GetShopInfo(request);
        }

        /// <summary>
        /// 获取商户信息
        /// </summary>
        /// <param name="request">请求参数</param>
        [HttpPost]
        public async Task<GetShopInfoByIDResponse> GetShopInfoByID(GetShopInfoByIDRequest request)
        {
            return await shopInfoService.GetShopInfoByID(request);
        }

        /// <summary>
        /// 判断shopID列表是否存在，返回不存在的shopID列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<ResponseModel<List<long>>> ExistsShopIDs(ExistsShopIDsRequest request)
        {
            return ShopInfoService.ExistsShopIDs(request);
        }

        /// <summary>
        /// 更新商户信息
        /// </summary>
        [HttpPost]
        public Task<ResponseModel> UpdateShopInfo(UpdateShopInfoRequest request)
        {
            return ShopInfoService.UpdateShopInfo(request);
        }

        /// <summary>
        /// 更新商户状态
        /// </summary>
        [HttpPost]
        public Task<ResponseModel> UpdateShopStatus(UpdateShopStatusRequest request)
        {
            return ShopInfoService.UpdateShopStatus(request);
        }

        /// <summary>
        /// 更新商户主入口
        /// </summary>
        [HttpPost]
        public Task<ResponseModel> UpdateShopDoorLoc(UpdateShopDoorLocRequest request)
        {
            return ShopInfoService.UpdateShopDoorLoc(request);
        }
        /// <summary>
        /// 根据商户ID集合获取对应的商户信息集合
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<GetShopListByIDsResponse>> GetShopListByIDs(GetShopListByIDsRequest request)
        {
            return await shopInfoService.GetShopListByIDs(request);
        }

        /// <summary>
        /// 批量获取商户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<GetBatchShopsResponse>> GetBatchShops(GetBatchShopsRequest request)
        {
            return await shopInfoService.GetBatchShops(request);
        }

        /// <summary>
        /// 获取商户数量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetShopCountResponse> GetShopCount(GetShopCountRequest request)
        {
            return await shopInfoService.GetShopCount(request);
        }
        /// <summary>
        /// 更新商户
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> UpdateShopList(UpdateShopListRequest request)
        {
            return await ShopInfoService.UpdateShopList(request);
        }

        /// <summary>
        /// 修改商户指定信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> UpdateShopInfoData(UpdateShopInfoDataRequest request)
        {
            return await shopInfoService.UpdateShopInfoData(request);
        }

        /// <summary>
        /// 修改商户指定字段信息【商户名称、商户自定义编号、营业面积】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> UpdateShopField(ShopModelRequest request)
        {
            return await shopInfoService.ShopFieldSync(request);
        }

        /// <summary>
        /// 修改商户指定字段信息【商户名称、商户自定义编号、营业面积等】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<UpdateShopFieldResponse> UpdateShopFieldV2(UpdateShopFieldRequest request)
        {
            return await shopInfoService.ShopFieldSyncV2(request);
        }

        /// <summary>
        /// 新增商户【商户名称、商户自定义编号、营业面积等】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<AddShopFieldResponse> AddShopField(AddShopFieldRequest request)
        {
            return await shopInfoService.AddShopField(request);
        }

        /// <summary>
        /// 查询商户进件信息【资质信息】
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ShopQualifyResponse> GetShopQualifyInfo(GetShopQualifyRequest request)
        {
            return await shopCorrelationSer.GetShopQualifyInfo(param: request);
        }

        /// <summary>
        /// 同步商户进件信息【资质信息】
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> SynchronizationShopQualify(ShopQualifyRequest request)
        {
            return await shopCorrelationSer.SynchronizationShopQualify(param: request);
        }

    }
}
