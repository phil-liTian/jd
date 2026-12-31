using Mc.Custom.Enum.DataSync;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.DataSync
{
    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ProjectDataSyncLog : IAutoIncr<long>
    {
        /// <summary>
        /// 
        /// </summary>
        public ProjectDataSyncLog()
        {
            SyncTime = DateTime.Now;
            LastSyncTime = DateTime.Now;
        }
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 项目code
        /// </summary>
        public string ProjectCode { get; set; }
        /// <summary>
        /// 项目名称
        /// </summary>
        public string ProjectName { get; set; }
        /// <summary>
        /// 商场
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 本地化crm mallid
        /// </summary>
        public long PrivateMid { get; set; }
        /// <summary>
        /// 线下同步结果
        /// </summary>
        public DataSyncStatus OfflineSyncStatus { get; set; }
        /// <summary>
        /// 线上同步结果
        /// </summary>
        public DataSyncStatus OnlineSyncStatus { get; set; }
        /// <summary>
        /// 线下失败原因
        /// </summary>
        public string OfflineErrMsg { get; set; }
        /// <summary>
        /// 线上失败原因
        /// </summary>
        public string OnlineErrMsg { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SyncTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LastSyncTime { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }
    }
}
