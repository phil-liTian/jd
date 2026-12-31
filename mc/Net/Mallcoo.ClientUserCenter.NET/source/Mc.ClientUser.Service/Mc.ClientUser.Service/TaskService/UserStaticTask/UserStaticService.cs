using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Statistics;
using Mc.ClientUser.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.TaskService.UserStaticTask
{
    public class UserStaticService
    {

        #region 仓储

        private static UserConsumeStaticByMonthRepo userConsumeStaticByMonthRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserConsumeStaticByMonthRepo>();
            }
        }

        private static UserBonusStaticByMonthRepo userBonusStaticByMonthRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBonusStaticByMonthRepo>();
            }
        }

        private static BonusHistoryUserRepo bonusHistoryUserRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }

        private static ConsBonusHistoryRepo consBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsBonusHistoryRepo>();
            }
        }

        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }

        private static UserUpDeStaticRepo userUpDeStaticRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserUpDeStaticRepo>();
            }
        }
        #endregion
        /// <summary>
        /// 积分及消费月度统计计算
        /// </summary>
        /// <returns></returns>
        public static async Task UserStaticJob()
        {
            DateTime currentTime = DateTime.Now;
            if (currentTime < currentTime.Date.AddHours(2))
                return;

            //当前月月初（1号）
            var currentMonthTime = currentTime.Date.AddDays(1 - currentTime.Day);
            DateTime startTime = currentMonthTime.AddMonths(-1);
            DateTime endTime = currentMonthTime.AddMilliseconds(-1);

            if (currentTime > currentMonthTime.AddDays(1).AddMilliseconds(-1))
            {
                return;
            }

            var bonusUserList = await userUpDeStaticRepo.GetListAsync(t => t.LastBonusTime >= startTime);

            if (bonusUserList != null && bonusUserList.Count > 0)
            {
                foreach (var item in bonusUserList)
                {
                    //获取会员积分月度统计
                    var userBonusStatic = await userBonusStaticByMonthRepo.GetAsync(t => t.MallID == item.MallID && t.UserID == item.UID && t.StaticMonth >= startTime && t.StaticMonth < endTime);
                    if (userBonusStatic == null)
                    {
                        //获取会员积分变更历史
                        var bonusHistoryList = await bonusHistoryUserRepo.GetListAsync(t => t.UserID == item.UID && t.MallID == item.MallID && t.CreateTime >= startTime && t.CreateTime <= endTime && t.RealBonus > 0 && t.IsReturnBonus != true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred, includeFieldExp: t => new { t.RealBonus });
                        var bonusTotal = bonusHistoryList != null && bonusHistoryList.Count() > 0 ? bonusHistoryList.Sum(t => t.Bonus) : 0;

                        if (bonusTotal > 0)
                        {
                            UserBonusStaticByMonth ubEntity = new UserBonusStaticByMonth()
                            {
                                MallID = item.MallID,
                                UserID = item.UID,
                                StaticMonth = startTime,
                                TotalBonus = bonusTotal
                            };
                            //创建用户月度积分记录
                            await userBonusStaticByMonthRepo.InsertAsync(ubEntity);
                        }
                    }
                }
            }

            var consumeUserList = await userUpDeStaticRepo.GetListAsync(t => t.LastConsumeTime >= startTime);

            if (consumeUserList != null && consumeUserList.Count > 0)
            {
                foreach (var item in consumeUserList)
                {
                    //计算本月有过积分或消费的用户
                    var userConsumeStatic = await userConsumeStaticByMonthRepo.GetAsync(t => t.MallID == item.MallID && t.UserID == item.UID && t.StaticMonth >= startTime && t.StaticMonth < endTime);
                    if (userConsumeStatic == null)
                    {
                        //获取会员消费积分历史
                        var consBonusHistoryList = await consBonusHistoryRepo.GetListAsync(t => t.UserID == item.UID && t.MallID == item.MallID && t.CreateTime >= startTime && t.CreateTime <= endTime && t.RealAmount > 0, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred, includeFieldExp: t => new { t.RealAmount });
                        var amountTotal = (consBonusHistoryList != null && consBonusHistoryList.Count() > 0 ? consBonusHistoryList.Sum(t => t.Amount) : 0);

                        if (amountTotal > 0)
                        {
                            UserConsumeStaticByMonth ucEntity = new UserConsumeStaticByMonth()
                            {
                                MallID = item.MallID,
                                UserID = item.UID,
                                StaticMonth = startTime,
                                TotalBonus = amountTotal
                            };
                            //创建用户月度消费记录
                            await userConsumeStaticByMonthRepo.InsertAsync(ucEntity);
                        }
                    }
                }
            }

            //计算服务每小时轮询一次，当时间大于凌晨2点时开始计算，月度表存在不再计算

        }
    }
}
