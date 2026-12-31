using Mc.Custom.Entity.YDYun;
using Mc.Custom.MP.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class ClockInPointBusiness
    {

        private static ClockInPointRepository clockInPointRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<ClockInPointRepository>(); }
        }

        /// <summary>
        /// 查询打卡点列表
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="module"></param>
        /// <returns></returns>
        public static async Task<List<ClockInPoint>> GetList(long mallid)
        {
            var filter = ClockInPointRepository.Filter.Where(e => e.MallID == mallid && !e.IsDel && e.Status != Mall.Enum.Status.Deleted);
            var sort = ClockInPointRepository.Sort.Descending(e => e.ID);
            return await clockInPointRepository.GetListAsync(filter, sort: sort);
        }
        public static async Task<List<ClockInPoint>> GetListByNormal(long mallid)
        {
            var filter = ClockInPointRepository.Filter.Where(e => e.MallID == mallid && !e.IsDel && e.Status == Mall.Enum.Status.Normal);
            var sort = ClockInPointRepository.Sort.Descending(e => e.ID);
            return await clockInPointRepository.GetListAsync(filter, sort: sort);
        }

        public static async Task<ClockInPoint> GetClockInPointById(long id)
        {
            return await clockInPointRepository.GetAsync(e => e.ID == id && !e.IsDel);
        }

        public static async Task Update(ClockInPoint pointModel)
        {
            await clockInPointRepository.UpdateOneAsync(e => e.ID == pointModel.ID, pointModel);
        }

        public static async Task Insert(ClockInPoint pointModel)
        {
            await clockInPointRepository.InsertAsync(pointModel);
        }
        /// <summary>
        /// 更改状态
        /// </summary>
        /// <param name="photo"></param>
        /// <returns></returns>
        public static async Task<bool> UpdateClockInPointStatus(ClockInPoint pointModel)
        {
            var filter = ClockInPointRepository.Filter.Where(e => e.ID == pointModel.ID);
            var updator = Builders<ClockInPoint>.Update.Set(e => e.Status, pointModel.Status)
                .Set(e => e.IsDel, pointModel.IsDel).Set(e => e.UpdateTime, pointModel.UpdateTime)
                .Set(e => e.UpdatorID, pointModel.UpdatorID).Set(e => e.Updator, pointModel.Updator);
            return await clockInPointRepository.FindOneAndUpdateAsync(filter, update: updator) != null;
        }
    }
}
