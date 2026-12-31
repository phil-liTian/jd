using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 版本管理
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AppVersion_SP : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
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

        /// <summary>
        /// 记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        public Status Status { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public AppVersion_SP()
        {
            Version = 0;
            MinVersion = 0;
            Status = Status.Normal;
            AppDataSource = DataSource.Android;
            CreateTime = DateTime.Now;

        }

    }
}
