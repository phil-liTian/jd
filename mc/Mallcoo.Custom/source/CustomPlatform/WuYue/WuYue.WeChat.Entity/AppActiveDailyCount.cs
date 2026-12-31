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
    public class AppActiveDailyCount : BaseWeChatStatisticsEntity<string>
    {
        public string MallName { get; set; }
        public DateTime CreateTime { get; set; }
        public string AppSettingID { get; set; }
        public long InstallTotalCount { get; set; }
        public long ActiveCount { get; set; }
        public double ActiveRate { get; set; }
        public int Type { get; set; }
        public long ArticleReader { get; set; }
        public double ArticleReaderRate { get; set; }
    }
}
