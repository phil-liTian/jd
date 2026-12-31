using Mc.Gift.Entity;
using Mc.Gift.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.MP.Business
{
    public class FocusPhotoBusiness
    {
        private static FocusPhotoRepo FocusPhotoRepo = RepositoryContainer.Resolve<FocusPhotoRepo>();

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<List<FocusPhoto>> GetFocusPhotoList(long mallID, int pageIndex = 1, int pageSize = 10)
        {
            return await FocusPhotoRepo.GetList(mallID, pageIndex, pageSize);
        }

        /// <summary>
        /// 获取数量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<long> GetFocusPhotoListCount(long mallID)
        {
            return await FocusPhotoRepo.GetListCount(mallID);
        }

        /// <summary>
        /// 删除推荐位
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public static async Task RemoveFocusPhoto(long ID)
        {
            await FocusPhotoRepo.RemoveFocusPhoto(ID);
        }

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public static async Task<FocusPhoto> GetFocusPhotoByID(long ID)
        {
            return await FocusPhotoRepo.GetAsync(ID);
        }

        /// <summary>
        /// 更新信息
        /// </summary>
        /// <param name="focusPhoto"></param>
        /// <returns></returns>
        public static async Task Update(FocusPhoto focusPhoto)
        {
            await FocusPhotoRepo.UpdateFocusPhoto(focusPhoto);
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static async Task Add(FocusPhoto model)
        {
            await FocusPhotoRepo.InsertAsync(model);
        }

        /// <summary>
        /// 修改权重
        /// </summary>
        /// <param name="id"></param>
        /// <param name="rank"></param>
        /// <returns></returns>
        public static async Task UpdateRank(long id, int rank)
        {
            await FocusPhotoRepo.UpdateFocusPhotoRank(id,rank);
        }
    }
}
