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
    /// 角色信息
    /// </summary>
    public class OpenRoleController : BaseController
    {
        #region 初始化
        /// <summary>
        /// 角色操作
        /// </summary>
        private static OpenRoleService opRoleSer = new OpenRoleService();

        /// <summary>
        /// 权限管理服务
        /// </summary>
        private static AuthorityService authService = new AuthorityService();

        #endregion

        #region 方法

        #region 新增

        /// <summary>
        /// 新增角色
        /// </summary>
        /// <param name="entity">角色实体</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MPResponse<bool>> OPRoleAdd(AddRoleParam param)
        {
            var isExists=await opRoleSer.IsExists(null, param.RoleName);
            if (isExists.Code == Code.MPCode.Success && isExists.Data == false)
            {
                param.CreateID = Identity.CMSUser.ID;
                param.CreateName = Identity.CMSUser.Name;
                param.CreateTime = DateTime.Now;
                return await opRoleSer.OPRoleAdd(param);
            }else
            {
                return isExists;
            }
        }

        #endregion

        #region 修改
        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MPResponse<bool>> UpdateOpenRole(UpdateRoleParam param)
        {
            var isExists = await opRoleSer.IsExists(param.ID, param.RoleName);
            if (isExists.Code == Code.MPCode.Success && isExists.Data == false)
            {
                param.LastUpdatorID = Identity.CMSUser.ID;
                param.LastUpdator = Identity.CMSUser.Name;
                param.LastUpdateTime = DateTime.Now;
                return await opRoleSer.UpdateOpenRole(param: param);
            }
            else
            {
                return isExists;
            }
        }

        #endregion 

        #region 冻结

        /// <summary>
        /// 通过ID冻结
        /// </summary>
        /// <param name="id">ID</param>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse<bool>> FreezeById(long id)
        {
            return opRoleSer.FreezeById(id: id,status: Mall.Enum.Status.Freezed);
        }

        #endregion

        #region 启用
        /// <summary>
        /// 通过ID恢复
        /// </summary>
        /// <param name="id">ID</param>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse<bool>> RecoverById(long id)
        {
            return opRoleSer.FreezeById(id: id, status: Mall.Enum.Status.Normal);
        }
        #endregion 

        #region 查询
        /// <summary>
        /// 通过角色名称查询
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MPResponse<List<GetRoleModel>>> GetRoleList(GetRoleModelParam param)
        {
           var result= await opRoleSer.GetList(roleName: param.RoleName, pageIndex: param.PageIndex, pageSize: param.PageSize);
            result.Page = new Pager().GetJumperForAjax(param.PageIndex, param.PageSize, result.Count, param.JsFunc + "({0})");
            return result;
        }

        /// <summary>
        /// 判断角色是否已经存在
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="roleName">角色名称</param>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse<bool>> IsExists(IsRoleNameExistsParam param)
        {
            return opRoleSer.IsExists(id: param.Id, roleName: param.RoleName);
        }

        ///// <summary>
        ///// 根据ID查询
        ///// </summary>
        ///// <param name="id">Id</param>
        ///// <returns></returns>
        //[HttpPost]
        //public Task<MPResponse<GetRoleModel>> GetByID(long id)
        //{
        //    return opRoleSer.GetByID(id: id);
        //}

        #endregion

        #region 获取有效角色列表             
        /// <summary>
        /// 获取有效角色列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse<List<GetSelRoleListModel>>> GetValidList()
        {
            return opRoleSer.GetValidList();
        }
        #endregion

        #region 根据角色IDList查询
        /// <summary>
        /// 根据开发者ID查询
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public Task<MPResponse<List<GetSelRoleListModel>>> GetValidListByDevID(long devId)
        {
            return opRoleSer.GetValidList(devId: devId);
        }
        #endregion

        #region 修改排序权重
        /// <summary>
        /// 修改排序权重
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MPResponse<bool>> UpdateRank(long id,int rank)
        {
           return await opRoleSer.UpdateRank(id,rank);
        }

        #endregion 

        #endregion

    }
}