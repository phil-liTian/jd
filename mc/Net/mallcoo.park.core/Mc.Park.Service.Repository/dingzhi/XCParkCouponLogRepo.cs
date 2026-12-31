using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Model;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Repository
{
    /// <summary>
    /// 券使用记录 （新城，新天地，BFC外滩金融中心）
    /// </summary>
    public class XCParkCouponLogRepo : BaseRepository<XCParkCouponLog, string>
    {
        public XCParkCouponLogRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        /// <summary>
        /// 获取该日券使用张数
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="uID"></param>
        /// <param name="createTime"></param>
        /// <returns></returns>
        public async Task<int> GetCouponUseNumber(long mallID, long parkID, long uID, int type, DateTime createTime)
        {
            var filter = GetFilter(mallID, parkID, uID, type, createTime);
            var list = await GetListAsync(filter: filter);
            return list.Count;
        }

        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <returns></returns>
        public FilterDefinition<Mc.Park.Entity.XCParkCouponLog> GetFilter(long mallID, long parkID, long uID, int type, DateTime createTime)
        {
            List<FilterDefinition<Entity.XCParkCouponLog>> filterList = new List<FilterDefinition<Mc.Park.Entity.XCParkCouponLog>>();

            filterList.Add(Filter.Where(x => x.MallID == mallID));
            filterList.Add(Filter.Where(x => x.UID == uID));
            filterList.Add(Filter.Where(x => x.ParkID == parkID));
            filterList.Add(Filter.Where(x => x.CouponType == type));
            filterList.Add(Filter.Where(x => x.CreateTime >= createTime.Date));
            filterList.Add(Filter.Where(x => x.CreateTime < createTime.AddDays(1).Date));
            filterList.Add(Filter.Where(x => x.Status == Status.Freezed));
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
