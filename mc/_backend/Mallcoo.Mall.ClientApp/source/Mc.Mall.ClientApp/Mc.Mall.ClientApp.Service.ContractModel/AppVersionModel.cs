using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 版本管理
    /// </summary>
    public class AppVersionModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 数据渠道来源
        /// </summary>
        public DataSource AppDataSource { get; set; }

        /// <summary>
        /// ProjectAPP(项目APP信息配置)ID
        /// </summary>
        public long ProjectAPPID { get; set; }

        /// <summary>
        /// AppInfo(App信息)的ID
        /// </summary>
        public long AppInfoID { get; set; }

        /// <summary>
        /// AppInfo的Name
        /// </summary>
        public string AppInfoName { get; set; }

        /// <summary>
        /// 版本
        /// </summary>
        public int Version { get; set; }

        /// <summary>
        /// 版本名称
        /// </summary>
        public string VersionName { get; set; }

        /// <summary>
        /// 升级内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 最低版本号
        /// </summary>
        public int MinVersion { get; set; }

        /// <summary>
        /// 最低版本名称
        /// </summary>
        public string MinVersionName { get; set; }

        /// <summary>
        /// 最低版升级内容
        /// </summary>
        public string MinContent { get; set; }

        /// <summary>
        /// apk名称
        /// </summary>
        public string ApkName { get; set; }

        /// <summary>
        /// 下载地址
        /// </summary>
        public string URL { get; set; }
    }

    public class GetAppVersionRequest : RequestModel
    {
        /// <summary>
        /// ProjectApp的ID
        /// </summary>
        //[DataMember(Name = "appId")]
        public int appId { get; set; }

        /// <summary>
        /// 数据来源
        /// </summary>
        //[DataMember(Name = "ds")]
        public DataSource ds { get; set; }
    }

    public class GetAppVersionResponse : ResponseModel<AppVersionModel>
    {

    }
}
