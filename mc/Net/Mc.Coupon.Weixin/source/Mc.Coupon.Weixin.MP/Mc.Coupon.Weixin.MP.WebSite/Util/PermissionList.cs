using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Coupon.Weixin.MP.WebSite.Util
{
    /// <summary>
    /// 权限点
    /// </summary>
    public enum PermissionList
    {
        /// <summary>
        /// 编辑微信配置
        /// </summary>
        EditWxConfig,
        /// <summary>
        /// 券规则可操作列表页
        /// </summary>
        RuleOptionList,
        /// <summary>
        /// 券规则操作权限
        /// </summary>
        RuleOption,
        /// <summary>
        /// 券规则商场列表页
        /// </summary>
        RuleList,
        /// <summary>
        /// 同步所有数据按钮权限
        /// </summary>
        SyncAllData,

        /// <summary>
        /// 核销结果通知三方配置
        /// </summary>
        UseNoticeConfig,
    }
}