using MallCoo.Framework.MongoDB;
using Mc.Gift.BaseRepository;
using Mc.Gift.BaseRepository.Mongo;
using Mc.Gift.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Repository
{
    public class GiftCategoryRepo : GiftBaseRepository_Mongo<GiftCategory, long>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public GiftCategoryRepo(GiftDataAccess dataAccess, MongoClientOptions options) : base(dataAccess, options)
        {

        }
        /// <summary>
        /// 分类列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<GiftCategory>> GetList(long mallID,DateTime? startTime, DateTime? endTime,string Desc, int pageIndex = 1, int pageSize = 10, Mall.Enum.Status? status = null)
        {
            var filter = Filter.Where(c => c.MallID == mallID);// && c.Status == Mall.Enum.Status.Normal
            if (startTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.CreateTime >= startTime.Value));
            }
            if(endTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.CreateTime < endTime.Value));
            }
            if (!string.IsNullOrEmpty(Desc))
            {
                filter = Filter.And(filter, Filter.Where(e => e.Desc.Contains(Desc) || e.Name.Contains(Desc)));
            }
            if(status.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.Status == status.Value));
            }
            return await GetListAsync(filter, sort: Sort.Descending("Sort").Descending("_id"), limit: pageSize, skip: (pageIndex - 1) * pageSize);
        }


        /// <summary>
        /// 分类列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<GiftCategory>> GetList(long mallID, int pageIndex = 1, int pageSize = 10, Mall.Enum.Status? status = null)
        {
            var filter = Filter.Where(c => c.MallID == mallID&& c.NoShowInList != true);// && c.Status == Mall.Enum.Status.Normal
            if (status.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.Status == status.Value));
            }
            return await GetListAsync(filter,sort:Sort.Descending("Sort"), limit: pageSize, skip: (pageIndex - 1) * pageSize);
        }

        /// <summary>
        /// 分类列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<GiftCategory>> GetListByMall(long mallID)
        {
            var filter = Filter.Where(c => c.MallID == mallID && c.Status == Mall.Enum.Status.Normal);
            return await GetListAsync(filter);
        }

        /// <summary>
        /// 分类列表数量
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<long> GetListCount(long mallID, DateTime? startTime, DateTime? endTime, string Desc = "")
        {
            var filter = Filter.Where(c => c.MallID == mallID );//&& c.Status == Mall.Enum.Status.Normal
            if (startTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.CreateTime >= startTime.Value));
            }
            if (endTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.CreateTime < endTime.Value));
            }
            if (!string.IsNullOrEmpty(Desc))
            {
                filter = Filter.And(filter, Filter.Where(e => e.Desc.Contains(Desc) || e.Name.Contains(Desc)));
            }
            return await CountAsync(filter);
        }

        /// <summary>
        /// 更新权重
        /// </summary>
        /// <param name="iD"></param>
        /// <param name="sort"></param>
        /// <returns></returns>
        public async Task UpdateGiftCategorySort(long iD, int sort)
        {
            await UpdateOneAsync(Filter.Where(e => e.ID == iD), Builders<GiftCategory>.Update.Set(s => s.Sort, sort));
        }

        /// 分类列表数量
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<long> GetListCount(long mallID, Mall.Enum.Status? status = null)
        {
            var filter = Filter.Where(c => c.MallID == mallID);//&& c.Status == Mall.Enum.Status.Normal
            if (status.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.Status == status.Value));
            }
            return await CountAsync(filter);
        }


        /// <summary>
        /// 添加分类
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task AddGiftCategory(GiftCategory model)
        {
            await InsertAsync(model);
        }

        /// <summary>
        /// 编辑分类
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task EditGiftCategory(GiftCategory model)
        {
            await UpdateOneAsync(Filter.Where(e => e.ID == model.ID), model,true);
        }

        /// <summary>
        /// 编辑分类
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task UpdateGiftCategory(long ID, Mall.Enum.Status Status = Mall.Enum.Status.Normal)
        {
            await UpdateOneAsync(Filter.Where(e => e.ID == ID), Builders<GiftCategory>.Update.Set(s=> s.Status, Status));
        }

        /// <summary>
        /// 添加分类
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<GiftCategory> GetGiftCategoryDetail(long ID)
        {
            return await GetAsync(ID);
        }


        /// <summary>
        /// 编辑分类
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<GiftCategory> EditCategory(GiftCategory model)
        {
            return await FindOneAndUpdateAsync(Filter.Where(e => e.ID == model.ID), model, true);
        }
    }
}
