using Mc.Mall.Service.ContractModel;
using Mc.OpenPlatform.MP.ContractModel;
using Mc.OpenPlatform.MP.ContractModel.DTO.Basic;
using Mc.OpenPlatform.MP.Service.Basic;
using Mc.OpenPlatform.MP.Service.Shared;
using Mc.OpenPlatform.MP.WebSite.Core;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.MP.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 应用操作控制器
    /// </summary>
    public class AppController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 应用服务
        /// </summary>
        private static AppService webappService = new AppService();
        /// <summary>
        /// 标准版公共查询服务
        /// </summary>
        private static SPService spService = new SPService();

        #endregion

        #region 应用后台分页查询

        /// <summary>
        /// 应用后台分页查询
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MPResponse<List<GetAppPageList_MPModel>>> GetAppPageList_MP(GetAppPageList_MPParam param)
        {
            var result = await webappService.GetAppPageList_MP(param);

            result.Page = new Pager().GetJumperForAjax(param.PageIndex, param.PageSize, result.Count, "Index.PageSelect({0})");
            return result;
        }

        #endregion

        #region 新增应用

        /// <summary>
        /// 新增应用
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MPResponse> AddApp(AddAppParam param)
        {
            param.OperatingID = Identity.CMSUser.ID;
            param.OperatingName = Identity.CMSUser.RealName;
            if (string.IsNullOrEmpty(Identity.CMSUser.RealName))
            {
                param.OperatingName = Identity.CMSUser.Name;
            }
            if (param.OrgType == 1)
            {
                var resul = await spService.GetMallGroupByID(param.MallGroupID);
                param.ProjectID = resul.ProjectConfigID;
            }
            if (param.OrgType == 2)
            {
                var resul = Mc.Mall.Client.APIClient.GetInstance.GetProjectConfigID(request: new GetProjectConfigIDRequest() { MallID = param.MallID });
                param.ProjectID = resul.Data;
                param.MallIDList = new List<long>() { param.MallID };
            }
            return await webappService.AddApp(param);
            
        }

        #endregion

        #region 修改应用信息

        /// <summary>
        /// 修改应用信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse> UpdateApp(UpdateAppParam param)
        {
            param.OperatingID = Identity.CMSUser.ID;
            param.OperatingName = Identity.CMSUser.RealName;
            if (string.IsNullOrEmpty(Identity.CMSUser.RealName))
            {
                param.OperatingName = Identity.CMSUser.Name;//使用登录姓名代替
            }
            return webappService.UpdateApp(param);
        }

        #endregion

        #region 修改应用状态

        /// <summary>
        /// 修改应用状态
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse> UpdateAppState(UpdateAppStateParam param)
        {
            param.OperatingID = Identity.CMSUser.ID;
            param.OperatingName = Identity.CMSUser.RealName;
            return webappService.UpdateAppState(param);
        }

        #endregion

        #region 更新应用密钥

        /// <summary>
        /// 更新应用密钥
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse> UpdateAppKey(UpdateAppKeyParam param)
        {
            param.OperatingID = Identity.CMSUser.ID;
            param.OperatingName = Identity.CMSUser.RealName;
            param.ExpireTime = WebConfig.APPKeyExpireTime;
            //var resul = Mc.Mall.Client.APIClient.GetInstance.GetProjectConfigID(request: new GetProjectConfigIDRequest() { MallID = param.MallID });
            //param.ProjectID = resul.Data;
            param.PrivateKey = Mc.Util.GUDIHelper.GetBy16();
            param.PublicKey = Mc.Util.GUDIHelper.GetBy6();
            return webappService.UpdateAppKey(param);
        }

        #endregion

        #region 删除单条投放信息

        /// <summary>
        /// 删除单条投放信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse> DeleteCouponRulePutIn(DeleteCouponRulePutInParam param)
        {
            param.OperatingID = Identity.CMSUser.ID;
            param.OperatingName = Identity.CMSUser.Name;
            return webappService.DeleteCouponRulePutIn(param);
        }

        #endregion

        #region 获取应用详细信息

        /// <summary>
        /// 获取应用详细信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse<GetAppByAPPIDModel>> GetAppByAPPID(GetAppByAPPIDParam param)
        {
            return webappService.GetAppByAPPID(param);
        }

        #endregion
    }
}
