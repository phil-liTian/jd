using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Threading.Tasks;
using Mc.OpenPlatform.MP.ContractModel;
using Mc.OpenPlatform.MP.ContractModel.DTO.Basic;
using Mc.OpenPlatform.MP.Service.Basic;
using Mc.OpenPlatform.MP.WebSite.Core;
using System.Web.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mc.OpenPlatform.MP.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 第三方开发者投放
    /// </summary>
    public class ThirdPartyPutInController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 应用服务
        /// </summary>
        private AppService appservice = new AppService();

        #endregion

        #region 第三方开发者应用列表

        /// <summary>
        /// 第三方开发者应用列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<MPResponse<ThirdPartyAPPListModel>> ThirdPartyAppInPage(ThirdPartyAPPParam param)
        {
            var data = await appservice.GetThirdPartyAppInPage(param);
            data.Page = new Pager().GetJumperForAjax(param.PageIndex, 10, data.Count, "Index.PageSelect({0})");
            return data;
        }

        #endregion

        #region 修改应用投放信息

        /// <summary>
        /// 修改应用投放信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MPResponse> UpdateAppPutIn(UpdateAppPutInParam param)
        {
            param.OperatingID = Identity.CMSUser.ID;
            //这边弥补卡券接口发现修改姓名为空，就提示错误的bug
            param.OperatingName = Identity.CMSUser.RealName;
            if (string.IsNullOrEmpty(Identity.CMSUser.RealName))
            {
                param.OperatingName = Identity.CMSUser.Name;//使用登录姓名代替
            }
            return await appservice.UpdateAppPutInForMall(param);
        }

        #endregion

        #region 删除单条投放信息

        /// <summary>
        /// 删除单条投放信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse> DeleteCouponRulePutIn(DeleteCouponRulePutInParamForMall param)
        {
            param.OperatingID = Identity.CMSUser.ID;
            param.OperatingName = Identity.CMSUser.Name;
            return appservice.DeleteCouponRulePutInForMall(param);
        }

        #endregion

        #region 批量删除投放信息

        /// <summary>
        /// 批量删除当前应用下的投放关系，确认后立即生效
        /// </summary>
        [HttpPost]
        public Task<MPResponse<BatchDeleteCouponRulePutInResult>> BatchDeleteCouponRulePutIn(BatchDeleteCouponRulePutInParamForMall param)
        {
            if (param == null)
            {
                param = new BatchDeleteCouponRulePutInParamForMall();
            }
            param.OperatingID = Identity.CMSUser.ID;
            param.OperatingName = Identity.CMSUser.Name;
            param.HasDeletePermission = CheckLoginUtil.IsHasPermission(PermissionList.op_ThirdPartyPutInEdit);
            return appservice.BatchDeleteCouponRulePutInForMall(param);
        }

        #endregion
    }
}