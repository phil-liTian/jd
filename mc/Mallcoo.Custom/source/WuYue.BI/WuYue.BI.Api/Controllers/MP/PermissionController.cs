using Mc.MPUserIdentity.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using WuYue.BI.Api.Util;
using WuYue.BI.ContractModel;

namespace WuYue.BI.Api.Controllers.MP
{
    /// <summary>
    /// 权限点
    /// </summary>
    [RoutePrefix("api/permission")]
    public class PermissionController : BaseApiController
    {
        /// <summary>
        /// 当前登录用户的所有权限点
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("userpermission")]
        public WuYue.BI.ContractModel.ResponseModel<List<PermissionsModel>> UserPermission()
        {
            return new ContractModel.ResponseModel<List<PermissionsModel>>
            {
                Data = CheckLoginUtil.GetUserPermission()
            };
        }

        /// <summary>
        /// 是否有权限
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public WuYue.BI.ContractModel.ResponseModel<bool> IsHasPermission(PermissionsRequest request)
        {
            return new ContractModel.ResponseModel<bool>
            {
                Data = CheckLoginUtil.IsHasPermission(string.Join(",", request.Permissions))
            };
        }

        /// <summary>
        /// 是否有权限，返回每个权限点的结果
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("ishaspermissions")]
        public WuYue.BI.ContractModel.ResponseModel<Dictionary<string, bool>> IsHasPermissions(PermissionsRequest request)
        {
            var result = new Dictionary<string, bool>();
            string cacheKey = "Permissions_" + CMSUser.ID;
            HashSet<string> userPermissions;
            //var obj = HttpRuntime.Cache.Get(cacheKey);
            //if (obj == null)
            //{
            var _list = CheckLoginUtil.GetUserPermission().Select(o => o.Name);
            userPermissions = new HashSet<string>();
            foreach (var item in _list)
            {
                if (item.Contains("WuYueParkBI"))
                {
                    userPermissions.Add(item);
                }
            }
            ////活跃缓存30分钟
            //HttpRuntime.Cache.Insert(cacheKey, userPermissions, null, System.Web.Caching.Cache.NoAbsoluteExpiration, new TimeSpan(0, 30, 0));
            //}
            //else
            //{
            //    userPermissions = obj as HashSet<string>;
            //}
            foreach (var item in request.Permissions)
            {
                if (userPermissions.Contains(item))
                {
                    result.Add(item, true);
                }
                else
                {
                    result.Add(item, false);
                }
            }
            return new ContractModel.ResponseModel<Dictionary<string, bool>>
            {
                Data = result
            };
        }

        /// <summary>
        /// 查询全部权限点
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("getpermissions")]
        public WuYue.BI.ContractModel.ResponseModel<List<string>> GetPermissions()
        {
            var result = new List<string>();
            //string cacheKey = "Permissions_" + CMSUser.ID;
            //var obj = HttpRuntime.Cache.Get(cacheKey);
            //if (obj == null)
            //{
            var _list = CheckLoginUtil.GetUserPermission().Select(o => o.Name);
            foreach (var item in _list)
            {
                if (item.Contains("WuYueParkBI"))
                {
                    result.Add(item);
                }
            }
            ////活跃缓存30分钟
            //HttpRuntime.Cache.Insert(cacheKey, userPermissions, null, System.Web.Caching.Cache.NoAbsoluteExpiration, new TimeSpan(0, 30, 0));
            //}
            return new ContractModel.ResponseModel<List<string>>
            {
                Data = result
            };
        }
    }
}
