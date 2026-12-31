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
    /// 业态同步日志
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CommercialDataSyncLog : IAutoIncr<long>
    {
        /// <summary>
        /// 
        /// </summary>
        public CommercialDataSyncLog()
        {
            SyncTime = DateTime.Now;
            LastSyncTime = DateTime.Now;
            ParentCommercialName = "";
            ParentCommercialCode = "";
            ParentOnlineCommercialID = "";
            ParentOfflineCommercialID = "";
        }
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 本地化crm mallid
        /// </summary>
        public long PrivateMid { get; set; }
        /// <summary>
        /// 业态名称
        /// </summary>
        public string CommercialName { get; set; }
        /// <summary>
        /// 二级业态code
        /// </summary>
        public string CommercialCode { get; set; }
        /// <summary>
        /// 业态ID
        /// </summary>
        public string CommercialID { get; set; }
        /// <summary>
        /// 父级业态名称
        /// </summary>
        public string ParentCommercialName { get; set; }
        /// <summary>
        /// 父级业态编码
        /// </summary>
        public string ParentCommercialCode { get; set; }
        /// <summary>
        /// 父级业态ID
        /// </summary>
        public string ParentOnlineCommercialID { get; set; }
        /// <summary>
        /// 业态等级1|2
        /// </summary>
        public string CommercialLevel { get; set; }
        /// <summary>
        /// 线下业态ID Crm
        /// </summary>
        public string OfflineCommercialID { get; set; }
        /// <summary>
        /// 线下父级业态ID
        /// </summary>
        public string ParentOfflineCommercialID { get; set; }
        /// <summary>
        /// 线上业态ID MP
        /// </summary>
        public string OnlineCommercialID { get; set; }
        /// <summary>
        /// 线下同步状态Crm MP
        /// </summary>
        public DataSyncStatus OfflineSyncStatus { get; set; }
        /// <summary>
        /// 线上同步状态 MP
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
        /// 同步时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SyncTime { get; set; }
        /// <summary>
        /// 最后同步时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LastSyncTime { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }
    }
}
