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
    public  class AppMemberActiveHourlyCountV2 : BaseWeChatStatisticsEntity<string>
    {
        public string MallName { get; set; }
        public DateTime CreateTime { get; set; }
        public string AppSettingID { get; set; }

        public long Count { get; set; }
        public long Hour { get; set; }
        public long Type { get; set; }
    }
}
