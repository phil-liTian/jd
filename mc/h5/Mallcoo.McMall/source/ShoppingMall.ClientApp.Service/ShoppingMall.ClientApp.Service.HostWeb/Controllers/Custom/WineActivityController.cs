using ShoppingMall.ClientApp.Service.Custom;
using ShoppingMall.ClientApp.ServiceModel.Custom.WineAct.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.WineAct.Response;
using ShoppingMall.ClientApp.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ShoppingMall.ClientApp.ServiceModel.Custom.WineAct;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 三五好友组局活动 Controller
    /// </summary>
    public class WineActivityController : BaseApiController
    {
        /// <summary>
        /// 我来组局
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        [Filters.CheckUserToken]
        public ResponseModel<WineActivitySModel> WineSubmit(WineSubmitRequest request)
        {
            return WineActivityService.GetInstance.WineSubmit(request, UID);
        }


        /// <summary>
        /// 点亮酒杯
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        [Filters.CheckUserToken]
        public ResponseModel LightenWineGlass(LightenWineGlassRequest request)
        {
            return WineActivityService.GetInstance.LightenWineGlass(request, UID);
        }

        /// <summary>
        /// 获取组局首页配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        [Filters.CheckUserToken_NotThrow]
        public ResponseModel<WineActConfigSModel> GetWineActConfig(GetWineActConfigRequest request)
        {
            return WineActivityService.GetInstance.GetWineActConfig(request, UID);
        }

        /// <summary>
        /// 我的酒局列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        [Filters.CheckUserToken]
        public ResponseModel<List<WineActivitySModel>> GetMyWineList(GetMyWineListRequest request)
        {
            return WineActivityService.GetInstance.GetMyWineList(request, UID);
        }


        /// <summary>
        /// 获取分享的酒局
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        [Filters.CheckUserToken_NotThrow]
        public ResponseModel<WineActivitySModel> GetShareWine(GetShareWineRequest request)
        {
            return WineActivityService.GetInstance.GetShareWine(request, UID);
        }


        /// <summary>
        /// 合成酒瓶动画
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        [Filters.CheckUserToken]
        public ResponseModel ComposedAnimation(ComposedAnimationRequest request)
        {
            return WineActivityService.GetInstance.ComposedAnimation(request, UID);
        }


        /// <summary>
        /// 确认领券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        [Filters.CheckUserToken]
        public ResponseModel<bool> ConfirmGetCoupon(ConfirmGetCouponRequest request)
        {
            return WineActivityService.GetInstance.ConfirmGetCoupon(request, UID);
        }
    }
}