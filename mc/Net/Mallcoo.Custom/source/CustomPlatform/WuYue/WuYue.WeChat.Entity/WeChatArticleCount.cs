using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.WeChat.Entity
{
    [Serializable]
    [BsonIgnoreExtraElements]
    public  class WeChatArticleCount : BaseWeChatStatisticsEntity<string>
    {
        public string MallName { get; set; }
       
        public long ReadUser { get; set; }

        public long ReadCount { get; set; }
        public long OriUser { get; set; }
        public long OriCount { get; set; }
        public long ShareUser { get; set; }
        public long ShareCount { get; set; }
        public long CollectUser { get; set; }
        public long CollectCount { get; set; }
        public long TargetUser { get; set; }

        public long DisPathCount { get; set; }

        public long TotalDisPathCount { get; set; }

       public long HeadLineCount { get; set; }
        public long AvgCount { get; set; }
    }
}
