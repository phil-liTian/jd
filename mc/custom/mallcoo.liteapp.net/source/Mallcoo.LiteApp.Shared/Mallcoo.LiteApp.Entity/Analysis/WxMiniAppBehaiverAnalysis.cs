using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Entity
{
    /// <summary>
    /// 微信行为数据分析
    /// </summary>
    public class WxMiniAppBehaiverAnalysis : BaseEntity, IAutoIncr<long>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public WxMiniAppBehaiverAnalysis()
        {
        }

        /// <summary>
        /// 主键id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 小程序appid
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 计算时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime AccessDate { get; set; }

        /// <summary>
        /// 累计用户数
        /// </summary>
        public long VisitTotal { get; set; }

        /// <summary>
        /// 转发次数
        /// </summary>
        public long SharePv { get; set; }

        /// <summary>
        /// 转发人数
        /// </summary>
        public long ShareUv { get; set; }

        /// <summary>
        /// 打开次数
        /// </summary>
        public long SessionCnt { get; set; }

        /// <summary>
        /// 访问次数
        /// </summary>
        public long VisitPv { get; set; }

        /// <summary>
        /// 访问人数
        /// </summary>
        public long VisitUv { get; set; }

        /// <summary>
        /// 新用户数
        /// </summary>
        public long VisitUvNew { get; set; }

        /// <summary>
        /// 人均停留时长
        /// </summary>
        public float StayTimeUv { get; set; }

        /// <summary>
        /// 次均停留时长
        /// </summary>
        public float StayTimeSession { get; set; }

        /// <summary>
        /// 平均访问深度
        /// </summary>
        public float VisitDepth { get; set; }
    }

    public class BehaiverAnalysisData
    {
        public BehaiverAnalysisData()
        {
            IndexDataList = new List<IndexData>();
            DateList = new List<string>();
        }

        public List<string> DateList { get; set; }
        public List<IndexData> IndexDataList { get; set; }
    }

    public class IndexData
    {
        public string Index { get; set; }

        public List<string> IndexValues { get; set; }
    }
}
