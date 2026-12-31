using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.Service.Custom;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 品鉴活动
    /// </summary>
    public class WineTasteActivityController : BaseApiController
    {
        /// <summary>
        /// 获取经销商信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ResponseModel<GetAgentInfoModel>> GetAgentInfo(GetAgentInfoRequest request)
        {
            return await CustomAgentService.GetInstance.GetAgentInfo(request);
        }

        /// <summary>
        /// 保存品鉴活动申请信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ResponseModel> SaveWineTasteAct(SaveWineTasteActRequest request)
        {
            return await WineTasteActivityService.GetInstance.SaveWineTasteAct(request, UID);
        }

        /// <summary>
        /// 删除活动
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel DeleteAct(DelWineTasteActRequest request)
        {
            return WineTasteActivityService.GetInstance.DeleteAct(request, UID);
        }

        /// <summary>
        /// 获取用户活动列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<List<GetWineTasteActsModel>> GetList(GetWineTasteActsRequest request) {
            return WineTasteActivityService.GetInstance.GetList(request, UID);
        }


        /// <summary>
        /// 获取品鉴活动详情
        /// </summary>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<GetTasteActInfoModel> GetInfo(GetTasteActInfoRequest request) {
            return WineTasteActivityService.GetInstance.GetInfo(request, UID);
        }
    }
}
