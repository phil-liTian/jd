using Mc.OpenPlatform.MP.ContractModel;
using Mc.OpenPlatform.MP.ContractModel.DTO.Basic;
using Mc.OpenPlatform.MP.Service.Basic;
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
    /// 权限管理接口控制器
    /// </summary>
    public class AuthorityController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 权限管理服务
        /// </summary>
        private static AuthorityService authService = new AuthorityService();

        #endregion

        #region 新增权限分类接口

        /// <summary>
        /// 新增权限分类接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse<long>> AddAuthorityClassify(AddAuthorityClassifyParam param)
        {
            param.OperatingID = Identity.CMSUser.ID;
            param.OperatingName = Identity.CMSUser.RealName;
            return authService.AddAuthorityClassify(param);
        }

        #endregion

        #region 修改权限分类接口

        /// <summary>
        /// 修改权限分类接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse> UpdateAuthorityClassify(UpdateAuthorityClassifyParam param)
        {
            param.OperatingID = Identity.CMSUser.ID;
            param.OperatingName = Identity.CMSUser.RealName;
            return authService.UpdateAuthorityClassify(param);
        }

        #endregion

        #region 删除权限分类接口

        /// <summary>
        /// 删除权限分类接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse> DeleteAuthorityClassify(DeleteAuthorityClassifyParam param)
        {
            param.OperatingID = Identity.CMSUser.ID;
            param.OperatingName = Identity.CMSUser.RealName;
            return authService.DeleteAuthorityClassify(param);
        }

        #endregion

        #region 获取所有权限分类接口

        /// <summary>
        /// 获取所有权限分类接口
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse<List<GetAuthorityClassifyAllModel>>> GetAuthorityClassifyAll()
        {
            return authService.GetAuthorityClassifyAll();
        } 

        #endregion

        #region 获取所有权限分类与权限接口

        /// <summary>
        /// 获取所有权限分类与权限接口
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse<List<GetAuthorityClassifyAndAuthorityModel>>> GetAuthorityClassifyAndAuthority()
        {
            return authService.GetAuthorityClassifyAndAuthority();
        }

        #endregion

        #region 新增权限接口

        /// <summary>
        /// 新增权限接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse<long>> AddAuthority(AddAuthorityParam param)
        {
            param.OperatingID = Identity.CMSUser.ID;
            param.OperatingName = Identity.CMSUser.RealName;
            return authService.AddAuthority(param);
        }

        #endregion

        #region 修改权限接口

        /// <summary>
        /// 修改权限接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse> UpdateAuthority(UpdateAuthorityParam param)
        {
            param.OperatingID = Identity.CMSUser.ID;
            param.OperatingName = Identity.CMSUser.RealName;
            return authService.UpdateAuthority(param);
        }

        #endregion

        #region 删除权限接口

        /// <summary>
        /// 删除权限接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse> DeleteAuthority(DeleteAuthorityParam param)
        {
            param.OperatingID = Identity.CMSUser.ID;
            param.OperatingName = Identity.CMSUser.RealName;
            return authService.DeleteAuthority(param);
        } 

        #endregion
    }
}
