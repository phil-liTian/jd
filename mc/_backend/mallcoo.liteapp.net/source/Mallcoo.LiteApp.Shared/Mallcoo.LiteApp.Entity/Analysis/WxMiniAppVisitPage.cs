using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Entity
{
    public class WxMiniAppVisitPageSum : BaseEntity, IAutoIncr<long>
    {
        public WxMiniAppVisitPageSum()
        {
            DataList = new List<VisitPageDataItem>();
        }

        [BsonId]
        public long ID { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime AccessDate { get; set; }

        public List<VisitPageDataItem> DataList { get; set; }
        
    }

    public class WxMiniAppVisitPage : WxMiniAppVisitPageSum
    {
        public string AppId { get; set; }
    }

    public class VisitPageDataItem
    {
        /// <summary>
        /// 页面路径
        /// </summary>
        public string PagePath { get; set; }

        /// <summary>
        /// 访问次数
        /// </summary>
        public long PageVisitPv { get; set; }

        /// <summary>
        /// 访问人数
        /// </summary>
        public long PageVisitUv { get; set; }

        /// <summary>
        /// 次均停留时长
        /// </summary>
        public float PageStaytimePv { get; set; }

        /// <summary>
        /// 进入页次数
        /// </summary>
        public long EntryPagePv { get; set; }

        /// <summary>
        /// 退出页次数
        /// </summary>
        public long ExitPagePv { get; set; }

        /// <summary>
        /// 转发次数
        /// </summary>
        public long PageSharePv { get; set; }

        /// <summary>
        /// 转发人数
        /// </summary>
        public long PageShareUv { get; set; }
    }

    public class VisitPageDataItemExt : VisitPageDataItem
    {
        public string ExitPageRate { get; set; }
    }
}
