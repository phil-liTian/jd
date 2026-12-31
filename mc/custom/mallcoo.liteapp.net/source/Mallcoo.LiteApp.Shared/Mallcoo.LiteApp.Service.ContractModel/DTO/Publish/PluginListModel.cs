using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO
{
    public class PluginListModel
    {
        public List<PluginListEntity> List { get; set; }
    }

    public class PluginListEntity
    {
        /// <summary>
        /// 插件名称
        /// </summary>
        public string PluginName { get; set; }

        /// <summary>
        /// 插件标记
        /// </summary>
        public string Tag { get; set; }

        /// <summary>
        /// 插件appid
        /// </summary>
        public string PluginAppId { get; set; }

        /// <summary>
        /// 版本号
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// 当前版本
        /// </summary>
        public string CurrentVersion { get; set; }

        /// <summary>
        /// 申请状态
        /// </summary>
        public int PluginApplyState { get; set; }

        /// <summary>
        /// 失败原因
        /// </summary>
        public string Reason { get; set; }

        /// <summary>
        /// 申请状态值
        /// </summary>
        public string PluginApplyStateText { get; set; }

        public bool IsInternal { get; set; }

        public bool CanUpgrade { get; set; }
    }

    public class PluginExtData
    {
        public string Version { get; set; }
        public string Provider { get; set; }
    }
}
