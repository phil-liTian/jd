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
    public class WeChatArticleDailyCountRepo : CustomStatisticsSubBaseRepository_Mongo<WeChatArticleCount, string>
    {
        public WeChatArticleDailyCountRepo() : base(collectionName: "WeChatArticleDailyCount") { }

        public override UpdateDefinition<WeChatArticleCount> UpdateOneSet(WeChatArticleCount entity)
        {
            return Update.Set(o => o.ReadUser, entity.ReadUser).Set(o => o.ReadCount, entity.ReadCount).Set(o => o.OriUser, entity.OriCount).Set(o => o.ShareUser, entity.ShareUser).Set(o => o.ShareCount, entity.ShareCount).Set(o => o.CollectUser, entity.CollectUser).Set(o => o.CollectCount, entity.CollectCount);
           
        }
    }
}
