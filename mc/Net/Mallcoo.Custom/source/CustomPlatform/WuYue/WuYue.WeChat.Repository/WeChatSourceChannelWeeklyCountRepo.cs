using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.WeChat.Repository.Mongo;
using WuYue.WeChat.Entity;

namespace WuYue.WeChat.Repository
{
   

    public class WeChatSourceChannelWeeklyCountRepo : MallcooStatisticsBaseRepository_Mongo<WeChatSourceChannelCount, string>
    {
        public WeChatSourceChannelWeeklyCountRepo() : base(collectionName: "WeChatSourceChannelWeeklyCount")
        { }
    }
}
