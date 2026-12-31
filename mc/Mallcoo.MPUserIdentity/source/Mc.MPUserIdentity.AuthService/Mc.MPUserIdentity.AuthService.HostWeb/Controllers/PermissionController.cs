using Mc.MPUserIdentity.Code;
using Mc.MPUserIdentity.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Mc.MPUserIdentity.AuthService.HostWeb.Controllers
{
    public class PermissionController : BaseApiController
    {
        private static AuthTokenService authTokenSer = new AuthTokenService();
        private static CMSUserService cmsUserSer = new CMSUserService();

        #region 查询用户是否有权限

        /// <summary>
        /// 查询用户是否有权限
        /// </summary>
        /// <param name="token">用户token</param>
        /// <param name="permissionName">权限名称</param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public ResponseModel<bool> HasPermission(string permissionName, int? siteID = 0)
        {
            ResponseModel<bool> result = new ResponseModel<bool>();
            try
            {
                var userid = authTokenSer.GetUserIDByToken(Token);
                result.Data = cmsUserSer.HavePermission(userid, permissionName, siteID);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
                result.Code = CodeEnum.Error;
            }
            return result;
        }

        #endregion

        #region 查询权限组是否存在

        /// <summary>
        /// 判断用户是否有权限 数组
        /// </summary>
        /// <param name="permissionName"></param>
        /// <returns></returns>
        public ResponseModel<List<string>> DeclareUserHasPermission(string permissionName,int? siteID=0)
        {
            ResponseModel<List<string>> result = new ResponseModel<List<string>>();
            var userid = authTokenSer.GetUserIDByToken(Token);
            result.Data = cmsUserSer.GetByPNameList(userid, permissionName, siteID);

            return result;
        }

        #endregion 

        #region 查询用户所有权限

        /// <summary>
        /// 通过Token查询用户权限信息列表
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public ResponseModel<List<PermissionsModel>> GetUserPermission(int? siteID = 0)
        {
            ResponseModel<List<PermissionsModel>> result = new ResponseModel<List<PermissionsModel>>();
            result.Code = CodeEnum.PermissionDenied;
            try
            {
                var returnList = new List<PermissionsModel>();

                var userid = authTokenSer.GetUserIDByToken(Token);
                if (userid > 0)
                {
                    var user = cmsUserSer.GetValidUserByID(userid);
                    if (user != null)
                    {
                        var permissionList = cmsUserSer.GetPermissionByUseID(user.ID, siteID);
                        if (permissionList != null && permissionList.Count > 0)
                        {
                            foreach (var item in permissionList)
                            {
                                var entity = new PermissionsModel();
                                entity.Desc = item.Desc;
                                entity.ID = item.ID;
                                entity.Name = item.Name;
                                entity.SiteID = item.SiteID;
                                returnList.Add(entity);
                            }
                        }
                    }

                    result.Code = CodeEnum.Success;
                    result.Data = returnList;

                }
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
                result.Code = CodeEnum.Error;
            }

            return result;
        }

        #endregion

        #region 判断传过来用户是否有权限
        /// <summary>
        /// 判断指定用户是否有权限
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="permissionName"></param>
        /// <param name="siteID"></param>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public ResponseModel<bool> AppointHasPermission(long userID, string permissionName, int? siteID = 0)
        {
            ResponseModel<bool> result = new ResponseModel<bool>();
            try
            {
                result.Data = cmsUserSer.HavePermission(userID, permissionName, siteID);
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
                result.Code = CodeEnum.Error;
            }
            return result;
        }

        #endregion 

    }
}
