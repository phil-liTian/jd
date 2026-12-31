using Mallcoo.LiteApp.Enum;

namespace Mallcoo.LiteApp.MP.Models
{
    public class ExportWxMiniAppsRequest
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
        /// ID
        /// </summary>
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

    public class ExportAliMiniAppsRequest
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
        /// ID
        /// </summary>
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
    /// 导出云闪付小程序
    /// </summary>
    public class ExportYunshanfuMiniAppsRequest
    {
        /// <summary>
        /// 小程序的昵称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 是否正式
        /// </summary>
        public ReleaseType ReleaseType { get; set; }
    }
}