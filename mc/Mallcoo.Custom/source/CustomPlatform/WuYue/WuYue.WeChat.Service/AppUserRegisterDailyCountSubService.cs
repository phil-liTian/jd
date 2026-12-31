using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.WeChat.Repository.Custom;

namespace WuYue.WeChat.Service
{
   public class AppUserRegisterDailyCountSubService : AppUserRegisterDailyCountService
    {
        public AppUserRegisterDailyCountSubService()
        {
            appUserRegisterDailyCountRepo = RepositoryContainer.Resolve<AppUserRegisterDailyCountRepo>();
            appUserRegisterWeeklyCountRepo = RepositoryContainer.Resolve<AppUserRegisterWeeklyCountRepo>();
            appUserRegisterMonthlyCountRepo = RepositoryContainer.Resolve<AppUserRegisterMonthlyCountRepo>();
            registerUserDailyCountV2Repo = RepositoryContainer.Resolve<RegisterUserDailyCountV2Repo>();
            registerUserWeeklyCountV2Repo = RepositoryContainer.Resolve<RegisterUserWeeklyCountRepo>();

        }
    }
    
}
