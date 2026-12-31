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
    public class AppUserRegisterMonthlyCountRepo : CustomStatisticsWeeklyAndMonthlyBaseRepository_Mongo<AppUserRegisterCount, string>
    {
        /// <summary>
        /// collectionName:数据库表名
        /// </summary>
        public AppUserRegisterMonthlyCountRepo() : base(collectionName: "AppUserRegisterMonthlyCount")
        { }

        public override UpdateDefinition<AppUserRegisterCount> UpdateOneSet(AppUserRegisterCount entity)
        {
            return Update.Set(o => o.FollowCount, entity.FollowCount).Set(o => o.CancelCount, entity.CancelCount).Set(o => o.NetFollowCount, entity.NetFollowCount).Set(o => o.WXCount, entity.WXCount);
        }

        public override void CountDailyData(ref AppUserRegisterCount refEntity, AppUserRegisterCount entity)
        {
            refEntity.FollowCount += entity.FollowCount;
            refEntity.CancelCount += entity.CancelCount;
            if (refEntity.WXCount < entity.WXCount)
            {
                refEntity.WXCount = entity.WXCount;
            }
        }
    }
}
