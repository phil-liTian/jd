using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.WeChat.Repository.Mongo;
using WuYue.WeChat.Entity;

namespace WuYue.WeChat.Repository
{
   public  class WeChatSourceChannelMonthlyCountRepo: MallcooStatisticsBaseRepository_Mongo<WeChatSourceChannelCount, string>
    {
        public WeChatSourceChannelMonthlyCountRepo() : base(collectionName: "WeChatSourceChannelMonthlyCount")
        { }
    }
}
