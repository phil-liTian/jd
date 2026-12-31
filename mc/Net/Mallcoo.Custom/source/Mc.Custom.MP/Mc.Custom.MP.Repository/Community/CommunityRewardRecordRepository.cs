using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Community;
using Mc.Custom.Enum;
using Mc.Custom.Enum.Community;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.Community
{
    public class CommunityRewardRecordRepository : CustomBaseRepository_Mongo<CommunityRewardRecord, long>
    {

        /// <summary>
        /// 获取奖励次数
        /// </summary>
        /// <returns></returns>
        public async Task<long> GetRewardCountByUserId(long mallId, RewardBusinessType businessType, long userId)
        {
            var startTime = DateTime.Now.Date;
            var endTime = startTime.AddDays(1);
            return Database.GetCollection<CommunityRewardRecord>("CommunityRewardRecord").AsQueryable().Where(x => x.MallID == mallId && x.BusinessType == businessType && x.RewardStatus == RewardStatus.Success && x.UID == userId && x.RewardTime >= startTime && x.RewardTime < endTime).GroupBy(x => x.BusinessID).Count();
        }
        /// <summary>
        /// 获取奖励
        /// </summary>
        /// <param name="businessType"></param>
        /// <param name="userId"></param>
        /// <returns></returns>

        public async Task<long> GetRewardBonusByUserId(long mallId, long userId)
        {

            var startTime = DateTime.Now.Date;
            var endTime = startTime.AddDays(1);
            return Database.GetCollection<CommunityRewardRecord>("CommunityRewardRecord").AsQueryable().Where(x => x.MallID == mallId && x.RewardStatus == RewardStatus.Success && x.RewardType == RewardType.Bonus
                       && x.UID == userId && x.RewardTime >= startTime && x.RewardTime < endTime).Sum(x => x.RewardBonus);
        }
    }
}
