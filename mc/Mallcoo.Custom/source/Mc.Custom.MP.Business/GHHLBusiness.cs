using Mc.Custom.MP.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.Custom.Entity.GHHL;

namespace Mc.Custom.MP.Business
{
    public class GHHLBusiness
    {
        #region 会员卡升级
        private static GHHLRepository repository = MongoDB.Repository.RepositoryContainer.Resolve<GHHLRepository>();

        public async static Task<Tuple<List<Mc.Custom.Entity.GHHL.MemberTypeUpModel>, long>> GetListAsync(long mallID, Custom.Enum.GHHL.MemberTypeUpStatus? status, string mobile, DateTime? startTime, DateTime? endTime, int pageSize, int pageIndex)
        {
            return await repository.GetListAsync(mallID, status, mobile, startTime: startTime, endTime: endTime, pageIndex: pageIndex, pageSize: pageSize);
        }

        public async static Task<Mc.Custom.Entity.GHHL.MemberTypeUpModel> GetOneAsync(long mallId, long id)
        {
            return await repository.GetOneAsync(mallId, id);
        }
        public async static Task<bool> ApproveOneAsync(long mallId, long id, Custom.Enum.GHHL.MemberTypeUpStatus status, string creator, long creatorId, string remark)
        {

            return await repository.ApproveOneAsync(mallId, id, status, creator, creatorId, remark);
        }

        public async static Task<Mc.Custom.Entity.GHHL.MemberTypeUpModel> GetNextOneAsync(long mallId, long id)
        {
            return await repository.GetNextOneAsync(mallId, id);
        }


        #endregion

        #region 瀑布流长图

        private static LongRepository longRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<LongRepository>(); }
        }

        public static async Task<Tuple<long, List<LongPicture>>> GetLongList(long MallID, string ShopName, string Title, DateTime? ShowTimeStart, DateTime? ShowTimeEnd, int pageIndex = 1, int pageSize = 10)
        {

            var filter = LongRepository.Filter.Where(e => e.MallID == MallID && !e.IsDel);

            if (!string.IsNullOrEmpty(ShopName))
            {
                filter = LongRepository.Filter.And(filter, LongRepository.Filter.Where(e => e.ShopName.Contains(ShopName)));
            }
            if (ShowTimeStart.HasValue)
            {
                filter = LongRepository.Filter.And(filter, LongRepository.Filter.Gte(e => e.ShowTimeStart, ShowTimeStart.Value));
            }
            if (ShowTimeEnd.HasValue)
            {
                filter = LongRepository.Filter.And(filter, LongRepository.Filter.Lte(e => e.ShowTimeEnd, ShowTimeEnd.Value));
            }
            if (!string.IsNullOrEmpty(Title))
            {
                filter = LongRepository.Filter.And(filter, LongRepository.Filter.Where(e => e.Title.Contains(Title)));
            }

            var sort = LongRepository.Sort.Descending(e => e.ID);

            if (pageIndex == 0)
            {
                var allList = await longRepository.GetListAsync(filter, sort: sort);
                return new Tuple<long, List<LongPicture>>(0, allList);
            }

            var list = await longRepository.GetListAsync(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            var count = await longRepository.CountAsync(filter);

            return new Tuple<long, List<LongPicture>>(count, list);

        }

        public static async Task<LongPicture> GetLongPictureByID(long MallID, long ID)
        {
            return await longRepository.GetAsync(e => e.MallID == MallID && e.ID == ID && !e.IsDel);
        }

        public static async Task Update(LongPicture configModel)
        {
            await longRepository.UpdateOneAsync(e => e.ID == configModel.ID, configModel);
        }

        public static async Task<UpdateResult> DeleteRow(long MallID, long ID)
        {
           return await longRepository.UpdateOneAsync(LongRepository.Filter.Where(e =>e.MallID == MallID && e.ID == ID), Builders<LongPicture>.Update
                .Set(o => o.UpdateTime, DateTime.Now)
                .Set(o => o.IsDel, true)
                );
        }

        public static async Task Insert(LongPicture model)
        {
            await longRepository.InsertAsync(model);
        }
        #endregion


        #region 恒隆 地锁
        private static MemberCarNoRepository carNoRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<MemberCarNoRepository>(); }
        }

        private static FloorLockLiftRecordRepository recordRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<FloorLockLiftRecordRepository>(); }
        }
        public async static Task<Tuple<List<FloorLockLiftRecord>, long>> GetFloorLockLiftRecordAsync(long mallID, long? uid, string carNo, int? state, int pageIndex, int pageSize)
        {
            return await recordRepository.GetFloorLockLiftRecordAsync(mallID, uid, carNo, state, pageIndex, pageSize);
        }

        public async static Task<Tuple<List<MemberCarNo>, long>> GetCarNoListAsync(long mallID, string mobile, string carNo, int pageIndex, int pageSize )
        {
            return await carNoRepository.GetCarNoListAsync(mallID, mobile, carNo, pageIndex, pageSize);
        }
        public static async Task<MemberCarNo> GetMemberCarNoByMobile(long MallID, string Mobile)
        {
            return await carNoRepository.GetAsync(e => e.MallID == MallID && e.Mobile == Mobile && !e.IsDel);
        }

        public static async Task<bool> DeleteCarNoRow(long MallID, long ID)
        {
            return await carNoRepository.FindOneAndUpdateAsync(MemberCarNoRepository.Filter.Where(e => e.MallID == MallID && e.ID == ID), Builders<MemberCarNo>.Update
                 .Set(o => o.UpdateTime, DateTime.Now)
                 .Set(o => o.IsDel, true)) != null;

        }
        public static async Task InsertMemberCarNo(MemberCarNo model)
        {
            await carNoRepository.InsertAsync(model);
        }
        public static async Task<bool> UpdateMemberCarNo(MemberCarNo model)
        {
            var filter = MemberCarNoRepository.Filter.Where(e => e.ID == model.ID);
            var updator = Builders<MemberCarNo>.Update.Set(e => e.CarNoList, model.CarNoList)
                .Set(e => e.UpdateTime, model.UpdateTime)
                .Set(e => e.Updator, model.Updator)
                .Set(e => e.UpdatorID, model.UpdatorID);

            return await carNoRepository.FindOneAndUpdateAsync(filter, update: updator) != null;
        }
        #region 批量导入
        public static async Task<Tuple<List<MemberCarNo>, List<MemberCarNo>>> Adds(IEnumerable<MemberCarNo> models)
        {
            var addList = new List<MemberCarNo>();
            var updateList = new List<MemberCarNo>();
            var errList = new List<MemberCarNo>();
            foreach (var model in models)
            {
                if (await carNoRepository.ExistsAsync(o => o.MallID == model.MallID && o.Mobile == model.Mobile && o.IsDel == false))
                {
                    model.UpdateTime = DateTime.Now;
                    model.UpdatorID = model.CreatorID;
                    model.Updator = model.Creator;
                    updateList.Add(model);

                    var filter = MemberCarNoRepository.Filter.Where(e => e.MallID == model.MallID && e.Mobile == model.Mobile && e.IsDel == false);
                    var update = Builders<MemberCarNo>.Update.Set(x => x.CarNoList, model.CarNoList)
                        .Set(x => x.Updator, model.Updator)
                        .Set(x => x.UpdatorID, model.UpdatorID)
                        .Set(x => x.UpdateTime, model.UpdateTime);
                    await carNoRepository.UpdateOneAsync(filter, update);
                    continue;
                }

                var userRes = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = model.MallID,
                    Mobile = model.Mobile,
                });
                if (userRes.Code == 1 && userRes.Data != null && !string.IsNullOrEmpty(userRes.Data.CardNo))
                {
                    model.CardNo = userRes.Data.CardNo;
                    model.UID = userRes.Data.UID;
                    model.CreateTime = DateTime.Now;
                    addList.Add(model);
                }
                else
                {
                    errList.Add(model);
                }
            }
            if (addList.Count > 0)
            {
                await carNoRepository.InsertBatchAsync(addList);
            }
            return new Tuple<List<MemberCarNo>, List<MemberCarNo>>(updateList, errList);

        }

        #endregion





        #endregion

    }
}
