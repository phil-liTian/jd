using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.AppStore.ClientApp.WebSite.Util
{
    public enum PermissionList
    {
        #region 插件管理
        /// <summary>
        /// 基础配置管理
        /// </summary>
        PlugInBasicConfigManger,

        /// <summary>
        /// 插件管理 新增or编辑
        /// </summary>
        PlugInEdit,

        /// <summary>
        /// 插件详情
        /// </summary>
        PlugInDetail,

        /// <summary>
        /// 插件列表
        /// </summary>
        PlugInList,

        /// <summary>
        /// 插件管理列表
        /// </summary>
        PlugInManagementList,

        #region 商场插件
        /// <summary>
        /// 插件列表
        /// </summary>
        MallPlugInList,

        /// <summary>
        /// 插件管理
        /// </summary>
        MallPlugInManage,

        /// <summary>
        /// 插件详情编辑(上传结算流水等)
        /// </summary>
        MallPlugInDetailEdit,

        /// <summary>
        /// 插件编辑
        /// </summary>
        MallPlugInEdit,

        /// <summary>
        /// 我的插件
        /// </summary>
        MyMallPlugIn,


        /// <summary>
        /// 导出已购买的应用
        /// </summary>
        ExportMallPlugin,

        /// <summary>
        /// 订单列表
        /// </summary>
        PluginOrderList,

        /// <summary>
        /// 订单明细
        /// </summary>
        PluginOrderDetail,
        #endregion
        #endregion
    }
}