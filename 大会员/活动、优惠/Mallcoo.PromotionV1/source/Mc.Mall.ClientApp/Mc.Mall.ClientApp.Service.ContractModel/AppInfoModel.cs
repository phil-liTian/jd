using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// App 信息
    /// </summary>
    public class AppInfoModel
    {
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 操作系统类型
        /// </summary>
        public MobileOSType OSType { get; set; }

        /// <summary>
        /// ProjectApp（项目APP信息配置）ID
        /// </summary>
        public long ProjectAppID { get; set; }

        /// <summary>
        /// 百度推送Key
        /// </summary>
        public string PushKey { get; set; }

        /// <summary>
        /// 百度推送Secret
        /// </summary>
        public string PushSecret { get; set; }

        /// <summary>
        /// App文件最终下载地址
        /// </summary>
        public string AppUrl { get; set; }

        /// <summary>
        /// update站点下载地址
        /// </summary>
        public string UpdateDownloadUrl { get; set; }

        public Status Status { get; set; }
    }

    public class GetAppInfoRequest : RequestModel
    {
        /// <summary>
        /// ProjectApp的ID
        /// </summary>
        public int ProjectAppID { get; set; }

        /// <summary>
        /// 操作系统类型
        /// </summary>
        public MobileOSType MobileOSType { get; set; }
    }

    public class GetAppInfoResponse : ResponseModel<List<AppInfoModel>>
    {

    }
}
