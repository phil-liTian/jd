using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.WeChat.Entity;
using WuYue.WeChat.Repository.Mongo;

namespace WuYue.WeChat.Repository.Custom
{
 public class RegisterUserWeeklyCountRepo : CustomStatisticsSubBaseRepository_Mongo<RegisterUserDailyCountV2, string>
    {
        public RegisterUserWeeklyCountRepo() : base(collectionName: "RegisterUserWeeklyCount") { }
    }
}
