using Mallcoo.LiteApp.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class GetWxMiniAppsRequest
    {
        /// <summary>
        /// 小程序的昵称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 线上版本
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 当前状态
        /// </summary>
        public State State { get; set; }

        /// <summary>
        /// 每页条数
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 页吗
        /// </summary>
        public int PageIndex { get; set; }

        public long ID { get; set; }

        /// <summary>
        /// 冗余当前小程序的版本
        /// </summary>
        public string CurrentVersion { get; set; }

        /// <summary>
        /// 冗余当前状态
        /// </summary>
        public ReleaseState CurrentState { get; set; }

        /// <summary>
        /// 是否标准
        /// </summary>
        public VersionType VersionType { get; set; }

        /// <summary>
        /// 是否正式
        /// </summary>
        public ReleaseType ReleaseType { get; set; }

        /// <summary>
        /// AppId
        /// </summary>
        public string AppId { get; set; }
    }

    public class GetAliMiniAppsRequest
    {
        /// <summary>
        /// 小程序的昵称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 线上版本
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 当前状态
        /// </summary>
        public State State { get; set; }

        /// <summary>
        /// 每页条数
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 页吗
        /// </summary>
        public int PageIndex { get; set; }

        public long ID { get; set; }

        /// <summary>
        /// 冗余当前小程序的版本
        /// </summary>
        public string CurrentVersion { get; set; }

        /// <summary>
        /// 冗余当前状态
        /// </summary>
        public ReleaseState CurrentState { get; set; }

        /// <summary>
        /// 是否标准
        /// </summary>
        public VersionType VersionType { get; set; }

        /// <summary>
        /// 是否正式
        /// </summary>
        public ReleaseType ReleaseType { get; set; }

        /// <summary>
        /// AppId
        /// </summary>
        public string AppId { get; set; }
    }

    /// <summary>
    /// 云闪付添加普通二维码
    /// </summary>
    public class GetYunshanfuMiniAppsRequest
    {
        /// <summary>
        /// 小程序的昵称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 当前状态
        /// </summary>
        public State State { get; set; }

        /// <summary>
        /// 每页条数
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 页吗
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 小程序ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 是否标准
        /// </summary>
        public VersionType VersionType { get; set; }

        /// <summary>
        /// 是否正式
        /// </summary>
        public ReleaseType ReleaseType { get; set; }
    }
}