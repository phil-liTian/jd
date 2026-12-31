using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Core;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    public class CustomerCategoryChosenController : BaseApiController
    {


        #region  查询
        /// <summary>
        /// 分类精选根据条件查询
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="ifPaging"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermissions]
        [CheckUltraVires]
        public Result GetListByMallID(long? mallId, bool ifPaging = false, int pageIndex = 1, int pageSize = 10)
        {
            long count = 0;
            return Business.CustomerCategoryChosenBusiness.GetInstance.GetList(out count, mallId, ifPaging, pageIndex, pageSize);
        }

        #endregion 

        #region 新增

        /// <summary>
        /// 分类精选新增 
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.CustomerCategoryChosenEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result AddEntity(CustomerCategory entity)
        {
            return Business.CustomerCategoryChosenBusiness.GetInstance.AddEntity(entity);
        }

        #endregion 

        #region 删除

        /// <summary>
        /// 删除指定分类精选
        /// </summary>
        /// <param name="chosenCategoryList"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.CustomerCategoryChosenEdit)]
        [HttpPost]
        public Result UpdateEntity(List<CustomerCategory> entityList)
        {
            var hasVires = CheckLoginUtil.CheckCurrentUserHasMallPermission(mallID: Convert.ToInt64(entityList?.FirstOrDefault()?.MallID ?? 0));
            if (!hasVires)
            {
                return Result.Error(CodeEnum.Error, "无权限");
            }
            return Business.CustomerCategoryChosenBusiness.GetInstance.UpdateEntity(entityList);
        }

        #endregion

        #region 公共库

        /// <summary>
        /// 分类精选根据条件查询
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="ifPaging"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermissions(PermissionType.PCL_CustomerCategoryChosenList)]
        [CheckUltraViresPCL]
        public Result GetListByMallIDPCL(long? mallId, bool ifPaging = false, int pageIndex = 1, int pageSize = 10)
        {
            long count = 0;
            return Business.CustomerCategoryChosenBusiness.GetInstance.GetList(out count, mallId, ifPaging, pageIndex, pageSize);
        }

        /// <summary>
        /// 分类精选新增 
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OperateTool)]
        [HttpPost]
        [CheckUltraViresPCL]
        public Result AddEntityForPCL(CustomerCategory entity)
        {
            return Business.CustomerCategoryChosenBusiness.GetInstance.AddEntity(entity);
        }

        /// <summary>
        /// 删除指定分类精选
        /// </summary>
        /// <param name="chosenCategoryList"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OperateTool)]
        [HttpPost]
        [CheckUltraViresPCL]
        public Result UpdateEntityForPCL(List<CustomerCategory> entityList)
        {
            return Business.CustomerCategoryChosenBusiness.GetInstance.UpdateEntity(entityList);
        }
        #endregion
    }
}
