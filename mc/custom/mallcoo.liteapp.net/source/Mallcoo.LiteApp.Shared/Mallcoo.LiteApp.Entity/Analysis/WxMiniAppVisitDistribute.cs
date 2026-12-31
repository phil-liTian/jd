using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Entity
{
    public class WxMiniAppVisitDistributeSum : BaseEntity, IAutoIncr<long>
    {
        public WxMiniAppVisitDistributeSum()
        {
            AccessSourceSessionCnt = new List<DistributeDataItem>();
            AccessStaytimeInfo = new List<DistributeDataItem>();
            AccessDepthInfo = new List<DistributeDataItem>();
        }

        [BsonId]
        public long ID { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime AccessDate { get; set; }

        /// <summary>
        /// 访问来源分布	
        /// </summary>
        public List<DistributeDataItem> AccessSourceSessionCnt { get; set; }

        /// <summary>
        /// 访问时长分布	
        /// </summary>
        public List<DistributeDataItem> AccessStaytimeInfo { get; set; }

        /// <summary>
        /// 访问深度的分布	
        /// </summary>
        public List<DistributeDataItem> AccessDepthInfo { get; set; }
    }

    public class WxMiniAppVisitDistribute : WxMiniAppVisitDistributeSum
    {
        public string AppId { get; set; }
    }
    
    public class DistributeDataItem
    {
        public int Key { get; set; }
        public int Value { get; set; }
    }

    public class VisitDistributeStaticsData
    {
        /// <summary>
        /// 访问来源分布	
        /// </summary>
        public List<int> AccessSourceSessionCnt { get; set; }

        /// <summary>
        /// 访问时长分布	
        /// </summary>
        public List<int> AccessStaytimeInfo { get; set; }

        /// <summary>
        /// 访问深度的分布	
        /// </summary>
        public List<int> AccessDepthInfo { get; set; }
    }
}
