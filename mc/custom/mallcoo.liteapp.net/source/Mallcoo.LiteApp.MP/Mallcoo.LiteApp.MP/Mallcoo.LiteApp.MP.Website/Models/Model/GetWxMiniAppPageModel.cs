using Mallcoo.LiteApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    /// <summary>
    /// 小程序列表查询
    /// </summary>
    public class GetWxMiniAppPageModel
    {
        public Pager<GetWxMiniAppPageEntity> MiniApps { get; set; }
    }

    /// <summary>
    /// 小程序实体
    /// </summary>
    public class GetWxMiniAppPageEntity
    {
        /// <summary>
        /// 小程序ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// Icon url
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// appid
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 小程序的名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 当前生产环境的版本
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// 冗余当前小程序的版本
        /// </summary>
        public string CurrentVersion { get; set; }

        /// <summary>
        /// 冗余当前状态
        /// </summary>
        public string CurrentStateString { get; set; }

        /// <summary>
        /// 当前状态
        /// </summary>
        public int CurrentState { get; set; }

        /// <summary>
        /// 可见性
        /// </summary>
        public string VisibilityString { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商城的名称
        /// </summary>
        public string MallName { get; set; }

        public List<MallData> Malls { get; set; }

        /// <summary>
        /// 冗余字段，是否是回滚
        /// </summary>
        public bool IsRevert { get; set; }

        /// <summary>
        /// 模板ID
        /// </summary>
        public long TemplateID { get; set; }

        /// <summary>
        /// 开放平台小程序ID
        /// </summary>
        public long Op_TemplateID { get; set; }

        /// <summary>
        /// 小程序配置
        /// </summary>
        public long ConfigID { get; set; }

        /// <summary>
        /// 审核相关提示
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 更新人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        public DateTime? LastUpdateTime { get; set; }

        /// <summary>
        /// 是否支持模板跳转小程序
        /// </summary>
        public bool? IsCanJump { get; set; }

        public string DomainState { get; set; }

        public string IsAppliedLiveText { get; set; }

        public string VersionTypeString { get; set; }

        public string ReleaseTypeString { get; set; }

        /// 申请隐私接口是否成功
        /// </summary>
        public String PrivacyInterfaceApplySuccess { get; set; }

        /// <summary>
        /// 排除的AppId
        /// </summary>
        public List<string> ExceptPluginList { get; set; }

    }

    /// <summary>
    /// 小程序列表查询
    /// </summary>
    public class GetAliMiniAppPageModel
    {
        public Pager<GetAliMiniAppPageEntity> MiniApps { get; set; }
    }

    /// <summary>
    /// 小程序实体
    /// </summary>
    public class GetAliMiniAppPageEntity
    {
        /// <summary>
        /// 小程序ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// Icon url
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// appid
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 小程序的名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 当前生产环境的版本
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// 冗余当前小程序的版本
        /// </summary>
        public string CurrentVersion { get; set; }

        /// <summary>
        /// 冗余当前状态
        /// </summary>
        public string CurrentStateString { get; set; }

        /// <summary>
        /// 当前状态
        /// </summary>
        public int CurrentState { get; set; }

        /// <summary>
        /// 可见性
        /// </summary>
        public string VisibilityString { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商城的名称
        /// </summary>
        public string MallName { get; set; }

        public List<MallData> Malls { get; set; }

        /// <summary>
        /// 冗余字段，是否是回滚
        /// </summary>
        public bool IsRevert { get; set; }

        /// <summary>
        /// 模板ID
        /// </summary>
        public long TemplateID { get; set; }

        /// <summary>
        /// 开放平台小程序ID
        /// </summary>
        public long Op_TemplateID { get; set; }

        /// <summary>
        /// 小程序配置
        /// </summary>
        public long ConfigID { get; set; }

        /// <summary>
        /// 审核相关提示
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 更新人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        public DateTime? LastUpdateTime { get; set; }

        /// <summary>
        /// 是否支持模板跳转小程序
        /// </summary>
        public bool? IsCanJump { get; set; }

        public string DomainState { get; set; }


        public string VersionTypeString { get; set; }

        public string ReleaseTypeString { get; set; }

    }

    /// <summary>
    /// 小程序列表查询
    /// </summary>
    public class GetYunshanfuMiniAppPageModel
    {
        public Pager<GetYunshanfuMiniAppPageEntity> MiniApps { get; set; }
    }

    /// <summary>
    /// 小程序实体
    /// </summary>
    public class GetYunshanfuMiniAppPageEntity
    {
        /// <summary>
        /// 小程序ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// Icon url
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// appid
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 小程序的名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 当前状态
        /// </summary>
        public int CurrentState { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商城的名称
        /// </summary>
        public string MallName { get; set; }

        public List<MallData> Malls { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 更新人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        public DateTime? LastUpdateTime { get; set; }

        /// <summary>
        /// 冗余当前状态
        /// </summary>
        public string CurrentStateString { get; set; }

        public string VersionTypeString { get; set; }

        public string ReleaseTypeString { get; set; }
    }

}