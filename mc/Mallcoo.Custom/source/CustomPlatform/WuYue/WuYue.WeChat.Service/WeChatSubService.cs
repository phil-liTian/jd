using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.WeChat.Repository.Custom;

namespace WuYue.WeChat.Service
{
    public class WeChatSubService : WeChatService
    {
        public WeChatSubService()
        {
            appUserRegisterDailyCountRepo = RepositoryContainer.Resolve<AppUserRegisterDailyCountRepo>();
            appUserRegisterWeeklyCountRepo = RepositoryContainer.Resolve<AppUserRegisterWeeklyCountRepo>();
            weChatArticleDailyCountRepo = RepositoryContainer.Resolve<WeChatArticleDailyCountRepo>();
            weChatArticleWeeklyCountRepo = RepositoryContainer.Resolve<WeChatArticleWeeklyCountRepo>();
        }
    }
}
