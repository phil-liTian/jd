using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.User;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.User
{
    public class UnRegisterUserRecordRepository : CustomBaseRepository_Mongo<UnRegisterUserRecord, long>
    {
        public async Task<UnRegisterUserRecord> GetAsync(long mallId, string encryptMobile, bool isDel = false)
        {
            return await GetAsync(o => o.MallID == mallId && o.EncryptMobile == encryptMobile && o.IsDel == isDel);
        }

        public async Task<Tuple<List<UnRegisterUserRecord>, long>> GetListAsync(long mallId, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Where(o => o.MallID == mallId && o.IsDel == false);
            var list = await GetListAsync(filter, sort: Sort.Descending(o => o.ID), limit: pageSize, skip: ((pageIndex - 1) * pageSize));
            var count = await CountAsync(filter);
            return new Tuple<List<UnRegisterUserRecord>, long>(list, count);
        }
        public async Task Save(UnRegisterUserRecord entity)
        {
            var filter = Filter.Where(o => o.MallID == entity.MallID && o.EncryptMobile == entity.EncryptMobile);
            if (false == await base.ExistsAsync(filter))
            {
                entity.CreateTime = DateTime.Now;
                await InsertAsync(entity);
            }
            else
            {
                entity.Updator = entity.Creator;
                entity.UpdatorID = entity.CreatorID;
                entity.UpdateTime = DateTime.Now;
                var updater = Update.Set(o => o.EncryptUserData, entity.EncryptUserData)
                    .Set(o => o.EncryptMallCardData, entity.EncryptMallCardData)
                    .Set(o => o.Updator, entity.Updator)
                    .Set(o => o.UpdatorID, entity.UpdatorID)
                    .Set(o => o.UpdateTime, entity.UpdateTime)
                    .Set(o => o.IsDel, entity.IsDel)
                    ;
                await UpdateOneAsync(filter, update: updater);
            }
        }

        public async Task Delete(UnRegisterUserRecord entity)
        {
            var filter = Filter.Where(o => o.MallID == entity.MallID && o.ID == entity.ID);
            var updater = Update.Set(o => o.IsDel, true)
                .Set(o => o.UpdateTime, DateTime.Now)
                .Set(o => o.UpdatorID, entity.UpdatorID)
                .Set(o => o.Updator, entity.Updator);
            await UpdateOneAsync(filter, updater);
        }
    }
}
