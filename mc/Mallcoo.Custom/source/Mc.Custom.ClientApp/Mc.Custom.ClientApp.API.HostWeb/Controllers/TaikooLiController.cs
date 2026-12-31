using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.TaikooLi;
using Mc.Custom.ClientApp.Service.ContractModel.XTD;
using Mc.Custom.ClientApp.Service.TaikooLi;
using Mc.Custom.Entity.TaikooLi;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    public class TaikooLiController : BaseController<TaikooLiService>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<Mc.ClientUser.Service.ContractModel.ResponseModel> TaikooLiAirQualityIndex()
        {
            return await DoService(baseBusiness.TaikooLiAirQualityIndex);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<TaikooLiAQIResponse> GetTaikooLiAQIHour(TaikooLiAQIRequest request)
        {
            return await GetResult(baseBusiness.GetTaikooLiAQIHour, request);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<TaikooLiAQIGroupResponse> GetTaikooLiAQIHourGroup(TaikooLiAQIRequest request)
        {
            return await GetResult(baseBusiness.GetTaikooLiAQIHourGroup, request);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<TaikooLiAirQualityIndexResponse> GetTaikooLiAirQualityIndex(TaikooLiAQIRequest request)
        {
            return await GetResult(baseBusiness.GetTaikooLiAirQualityIndex, request);
        }


        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<ResponseModel<MoJiWeatherAQIModel>> GetTaikooLiAirQualityIndexV2(BaseMallIdRequest request)
        //{
        //    return await GetResult(baseBusiness.GetTaikooLiAirQualityIndex, request);
        //}

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> TaikooLiPosPoint(XTDQRCodePointRequest request)
        {
            request.UID = UID;
            return await baseBusiness.TaikooLiPosPoint(request);
        }


        #region 智能跑道
        /// <summary>
        /// 更新运动数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> UpdateTaikooLiSportData(TaikooLiUpdateSportDataRequest request)
        {
            return await baseBusiness.UpdateTaikooLiSportData(request);
        }
        #endregion 智能跑道

        #region forme保利游戏
        /// <summary>
        /// 获取保利游戏链接
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<string>> GetPolyLink(PolyLinkRequest request) {
            return await baseBusiness.GetPolyLink(request,UID);
        }
        /// <summary>
        /// 获取虚拟头像
        /// </summary>
        /// <param name="request"></param>
        /// <param name="UID"></param>
        /// <returns></returns>

        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<string>> GetPolyImageURL(BaseMallIdRequest request)
        {
            return await baseBusiness.GetPolyImageURL(request, UID);
        }
        #endregion


        #region 打标签
        /// <summary>
        /// 太古里 运通卡 打标签
        /// </summary>
        /// <param name="request"></param>
        /// <param name="UID"></param>
        /// <returns></returns>

        [HttpPost]
        public async Task<ResponseModel<string>> AddMemberTag(TaikooLiAddMemberTagRequest request)
        {
            return await baseBusiness.AddMemberTag(request);
        }
        #endregion 
    }
}