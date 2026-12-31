using ShoppingMall.ClientApp.Service.Custom;
using ShoppingMall.ClientApp.ServiceModel.Custom.TastingAct.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.TastingAct.Response;
using ShoppingMall.ClientApp.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ShoppingMall.ClientApp.ServiceModel.Custom.TastingAct;
using System.Threading.Tasks;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 品鉴会三五好友
    /// </summary>
    public class TastingActivityController : BaseApiController
    {
        /// <summary>
        /// 我来组局
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        [Filters.CheckUserToken]
        public ResponseModel<TastingActivitySModel> WineSubmit(WineSubmitRequest request)
        {
            return TastingActivityService.GetInstance.WineSubmit(request, UID);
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
            return TastingActivityService.GetInstance.LightenWineGlass(request, UID);
        }

        /// <summary>
        /// 获取组局首页配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        [Filters.CheckUserToken_NotThrow]
        public async Task<ResponseModel<TastingActConfigSModel>> GetWineActConfig(GetWineActConfigRequest request)
        {
            return await TastingActivityService.GetInstance.GetWineActConfig(request, UID);
        }

        /// <summary>
        /// 我的酒局列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        [Filters.CheckUserToken]
        public ResponseModel<List<TastingActivitySModel>> GetMyWineList(GetMyWineListRequest request)
        {
            return TastingActivityService.GetInstance.GetMyWineList(request, UID);
        }


        /// <summary>
        /// 获取分享的酒局
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        [Filters.CheckUserToken_NotThrow]
        public ResponseModel<TastingActivitySModel> GetShareWine(GetShareWineRequest request)
        {
            return TastingActivityService.GetInstance.GetShareWine(request, UID);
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
            return TastingActivityService.GetInstance.ComposedAnimation(request, UID);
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
            return TastingActivityService.GetInstance.ConfirmGetCoupon(request, UID);
        }

        /// <summary>
        /// 分销-用户绑定
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> CustomerBind(TacCustomerBindRequest request)
        {
            return await TastingActivityService.GetInstance.CustomerBind(request, UID);
        }
    }
}