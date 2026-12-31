using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Enum
{
    /// <summary>
    /// 小程序权限点
    /// </summary>
    public enum LiteAppPermissionList
    {
        /// <summary>
        /// 小程序编辑
        /// </summary>
        LiteAppEdit,
        /// <summary>
        /// 小程序列表
        /// </summary>
        LiteAppList,
        /// <summary>
        /// 小程序模板编辑
        /// </summary>
        TemplateEdit,
        /// <summary>
        /// 小程序模板列表
        /// </summary>
        TemplateList,
        /// <summary>
        /// 普通二维码设置
        /// </summary>
        QrCodeSet,
        /// <summary>
        /// 体验者编辑
        /// </summary>
        ExperienceEdit,

        /// <summary>
        /// 配置文件列表
        /// </summary>
        LiteAppConfigList,

        /// <summary>
        /// 配置文件编辑
        /// </summary>
        LiteAppConfigEdit,
        /// <summary>
        /// 认证文件列表
        /// </summary>
        AuthFileList,
        /// <summary>
        /// 认证文件编辑
        /// </summary>
        AuthFileEdit,
        /// <summary>
        /// 二维码域名配置列表
        /// </summary>
        QRCodeConfigList,
        /// <summary>
        /// 二维码域名配置编辑
        /// </summary>
        QRCodeConfigEdit,

        /// <summary>
        /// 访问来源分布分析
        /// </summary>
        VisitDistributionAnalysis,

        /// <summary>
        /// 页面访问分析
        /// </summary>
        VisitPageAnalysis,

        /// <summary>
        /// 行为分析
        /// </summary>
        BehaiverAnalysis,

        #region 直播间管理

        /// <summary>
        /// 直播间管理
        /// </summary>
        LiveRoomManage,

        /// <summary>
        /// 直播间列表查询
        /// </summary>
        LiveRoomList,

        #endregion
        #region
        PermissionControl,
        #endregion
    }
}
