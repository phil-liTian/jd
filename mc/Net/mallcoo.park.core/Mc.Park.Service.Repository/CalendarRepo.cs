using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Model;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Enum;
using Mc.Park.Enum.EventUnit;
using Mc.Park.Enum.Task;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Repository
{
    /// <summary>
    /// 日历实体
    /// </summary>
    public class CalendarRepo : BaseRepository<Entity.Calendar, string>
    {
        public CalendarRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        /// <summary>
        /// 获取法定节假日集合
        /// </summary>
        /// <returns></returns>
        public async Task<List<string>> CalendarList(Enum.BonusConvertTimeType dateType)
        {
            return await DistinctAsync(fieldExp: x => x.DateTime, filterExp: x => x.DateType == dateType);
        }


        ///// <summary>
        ///// 查询条件整合
        ///// </summary>
        ///// <param name="startTime"></param>
        ///// <param name="endTime"></param>
        ///// <param name="keyword"></param>
        ///// <returns></returns>
        //public FilterDefinition<Mc.Park.Entity.Calendar> GetFilter(Enum.BonusConvertTimeType dateType)
        //{
        //    List<FilterDefinition<Entity.Calendar>> filterList = new List<FilterDefinition<Mc.Park.Entity.Calendar>>();
        //    filterList.Add(Filter.Where(x => x.DateType == dateType));

        //    var filter = Filter.And(filterList);
        //    return filter;
        //}
    }
}
