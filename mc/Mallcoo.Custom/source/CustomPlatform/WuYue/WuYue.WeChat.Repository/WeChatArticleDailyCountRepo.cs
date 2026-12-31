using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.WeChat.Entity;
using WuYue.WeChat.Repository.Mongo;

namespace WuYue.WeChat.Repository
{
    public class WeChatArticleDailyCountRepo : MallcooStatisticsBaseRepository_Mongo<WeChatArticleCount, string>
    {
        public WeChatArticleDailyCountRepo() : base(collectionName: "WeChatArticleDailyCount")
        { }
    }
}