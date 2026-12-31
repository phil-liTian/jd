using Mc.Custom.Entity;
using Mc.Custom.Entity.YDYun;
using Mc.Custom.Enum;
using Mc.Custom.MP.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    /// <summary>
    /// 轮播图
    /// </summary>
    public class FocusPhotoBusiness
    {
        private static FocusPhotoRepository focusPhotoRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<FocusPhotoRepository>(); }
        }

        /// <summary>
        /// 查询轮播图
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="module"></param>
        /// <returns></returns>
        public static async Task<List<FocusPhoto>> GetList(long mallid, Module module)
        {
            //var filter = FocusPhotoRepository.Filter.Where(e=>e.MallID == mallid && e.Module == module);
            var filter = FocusPhotoRepository.Filter.Where(e => e.MallID == mallid&&!e.IsDel&&e.Status == Mall.Enum.Status.Normal);
            var sort = FocusPhotoRepository.Sort.Descending(e => e.Rank);
            return await focusPhotoRepository.GetListAsync(filter, sort: sort);
        }

        public static async Task<FocusPhoto> GetFoucsPhotoById(long id)
        {
            return await focusPhotoRepository.GetAsync(e => e.ID == id && !e.IsDel);
        }

        public static async Task Update(FocusPhoto focusPhoto)
        {
            await focusPhotoRepository.UpdateOneAsync(e => e.ID == focusPhoto.ID, focusPhoto);
        }

        public static async Task Insert(FocusPhoto model)
        {
            await focusPhotoRepository.InsertAsync(model);
        }

        /// <summary>
        /// 更改状态
        /// </summary>
        /// <param name="photo"></param>
        /// <returns></returns>
        public static async Task<bool> UpdateFocusPhotoStatus(FocusPhoto photo)
        {
            var filter = FocusPhotoRepository.Filter.Where(e => e.ID == photo.ID);
            var updator = Builders<FocusPhoto>.Update.Set(e => e.Status, photo.Status)
                .Set(e => e.IsDel, photo.IsDel).Set(e => e.UpdateTime, photo.UpdateTime)
                .Set(e => e.UpdatorID, photo.UpdatorID).Set(e => e.Updator, photo.Updator);
            return await focusPhotoRepository.FindOneAndUpdateAsync(filter, update: updator) != null;
        }
    }
}
