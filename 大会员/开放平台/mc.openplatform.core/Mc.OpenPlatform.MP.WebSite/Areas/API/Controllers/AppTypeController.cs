using Mc.OpenPlatform.MP.ContractModel;
using Mc.OpenPlatform.MP.ContractModel.DTO.Basic;
using Mc.OpenPlatform.MP.Service.Basic;
using Mc.OpenPlatform.MP.WebSite.Core;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Mc.OpenPlatform.MP.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 应用类型
    /// </summary>
    public class AppTypeController : BaseController
    {
        #region 初始化
        /// <summary>
        /// 应用类型
        /// </summary>
        private static AppTypeService appTypeSer = new AppTypeService();

        #endregion 

        /// <summary>
        /// 新增应用类型
        /// </summary>
        /// <param name="entity">应用类型</param>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse<bool>> AddAppType(AddAppTypeParam param)
        {
            param.CreateID = Identity.CMSUser.ID;
            param.CreateName = Identity.CMSUser.Name;
            return appTypeSer.AppTypeInsert(param: param);
        }

        /// <summary>
        /// 修改应用类型
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse<bool>> UpdateAppType(UpdateAppTypeParam param)
        {
            param.UpdateID = Identity.CMSUser.ID;
            param.UpdateName = Identity.CMSUser.Name;
            return appTypeSer.UpdateAppType(param: param);
        }

        /// <summary>
        /// 更改为冻结
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse<bool>> Modify_Status_Freezed(long Id,long devId)
        {
            return appTypeSer.ModifyStatus(Id: Id, devId: devId, status: Mall.Enum.Status.Freezed, updator: Identity.CMSUser.Name, updateID: Identity.CMSUser.ID);
        }

        /// <summary>
        /// 更改为正常
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse<bool>> Modify_Status_Normal(long Id, long devId)
        {
            return appTypeSer.ModifyStatus(Id: Id, devId: devId, status: Mall.Enum.Status.Normal, updator: Identity.CMSUser.Name, updateID: Identity.CMSUser.ID);
        }

        /// <summary>
        /// 查询应用类型
        /// </summary>
        /// <param name="Id">应用类型Id</param>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse<GetAppTypeListModel>> GetListById_Async(long Id)
        {
            return appTypeSer.GetListById_Async(Id: Id);
        }

        /// <summary>
        /// 查询列表
        /// </summary>
        /// <param name="param">查询实体</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MPResponse<List<GetAppTypeListModel>>> GetList_Async(GetAppTypeList_Param param)
        {
            var result = await appTypeSer.GetList_Async(param: param);
            result.Page = new Pager().GetJumperForAjax(param.PageIndex, param.PageSize, result.Count, param.JsFunc + "({0})");
            return result;
        }

    }
}