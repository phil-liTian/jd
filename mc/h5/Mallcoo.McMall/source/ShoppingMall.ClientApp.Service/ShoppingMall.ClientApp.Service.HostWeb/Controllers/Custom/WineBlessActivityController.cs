using ShoppingMall.ClientApp.Service.Custom;
using ShoppingMall.ClientApp.ServiceModel.Custom.WineBlessAct.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.WineBlessAct.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ShoppingMall.ClientApp.ServiceModel;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 酉无忌送祝福活动
    /// </summary>
    public class WineBlessActivityController : BaseApiController
    {
        #region 查询送祝福活动配置
        /// <summary>
        /// 送祝福活动配置查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        //[Filters.CheckUserToken]
        public ResponseModel<GetBlessActConfigSModel> GetBlessActConfig(GetBlessActConfigRequest request)
        {
            return WineBlessActivityService.GetInstance.GetBlessActConfig(request);
        }
        #endregion

        #region 送出祝福
        /// <summary>
        /// 送出祝福
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        [Filters.CheckUserToken]
        public ResponseModel<SendBlessSModel> SendBless(SendBlessRequest request)
        {
            return WineBlessActivityService.GetInstance.SendBless(request, UID);
        }

        /// <summary>
        /// 确认送出祝福
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        [Filters.CheckUserToken]
        public ResponseModel SendBlessConfirm(SendBlessConfirmRequest request)
        {
            return WineBlessActivityService.GetInstance.SendBlessConfirm(request, UID);
        }
        #endregion
        #region 查询祝福
        /// <summary>
        /// 查询祝福
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        [Filters.CheckUserToken_NotThrow]
        public ResponseModel<GetBlessSModel> GetBless(GetBlessRequest request)
        {
            return WineBlessActivityService.GetInstance.GetBless(request, UID);
        }
        #endregion

        #region 收下祝福
        /// <summary>
        /// 收下祝福
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        [Filters.CheckUserToken]
        public ResponseModel<AcceptdBlessSModel> AcceptdBless(AcceptdBlessRequest request)
        {
            return WineBlessActivityService.GetInstance.AcceptdBless(request, UID);
        }
        #endregion
        #region 我的祝福
        /// <summary>
        /// 我的祝福
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        [Filters.CheckUserToken]
        public ResponseModel<List<MyBlessSModel>> MyBless(MyBlessRequest request)
        {
            return WineBlessActivityService.GetInstance.MyBless(request, UID);
        }
        #endregion
        #region 祝福榜单
        /// <summary>
        /// 祝福榜单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        [Filters.CheckUserToken]
        public ResponseModel<List<BlessRankSModel>> BlessRank(BlessRankRequest request)
        {
            return WineBlessActivityService.GetInstance.BlessRank(request);
        }
        #endregion

        #region 我的榜单排名
        /// <summary>
        /// 我的榜单排名
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        [Filters.CheckUserToken]
        public ResponseModel<MyBlessRankSModel> MyBlessRank(MyBlessRankRequest request)
        {
            return WineBlessActivityService.GetInstance.MyBlessRank(request, UID);
        }
        #endregion
    }
}