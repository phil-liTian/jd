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
    public  class RegisterUserDailyCountV2 : BaseWeChatStatisticsEntity<string>
    {
        public string MallName { get; set; }
        public string ShopID { get; set; }
        public string ShopName { get; set; }

        public string MallAreaID { get; set; }

        public string MallAreaName { get; set; }

    
        public string AppSettingID { get; set; }

        public long Count { get; set; }

        public long IOSCount { get; set; }

        public long AndroidCount { get; set; }

        public long LAPPCount { get; set; }
        public long WXCount { get; set; }
        public long KouBeiCount { get; set; }
        public long DianPingCount { get; set; }
        public double Avg { get; set; }

    }
}
