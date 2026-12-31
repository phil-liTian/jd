using Mc.Park.BaseRepository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    public class CalendarRepo : ParkBaseRepository_Mongo<Entity.Calendar, string>
    {
        /// <summary>
        /// 获取法定节假日集合
        /// </summary>
        /// <returns></returns>
        public async Task<List<string>> CalendarList(Enum.BonusConvertTimeType dateType)
        {
            return await DistinctAsync(fieldExp: x => x.DateTime, filterExp: x => x.DateType == dateType);
        }
    }
}
