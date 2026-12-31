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
    public class WeChatArticleWeeklyCountRepo : CustomStatisticsWeeklyAndMonthlyBaseRepository_Mongo<WeChatArticleCount, string>
    {
        public WeChatArticleWeeklyCountRepo() : base(collectionName: "WeChatArticleWeeklyCount") { }
        public override UpdateDefinition<WeChatArticleCount> UpdateOneSet(WeChatArticleCount entity)
        {
            return Update.Set(o => o.ReadUser, entity.ReadUser).Set(o => o.ReadCount, entity.ReadCount).Set(o => o.OriUser, entity.OriCount).Set(o => o.ShareUser, entity.ShareUser).Set(o => o.ShareCount, entity.ShareCount).Set(o => o.CollectUser, entity.CollectUser).Set(o => o.CollectCount, entity.CollectCount).Set(o=>o.HeadLineCount,entity.HeadLineCount).Set(o=>o.DisPathCount,entity.DisPathCount).Set(o=>o.TotalDisPathCount,entity.TotalDisPathCount);

        }

        public override void CountDailyData(ref WeChatArticleCount refEntity, WeChatArticleCount entity)
        {
            refEntity.ReadUser += entity.ReadUser;
            refEntity.ReadCount += entity.ReadCount;
            refEntity.OriUser += entity.OriUser;
            refEntity.OriCount += entity.OriCount;
            refEntity.ShareUser += entity.ShareUser;
            refEntity.ShareCount += entity.ShareCount;
            refEntity.CollectUser += entity.CollectUser;
            refEntity.CollectCount += entity.CollectCount;
            refEntity.HeadLineCount += entity.HeadLineCount;
            refEntity.DisPathCount = entity.DisPathCount;
            refEntity.TotalDisPathCount = entity.TotalDisPathCount;
        }
    }
}
