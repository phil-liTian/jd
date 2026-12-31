﻿﻿﻿using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.Shop.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.Shop.Param;
using Mc.OpenPlatform.ClientApp.Service.Shop;
using Mc.Mall.Enum;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Web.Http;


namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Shop.Controllers.V2
{
    /// <summary>
    /// 商家
    /// </summary>
    [Route("Shop/v2")]
    public class ShopV2Controller : BaseController
    {

        #region 初始化

        /// <summary>
        /// 商家服务
        /// </summary>
        private static ShopServiceV2 shopServiceV2 = new ShopServiceV2();

        #endregion

        /// <summary>
        /// 新增商家
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Add")]
        public async Task<APIResponse<ShopFieldReturnModel>> AddShopField([FromBody]AddShopFieldParam param)
        {
            var result = new APIResponse<ShopFieldReturnModel>();

            if (param == null)
                return ResponseBuilder.Create<ShopFieldReturnModel>(ClientCode.ParamsError);

            var BasicInfo = GetBasicInfo();
            if (BasicInfo.MallID <= 0)
            {
                return ResponseBuilder.Create<ShopFieldReturnModel>(ClientCode.ParamsError);
            }

            if (string.IsNullOrEmpty(param.DevShopID))
            {
                return ResponseBuilder.Create<ShopFieldReturnModel>(ClientCode.ParamsError, "请传入开发者商家ID");
            }

            if (string.IsNullOrEmpty(param.Name))
            {
                return ResponseBuilder.Create<ShopFieldReturnModel>(ClientCode.ParamsError,"请传入商家名称");
            }
           
            result = await shopServiceV2.AddShopField(BasicInfo, param);

            return result;
        }

        /// <summary>
        /// 同步商户属性字段
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Update/ByID")]
        public async Task<APIResponse<ShopFieldReturnModel>> UpdateShopField([FromBody]UpdateShopFieldParam param)
        {
            var result = new APIResponse<ShopFieldReturnModel>();

            if (param == null)
                return ResponseBuilder.Create<ShopFieldReturnModel>(ClientCode.ParamsError);

            var BasicInfo = GetBasicInfo();
            if (BasicInfo.MallID <= 0)
            {
                return ResponseBuilder.Create<ShopFieldReturnModel>(ClientCode.ParamsError);
            }
            if (param.McShopID.HasValue && param.McShopID <= 0)
            {
                return ResponseBuilder.Create<ShopFieldReturnModel>(ClientCode.ParamsError);
            }
            if (!param.McShopID.HasValue && string.IsNullOrWhiteSpace(param.CrmShopID) && string.IsNullOrWhiteSpace(param.DevShopID))
            {
                return ResponseBuilder.Create<ShopFieldReturnModel>(ClientCode.ParamsError);
            }

            //获取商家ID
            var shopId = await shopServiceV2.GetShopID(BasicInfo.MallID, param.McShopID, param.CrmShopID, param.DevShopID, BasicInfo.DevID);
            if (shopId == 0)
            {
                return ResponseBuilder.Create<ShopFieldReturnModel>(ClientCode.ShopDataIsNull);
            }

            result = await shopServiceV2.UpdateShopField(BasicInfo.MallID, BasicInfo.AppID, shopId, param);

            return result;
        }

        /// <summary>
        /// 获取商家详情
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetDetail")]
        public async Task<APIResponse<ShopDetailModel>> GetDetail([FromBody] GetShopDetailParam param)
        {
            var result = new APIResponse<ShopDetailModel>();

            var BasicInfo = GetBasicInfo();
            if (BasicInfo == null)
            {
                return ResponseBuilder.Create<ShopDetailModel>(ClientCode.BasicInfoIsNull);
            }

            if (BasicInfo.MallID <= 0)
            {
                return ResponseBuilder.Create<ShopDetailModel>(ClientCode.ParamsError);
            }
            if (param.McShopID.HasValue && param.McShopID <= 0)
            {
                return ResponseBuilder.Create<ShopDetailModel>(ClientCode.ParamsError);
            }
            if (!param.McShopID.HasValue && string.IsNullOrWhiteSpace(param.CrmShopID) && string.IsNullOrWhiteSpace(param.DevShopID))
            {
                return ResponseBuilder.Create<ShopDetailModel>(ClientCode.ParamsError);
            }

            //获取商家详情
            result = await shopServiceV2.GetDetailAsync(BasicInfo.MallID, param.McShopID, param.CrmShopID, param.DevShopID, BasicInfo.DevID);

            return result;
        }

    }
}
