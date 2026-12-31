using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.WeChat.Entity;
using WuYue.WeChat.Repository.Mongo;

namespace WuYue.WeChat.Repository
{
   public class WeChatArticleDetailCountRepo : MallcooStatisticsBaseRepository_Mongo<WeChatArticleDetailCount, string>
    {
        public WeChatArticleDetailCountRepo() : base(collectionName: "WeChatArticleDetailCount") { }
        public async Task<List< WeChatArticleDetailCount>> GetListAsync(long mallId,DateTime time)
        {
            return await GetListAsync(o => o.MallID == mallId&&o.Date<time);
        }
    }
   
}
