using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.WeChat.Repository;

namespace WuYue.WeChat.Service
{
   public  class WeChatSourceChannelCountSubService: WeChatSourceChannelCountService
    {
        public WeChatSourceChannelCountSubService()
        {
            weChatSourceChannelCountRepo = RepositoryContainer.Resolve<WuYue.WeChat.Repository.Custom.WeChatSourceChannelCountRepo>();
            weChatSourceChannelWeeklyCountRepo = RepositoryContainer.Resolve<WuYue.WeChat.Repository.Custom.WeChatSourceChannelWeeklyCountRepo>();
            weChatSourceChannelMonthlyCountRepo = RepositoryContainer.Resolve<WuYue.WeChat.Repository.Custom.WeChatSourceChannelMonthlyCountRepo>();
        }
    }
}
