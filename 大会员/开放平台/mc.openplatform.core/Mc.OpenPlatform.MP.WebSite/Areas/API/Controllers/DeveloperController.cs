using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.MP.ContractModel;
using Mc.OpenPlatform.MP.ContractModel.DTO.Basic;
using Mc.OpenPlatform.MP.Service.Basic;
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
    #region 开发者接口控制器

    /// <summary>
    /// 开发者接口控制器
    /// </summary>
    public class DeveloperController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 开发者服务
        /// </summary>
        private static DeveloperService devService = new DeveloperService();

        #endregion

        #region 开发者信息后台分页查询接口
        public async Task<string> Invoke()
        {
            return "ok";
        }
        /// <summary>
        /// 开发者信息后台分页查询接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MPResponse<List<GetDeveloperInfoPageList_MPModel>>> GetDeveloperInfoPageList_MP(GetDeveloperInfoPageList_MPParam param)
        {
            var result = await devService.GetDeveloperInfoPageList_MP(param);
            result.Page = new Pager().GetJumperForAjax(param.PageIndex, param.PageSize, result.Count, "Index.PageSelect({0})");
            return result;
        }

        #endregion

        #region 冻结开发者接口

        /// <summary>
        /// 冻结开发者接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse> FrozenDeveloper(UpdateDeveloperInfoStateParam param)
        {
            param.State = (int)Mc.Mall.Enum.Status.Freezed;
            param.OperatingID = Identity.CMSUser.ID;
            param.OperatingName = Identity.CMSUser.RealName;
            return devService.UpdateDeveloperInfoState(param);
        }

        #endregion

        #region 启用开发者接口

        /// <summary>
        /// 启用开发者接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse> EnableDeveloper(UpdateDeveloperInfoStateParam param)
        {
            param.State = (int)Mc.Mall.Enum.Status.Normal;
            param.OperatingID = Identity.CMSUser.ID;
            param.OperatingName = Identity.CMSUser.RealName;
            return devService.UpdateDeveloperInfoState(param);
        }

        #endregion

        #region 新增开发者接口

        /// <summary>
        /// 新增开发者接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse<long>> AddDeveloper(AddDeveloperParam param)
        {
            param.OperatingID = Identity.CMSUser.ID;
            param.OperatingName = Identity.CMSUser.RealName;
            return devService.AddDeveloper(param);
        }

        #endregion

        #region 修改开发者信息接口

        /// <summary>
        /// 修改开发者信息接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse> UpdateDeveloper(UpdateDeveloperParam param)
        {
            param.OperatingID = Identity.CMSUser.ID;
            param.OperatingName = Identity.CMSUser.RealName;
            return devService.UpdateDeveloper(param);
        }

        #endregion

        #region 通过开发者ID查询开发者权限接口

        /// <summary>
        /// 通过开发者ID查询开发者权限接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse<List<long>>> GetDeveloperAuthorityByDevID(GetDeveloperAuthorityByDevIDParam param)
        {
            return devService.GetDeveloperAuthorityByDevID(param);
        }

        #endregion

        #region 通过开发者ID获取开发者信息接口

        /// <summary>
        /// 通过开发者ID获取开发者信息接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse<GetDeveloperInfoByDevIDModel>> GetDeveloperInfoByDevID(GetDeveloperInfoByDevIDParam param)
        {
            return devService.GetDeveloperInfoByDevID(param);
        } 

        #endregion
    } 

    #endregion
}
