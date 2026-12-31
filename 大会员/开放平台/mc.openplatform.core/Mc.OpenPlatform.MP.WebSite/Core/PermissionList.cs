using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.OpenPlatform.MP.WebSite.Core
{
    /// <summary>
    /// 权限点
    /// </summary>
    public enum PermissionList
    {
        /// <summary>
        /// [查询]权限分类与权限列表
        /// </summary>
        op_AuthorityClassifyAndAuthorityList,

        /// <summary>
        /// [新增]权限分类
        /// </summary>
        op_AddAuthorityClassify,

        /// <summary>
        /// [修改/删除]权限分类
        /// </summary>
        op_EditAuthorityClassify,

        /// <summary>
        /// [新增]权限
        /// </summary>
        op_AddAuthority,

        /// <summary>
        /// [修改/删除]权限
        /// </summary>
        op_EditAuthority,

        /// <summary>
        /// [新增]开发者
        /// </summary>
        op_AddDeveloper,

        /// <summary>
        /// [修改/删除]开发者
        /// </summary>
        op_EditDeveloper,

        /// <summary>
        /// [查询]开发者
        /// </summary>
        op_DeveloperList,

        /// <summary>
        /// [新增]应用
        /// </summary>
        op_AddApp,

        /// <summary>
        /// [修改/删除]应用
        /// </summary>
        op_EditApp,

        /// <summary>
        /// 【列表】应用类型
        /// </summary>
        op_AppTypeList,

        /// <summary>
        /// 【编辑】应用类型
        /// </summary>
        op_AppTypeEdit,

        /// <summary>
        /// 【列表】基础应用类型
        /// </summary>
        op_BaseAppTypeList,

        /// <summary>
        /// 【编辑】基础应用类型
        /// </summary>
        op_BaseAppTypeEdit,

        /// <summary>
        /// [查询]应用 
        /// </summary>
        op_AppList,

        /// <summary>
        /// 【查询】角色
        /// </summary>
        op_OpenRoleList,

        /// <summary>
        /// 【编辑】角色
        /// </summary>
        op_OpenRoleEdit,

        #region 商户权限点
        /// <summary>
        /// 商户外部ID关联 列表
        /// </summary>
        sp_ThirdPartyShopCodeList,

        /// <summary>
        /// 商户外部ID关联 编辑
        /// </summary>
        sp_ThirdPartyShopCodeEdit,

        /// <summary>
        /// 商户外部ID关联 批量编辑
        /// </summary>
        sp_ThirdPartyShopCodeBatchEdit,

        #endregion 

        /// <summary>
        /// 第三方开发者投放列表
        /// </summary>
        op_ThirdPartyPutInList,

        /// <summary>
        /// 第三方开发者投放编辑
        /// </summary>
        op_ThirdPartyPutInEdit,
        /// <summary>
        /// 接口日志
        /// </summary>
        op_ApiLog,
    }
}