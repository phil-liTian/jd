﻿﻿﻿﻿﻿using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.ThirdParty;
using Mc.OpenPlatform.Service.WebApi.Controllers;
using Mc.OpenPlatform.Service.ThirdParty;
using Mc.OpenPlatform.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mc.OpenPlatform.Service.WebApi.Area.User.Controllers.V1
{
    /// <summary>
    /// 第三方相关信息
    /// </summary>
    [Route("Third/v1")]
    public class ThirdPartyController : BaseController
    {
        private static ThirdPartySysTypeService tpsTypeService =new ThirdPartySysTypeService();

        #region 根据用户账号信息 + 第三方商户外部编号 获取其对应的猫酷商户ID
        /// <summary>
        /// 根据用户账号信息 + 第三方商户外部编号 获取其对应的猫酷商户ID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetShopID/ByThirdCode")]
        public async Task<ResponseModel<long>> GetShopIDByThirdCode(GetShopIDByThirdCodeParam request)
        {
            ResponseModel<long> response = null;
            if (request == null || string.IsNullOrWhiteSpace(request.TPSCCode)
                || (string.IsNullOrWhiteSpace(request.AppID) && string.IsNullOrWhiteSpace(request.PublicKey)))
            {
                response = new ResponseModel<long>();
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
            }
            response = await ThirdPartyShopService.GetInstance.GetShopIDByThirdCode(request);
            return response;
        }
        #endregion

        #region 根据第三方平台ID获取商户ID列表
        /// <summary>
        /// 根据第三方平台ID获取商户ID列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetShopIDList/ByThird")]
        public async Task<ResponseModel<List<ThirdPartyShopCodeModel>>> GetShopIDListByThird(GetShopIDListByThirdParam request)
        {
            ResponseModel<List<ThirdPartyShopCodeModel>> response = null;
            if (request == null || string.IsNullOrWhiteSpace(request.TPSTID))
            {
                response = new ResponseModel<List<ThirdPartyShopCodeModel>>();
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
            }
            response = await ThirdPartyShopService.GetInstance.GetShopIDListByThird(request);
            return response;
        }
        #endregion
        #region 根据第三方平台ID获取商户ID列表
        /// <summary>
        /// 根据第三方平台ID获取商户ID列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetShopIDList/ByThirdAndCode")]
        public async Task<ResponseModel<List<ThirdPartyShopCodeModelV2>>> GetShopIdListByThirdAndCode(GetShopIdListByThirdAndCodeParam request)
        {
            ResponseModel<List<ThirdPartyShopCodeModelV2>> response = null;
            if (request == null || string.IsNullOrWhiteSpace(request.TPSTID) || string.IsNullOrWhiteSpace(request.ThirdPartyCode))
            {
                response = new ResponseModel<List<ThirdPartyShopCodeModelV2>>();
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
            }
            response = await ThirdPartyShopService.GetInstance.GetShopIdListByThirdAndCode(request);
            return response;
        }
        #endregion        
        
        

        #region 根据商户ShopID获取第三方ThirdCode
        /// <summary>
        /// 根据商户ShopID获取第三方ThirdCode
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetThirdCode/ByShopID")]
        public async Task<ResponseModel<List<ThirdPartyShopCodeModel>>> GetThirdCodeByShopID(GetThirdCodeByShopIDParm request)
        {
            ResponseModel<List<ThirdPartyShopCodeModel>> response = null;
            if (request == null || request.MallID <= 0 || request.MallID <= 0)
            {
                response = new ResponseModel<List<ThirdPartyShopCodeModel>>();
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
            }
            //验证平台或者开发者
            if ((request.ThirdType == 1 && request.DevID == null) || (request.ThirdType == 2 && string.IsNullOrWhiteSpace(request.TPSTID)))
            {
                response = new ResponseModel<List<ThirdPartyShopCodeModel>>();
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
            }
            response = await ThirdPartyShopService.GetInstance.GetThirdCodeByShopID(request);
            return response;
        }
        #endregion

        #region 根据多个商户ShopID获取第三方ThirdCode
        /// <summary>
        /// 根据多个商户ShopID获取第三方ThirdCode
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetThirdCode/ByMultiShopIDs")]
        public async Task<ResponseModel<List<ThirdPartyShopCodeModel>>> GetThirdCodeByMultiShopIDs(GetThirdCodeByMultiShopIDsParm request)
        {
            if (request == null || request.MallID <= 0 || request.ShopIDs == null || !request.ShopIDs.Any())
            {
                return new ResponseModel<List<ThirdPartyShopCodeModel>>
                {
                    Code = (int)ClientCode.ParamsError,
                    Message = ClientCode.ParamsError.Description()
                };
            }
            //验证平台或者开发者
            if ((request.ThirdType == 1 && request.DevID == null) || (request.ThirdType == 2 && string.IsNullOrWhiteSpace(request.TPSTID)))
            {
                return new ResponseModel<List<ThirdPartyShopCodeModel>>
                {
                    Code = (int)ClientCode.ParamsError,
                    Message = ClientCode.ParamsError.Description()
                };
            }
            return await ThirdPartyShopService.GetInstance.GetThirdCodeByMultiShopIDs(request);
        }
        #endregion

        #region  根据商户ShopID获取第三方商户信息集合
        /// <summary>
        /// 根据商户ShopID获取第三方商户信息集合
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetThirdShopList/ByShopID")]
        public async Task<GetThirdShopListResponse> GetThirdPartyShopListByShopID(GetThirdShopListByShopIDParm request)
        {
            return await ThirdPartyShopService.GetInstance.GetThirdPartyShopListByShopID(request);
        }
        #endregion

        #region 根据商场ID，商户平台ID，商户外部ID获取其对应的猫酷商户ID
        /// <summary>
        /// 根据商场ID，商户平台ID，商户外部ID获取其对应的猫酷商户ID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetShopID/ByThirdCodeAndTPSID")]
        public async Task<ResponseModel<long>> GetShopIDByThirdCodeAndTPSID(GetShopIDByThirdCodeAndTPSIDParam request)
        {
            if (request == null || request.MallID <= 0 || string.IsNullOrWhiteSpace(request.TPSID) || string.IsNullOrWhiteSpace(request.ThirdPartyCode))
            {
                return new ResponseModel<long>
                {
                    Code = (int)ClientCode.ParamsError,
                    Message = ClientCode.ParamsError.Description()
                };
            }
            return await ThirdPartyShopService.GetInstance.GetShopIDByThirdCodeAndTPSID(request);
        }
        #endregion

        #region 获取商户信息(shopID、crmShopID、devShopID)
        /// <summary>
        /// 获取商户信息(shopID、crmShopID、devShopID)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetShopInfo")]
        public async Task<GetShopInfoModelResponse> GetShopInfo(GetShopInfoParam request)
        {
            if (request == null || request.MallID <= 0 || request.DevID <= 0 ||(!request.McShopID.HasValue && string.IsNullOrWhiteSpace(request.CrmShopID)&& string.IsNullOrWhiteSpace(request.DevShopID) ))
            {
                return new GetShopInfoModelResponse
                {
                    Code = (int)ClientCode.ParamsError,
                    Message = ClientCode.ParamsError.Description()
                };
            }
            return await ThirdPartyShopService.GetInstance.GetShopInfo(request);
        }
        #endregion

        /// <summary>
        /// 新增第三方商户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("AddThirdPartyShopCode")]
        public async Task<ResponseModel> AddThirdPartyShopCode(AddThirdPartyShopCodeParam request)
        {
            if (request == null || request.MallID <= 0 || request.ShopID <= 0 || string.IsNullOrWhiteSpace(request.ThirdPartyType) || string.IsNullOrWhiteSpace(request.ThirdPartyID) || string.IsNullOrWhiteSpace(request.ThirdPartyCode))
            {
                return new ResponseModel
                {
                    Code = (int)ClientCode.ParamsError,
                    Message = ClientCode.ParamsError.Description()
                };
            }
            return await ThirdPartyShopService.GetInstance.AddThirdPartyShopCode(request);
        }

        /// <summary>
        /// 获取第三方平台信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetThirdPartyInfoList")]
        public async Task<GetThirdPartyInfoListModelResponse> GetThirdPartyInfoList(GetThirdPartyInfoListParam request)
        {
            GetThirdPartyInfoListModelResponse result = new GetThirdPartyInfoListModelResponse();
            result.Data = new ThirdPartyInfoModel();
            if (request == null || request.MallID <= 0)
            {
                return new GetThirdPartyInfoListModelResponse
                {
                    Code = (int)ClientCode.ParamsError,
                    Message = ClientCode.ParamsError.Description()
                };
            }
            var developerInfoList = await ThirdPartyShopService.GetInstance.GetDeveloperInfoPList(request.MallID);
            if (developerInfoList!=null && developerInfoList.Count>0) 
            {
                result.Data.DeveloperInfoList = developerInfoList.Select(t => new DeveloperInfoModel()
                {
                    ID = t.ID,
                    Name = t.Name

                }).ToList();
            }
            var thirdPartySysTypeList = await tpsTypeService.GetThirdPartySysTypeAll();
            if (thirdPartySysTypeList!=null && thirdPartySysTypeList.Count>0) 
            {
                result.Data.ThirdPartySysTypeList = thirdPartySysTypeList.Select(t => new ThirdPartySysTypeModel()
                {
                    ID = t.ID,
                    Name = t.Name

                }).ToList();
            }

            return result;
        }
    }
}
