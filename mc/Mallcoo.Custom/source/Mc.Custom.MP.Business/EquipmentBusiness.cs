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
    public class EquipmentBusiness
    {

        private static EquipmentRepository equipmentRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<EquipmentRepository>(); }
        }

        /// <summary>
        /// 查询打卡点列表
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="module"></param>
        /// <returns></returns>
        public static async Task<List<Equipment>> GetList(long mallid)
        {
            var filter = EquipmentRepository.Filter.Where(e => e.MallID == mallid && !e.IsDel && e.Status != Mall.Enum.Status.Deleted);
            var sort = EquipmentRepository.Sort.Descending(e => e.ID);
            return await equipmentRepository.GetListAsync(filter, sort: sort);
        }
        public static async Task<List<Equipment>> GetListByNormal(long mallid)
        {
            var filter = EquipmentRepository.Filter.Where(e => e.MallID == mallid && !e.IsDel && e.Status == Mall.Enum.Status.Normal);
            var sort = EquipmentRepository.Sort.Descending(e => e.ID);
            return await equipmentRepository.GetListAsync(filter, sort: sort);
        }

        public static async Task<Equipment> GetEquipmentById(long id)
        {
            return await equipmentRepository.GetAsync(e => e.ID == id && !e.IsDel);
        }

        public static async Task Update(Equipment pointModel)
        {
            await equipmentRepository.UpdateOneAsync(e => e.ID == pointModel.ID, pointModel);
        }

        public static async Task Insert(Equipment pointModel)
        {
            await equipmentRepository.InsertAsync(pointModel);
        }
        /// <summary>
        /// 更改状态
        /// </summary>
        /// <param name="photo"></param>
        /// <returns></returns>
        public static async Task<bool> UpdateEquipmentStatus(Equipment pointModel)
        {
            var filter = EquipmentRepository.Filter.Where(e => e.ID == pointModel.ID);
            var updator = Builders<Equipment>.Update.Set(e => e.Status, pointModel.Status)
                .Set(e => e.IsDel, pointModel.IsDel).Set(e => e.UpdateTime, pointModel.UpdateTime)
                .Set(e => e.UpdatorID, pointModel.UpdatorID).Set(e => e.Updator, pointModel.Updator);
            return await equipmentRepository.FindOneAndUpdateAsync(filter, update: updator) != null;
        }
    }
}
