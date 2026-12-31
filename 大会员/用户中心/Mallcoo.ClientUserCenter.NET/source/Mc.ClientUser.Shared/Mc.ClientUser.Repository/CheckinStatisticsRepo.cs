
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.BaseRepository;
using MongoDB.Repository;

namespace Mc.ClientUser.Repository
{
    public class CheckinStatisticsRepo : ClientUserBaseRepository_Mongo<CheckinStatistics, long>
    {
        private static CheckinRepo checkinRepo {
            get
            {
                return RepositoryContainer.Resolve<CheckinRepo>();
            }
        }
        /// <summary>
        /// 更新用户签到统计信息
        /// </summary>
        /// <param name="checkin"></param>
        public async Task<CheckinStatistics> UpdateStatistics(Checkin checkin)
        {
            var cs = await GetAsync(t => t.UID == checkin.UID && t.MallID == checkin.MallID);
            if (cs == null)
            {
                cs = new CheckinStatistics();
                cs.UID = checkin.UID;
                cs.MallID = checkin.MallID;
                await InsertAsync(cs);
            }
            else
            {
                //总次数加1
                cs.TotalCount++;

                //已更新连续签到天数
                if (checkin.CheckinTime.ToLocalTime().Date == cs.LastUpdateDate.ToLocalTime().Date)
                {
                    await UpdateOneAsync(t => t.ID == cs.ID, cs);
                }
                else
                {
                    #region 更新数据
                    DateTime minValue = new DateTime(1970, 1, 1);
                    long predayMillisecondsTime = Convert.ToInt64(Math.Floor((checkin.CheckinTime.ToLocalTime().Date.AddDays(-1) - minValue).TotalMilliseconds));

                    var preDayCheckin = await checkinRepo.GetAsync(t => t.UID == checkin.UID && t.MallID == checkin.MallID && t.MillisecondsTime == predayMillisecondsTime);
                    if (preDayCheckin != null)
                    {
                        cs.ContinuousDayCount++;
                        if (preDayCheckin.CheckinTime.ToLocalTime().DayOfWeek == DayOfWeek.Sunday)
                        {
                            cs.WeekContinuousDayCount = 1;
                        }
                        else
                        {
                            cs.WeekContinuousDayCount++;
                        }

                        if (preDayCheckin.CheckinTime.ToLocalTime().Month == checkin.CheckinTime.ToLocalTime().Month)
                        {
                            cs.MonthContinuousDayCount++;
                        }
                        else
                        {
                            cs.MonthContinuousDayCount = 1;
                        }
                    }
                    else
                    {
                        cs.ContinuousDayCount = 1;
                        cs.WeekContinuousDayCount = 1;
                        cs.MonthContinuousDayCount = 1;
                    }

                    cs.LastUpdateDate = checkin.CheckinTime.ToLocalTime().Date;
                    await UpdateOneAsync(t => t.ID == cs.ID, cs);
                    #endregion
                }
            }
            return cs;
        }
    }
}
