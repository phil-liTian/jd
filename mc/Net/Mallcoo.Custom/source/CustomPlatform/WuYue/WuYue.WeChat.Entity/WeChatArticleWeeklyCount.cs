using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.WeChat.Entity
{
    [Serializable]
    [BsonIgnoreExtraElements]
    public  class WeChatArticleWeeklyCount : BaseWeChatStatisticsEntity<string>
    {
      
        public string MallName { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
      
        public long ReadUser { get; set; }

        public long ReadCount { get; set; }
        public long OriUser { get; set; }
        public long OriCount { get; set; }
        public long ShareUser { get; set; }
        public long ShareCount { get; set; }
        public long CollectUser { get; set; }
        public long CollectCount { get; set; }
        public long TargetUser { get; set; }
    }
}
