using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.WeChat.Entity;
using WuYue.WeChat.Repository.Mongo;

namespace WuYue.WeChat.Repository.Custom
{
    public class RegisterUserDailyCountV2Repo : CustomStatisticsSubBaseRepository_Mongo<RegisterUserDailyCountV2, string>
    {
        public RegisterUserDailyCountV2Repo() : base(collectionName: "RegisterUserDailyCountV2") { }
    }
}
