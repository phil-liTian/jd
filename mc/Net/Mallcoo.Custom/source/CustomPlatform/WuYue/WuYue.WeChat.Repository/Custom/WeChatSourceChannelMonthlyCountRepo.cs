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
   public  class WeChatSourceChannelMonthlyCountRepo : CustomStatisticsWeeklyAndMonthlyBaseRepository_Mongo<WeChatSourceChannelCount, string>
    {
        public WeChatSourceChannelMonthlyCountRepo() : base(collectionName: "WeChatSourceChannelCount") { }

        public override UpdateDefinition<WeChatSourceChannelCount> UpdateOneSet(WeChatSourceChannelCount entity)
        {
            return Update.Set(o => o.Count, entity.Count).Set(o => o.DateType, 3); ;

        }
        public override void CountDailyData(ref WeChatSourceChannelCount refEntity, WeChatSourceChannelCount entity)
        {
            refEntity.Count += entity.Count;
            refEntity.DateType = 3;
        }

    }
   
}
