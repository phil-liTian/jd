using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.WeChat.Entity
{
    [Serializable]
    [BsonIgnoreExtraElements]
  public class WeChatSourceChannelWeeklyCount : BaseWeChatStatisticsEntity<string>
    {
        public string MallName { get; set; }
        public long Count { get; set; }

        public SourceType Type { get; set; }

        public long DateType { get; set; }
    }
   
}
