using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.WeChat.Entity;
using WuYue.WeChat.Repository.Mongo;

namespace WuYue.WeChat.Repository.Custom
{
    public  class WeChatSourceChannelCountRepo : CustomStatisticsSubBaseRepository_Mongo<WeChatSourceChannelCount, string>
    {
        public WeChatSourceChannelCountRepo() : base(collectionName: "WeChatSourceChannelCount")
        { }

        public override UpdateDefinition<WeChatSourceChannelCount> UpdateOneSet(WeChatSourceChannelCount entity)
        {
            return Update.Set(o => o.Type, entity.Type).Set(o => o.Count, entity.Count);
        }
    }
}
