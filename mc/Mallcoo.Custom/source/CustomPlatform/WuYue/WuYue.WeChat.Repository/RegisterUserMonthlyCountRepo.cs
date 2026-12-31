using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.WeChat.Entity;
using WuYue.WeChat.Repository.Mongo;

namespace WuYue.WeChat.Repository
{
   public  class RegisterUserMonthlyCountRepo : MallcooStatisticsBaseRepository_Mongo<RegisterUserDailyCountV2, string>
    {
        public RegisterUserMonthlyCountRepo() : base(collectionName: "RegisterUserMonthlyCount")
        { }
    }
}
