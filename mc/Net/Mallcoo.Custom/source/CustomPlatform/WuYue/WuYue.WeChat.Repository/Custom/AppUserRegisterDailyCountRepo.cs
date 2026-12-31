using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.WeChat.Entity;
using WuYue.WeChat.Repository.Mongo;

namespace WuYue.WeChat.Repository.Custom
{
    public class AppUserRegisterDailyCountRepo : CustomStatisticsSubBaseRepository_Mongo<AppUserRegisterCount, string>
    {
        public AppUserRegisterDailyCountRepo() : base(collectionName: "AppUserRegisterDailyCount")
        { }

        public override UpdateDefinition<AppUserRegisterCount> UpdateOneSet(AppUserRegisterCount entity)
        {
            return Update.Set(o => o.FollowCount, entity.FollowCount).Set(o => o.CancelCount, entity.CancelCount).Set(o => o.NetFollowCount, entity.NetFollowCount).Set(o => o.WXCount, entity.WXCount);
        }
    }
}
