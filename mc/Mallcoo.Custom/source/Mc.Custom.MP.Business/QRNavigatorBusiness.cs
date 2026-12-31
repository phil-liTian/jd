using Mc.Custom.Entity.QRNavigator;
using Mc.Custom.MP.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class QRNavigatorBusiness
    {
        private static QRNavigatorRepository qrNavRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<QRNavigatorRepository>(); }
        }

        private static QRNavigatorConfigRepository qrNavConfigRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<QRNavigatorConfigRepository>(); }
        }

        /// <summary>
        /// 查询二维码导航列表
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="module"></param>
        /// <returns></returns>
        public static async Task<Tuple<List<QRNavigatorInfo>, long>> GetList(long mallid, int pageIndex, int pageSize, string bizID = "", string floorID = "")
        {
            var filter = QRNavigatorRepository.Filter.Where(e => e.MallID == mallid && !e.IsDel);
            if (!string.IsNullOrEmpty(bizID))
            {
                filter = QRNavigatorRepository.Filter.And(filter, QRNavigatorRepository.Filter.Where(o => o.BizID == bizID));
            }
            if (!string.IsNullOrEmpty(floorID))
            {
                filter = QRNavigatorRepository.Filter.And(filter, QRNavigatorRepository.Filter.Where(o => o.FloorID == int.Parse(floorID)));
            }
            var count = await qrNavRepository.CountAsync(filter);
            var sort = QRNavigatorRepository.Sort.Descending(e => e.UpdateTime);
            var list = await qrNavRepository.GetListAsync(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<QRNavigatorInfo>, long>(list, count);
        }

        public static async Task<List<QRNavigatorInfo>> GetAll(long mallID)
        {
            var filter = QRNavigatorRepository.Filter.Where(e => e.MallID == mallID && !e.IsDel);
            return await qrNavRepository.GetListAsync(filter);
        }


        public static async Task<QRNavigatorInfo> GetQRNavigatorInfoById(long id)
        {
            return await qrNavRepository.GetAsync(e => e.ID == id && !e.IsDel);
        }

        public static async Task Update(QRNavigatorInfo pointModel)
        {
            await qrNavRepository.UpdateOneAsync(e => e.ID == pointModel.ID, pointModel);
        }

        #region 二维码导航配置

        /// <summary>
        /// 查询二维码导航配置
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="module"></param>
        /// <returns></returns>
        public static async Task<QRNavigatorConfig> GetConfig(long mallid)
        {
            var filter = QRNavigatorConfigRepository.Filter.Where(e => e.MallID == mallid);
            return await qrNavConfigRepository.GetAsync(filter);
        }

        public static async Task Update(QRNavigatorConfig pointModel)
        {
            await qrNavConfigRepository.UpdateOneAsync(e => e.ID == pointModel.ID, pointModel);
        }

        public static async Task Insert(QRNavigatorConfig pointModel)
        {
            await qrNavConfigRepository.InsertAsync(pointModel);
        }

        #endregion

        #region 批量导入
        public static async Task<List<QRNavigatorInfo>> Adds(IEnumerable<QRNavigatorInfo> models)
        {
            var addList = new List<QRNavigatorInfo>();
            var errList = new List<QRNavigatorInfo>();
            foreach (var model in models)
            {
                if (await qrNavRepository.ExistsAsync(o => o.MallID == model.MallID && o.BizID == model.BizID && o.FloorID == model.FloorID && o.DoorNo == model.DoorNo))
                {
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = model.CreatorID;
                    model.Updator = model.Creator;
                    errList.Add(model);

                    var filter = QRNavigatorRepository.Filter.Where(e => e.MallID == model.MallID && e.BizID == model.BizID && e.FloorID == model.FloorID);
                    var update = Builders<QRNavigatorInfo>.Update.Set(x => x.BizType, model.BizType).Set(x => x.DoorNo, model.DoorNo)
                        .Set(x => x.Updator, model.Updator).Set(x => x.UpdatorID, model.UpdatorID).Set(x => x.UpdateTime, model.UpdateTime);
                    await qrNavRepository.UpdateOneAsync(filter, update);
                    //await qrNavRepository.UpdateOneAsync(e => e.MallID == model.MallID && e.BizID == model.BizID && e.FloorID == model.FloorID, model);
                    continue;
                }
                model.CreateTime = DateTime.Now;
                addList.Add(model);
            }
            if (addList.Count > 0)
            {
                await qrNavRepository.InsertBatchAsync(addList);
            }
            return errList;
        }

        #endregion
    }
}
