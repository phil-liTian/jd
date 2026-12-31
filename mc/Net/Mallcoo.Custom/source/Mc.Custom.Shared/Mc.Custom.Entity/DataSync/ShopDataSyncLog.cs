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
    /// 商户同步记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ShopDataSyncLog : IAutoIncr<long>
    {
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
        /// 店铺名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 店铺code
        /// </summary>
        public string ShopCode { get; set; }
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
        public string OnlineCommercialID { get; set; }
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
        /// 线下店铺ID Crm
        /// </summary>
        public long OfflineShopID { get; set; }
        /// <summary>
        /// 线上店铺ID MP
        /// </summary>
        public long OnlineShopID { get; set; }
        /// <summary>
        /// 线下同步结果 Crm
        /// </summary>
        public DataSyncStatus OfflineSyncStatus { get; set; }
        /// <summary>
        /// 线上同步结果 MP
        /// </summary>
        public DataSyncStatus OnlineSyncStatus { get; set; }
        /// <summary>
        /// 商户外部ID
        /// </summary>
        public DataSyncStatus DevSyncStatus { get; set; }
        /// <summary>
        /// 线下失败原因 Crm
        /// </summary>
        public string OfflineErrMsg { get; set; }
        /// <summary>
        /// 线上失败原因 MP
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
