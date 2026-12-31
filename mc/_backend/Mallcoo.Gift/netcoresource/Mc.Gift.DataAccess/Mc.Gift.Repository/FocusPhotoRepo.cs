using MallCoo.Framework.MongoDB;
using Mc.Gift.BaseRepository;
using Mc.Gift.BaseRepository.Mongo;
using Mc.Gift.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Repository
{
    public class FocusPhotoRepo : GiftBaseRepository_Mongo<FocusPhoto, long>
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        public FocusPhotoRepo(GiftDataAccess dataAccess, MongoClientOptions options) : base(dataAccess, options)
        {

        }
        /// <summary>
        /// 分类列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<FocusPhoto>> GetList(long mallID, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Where(c => c.MallID == mallID && c.Status == Mall.Enum.Status.Normal);
            return await GetListAsync(filter, sort: Sort.Descending(e=>e.Rank).Descending(e=>e.CreateTime), limit: pageSize, skip: (pageIndex - 1) * pageSize);
        }

        /// <summary>
        /// 分类数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<long> GetListCount(long mallID)
        {
            var filter = Filter.Where(c => c.MallID == mallID && c.Status == Mall.Enum.Status.Normal);
            return await CountAsync(filter);
        }

        /// <summary>
        /// 删除推荐位
        /// </summary>
        /// <param name="iD"></param>
        /// <returns></returns>
        public async Task RemoveFocusPhoto(long iD)
        {
            var filter = Filter.Where(c => c.ID == iD);
            var update = Builders<FocusPhoto>.Update.Set(e => e.Status, Status.Deleted);
            await UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 更新推荐位
        /// </summary>
        /// <param name="focusPhoto"></param>
        /// <returns></returns>
        public async Task UpdateFocusPhoto(FocusPhoto focusPhoto)
        {
            var filter = Filter.Where(c => c.ID == focusPhoto.ID);
            await UpdateOneAsync(filter, focusPhoto);
        }

        /// <summary>
        /// 修改权重
        /// </summary>
        /// <param name="id"></param>
        /// <param name="rank"></param>
        /// <returns></returns>
        public async Task UpdateFocusPhotoRank(long id, int rank)
        {
            var filter = Filter.Where(c => c.ID == id);
            var update = Builders<FocusPhoto>.Update.Set(e => e.Rank, rank);
            await UpdateOneAsync(filter, update);
        }
    }
}
