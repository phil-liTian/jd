using Mc.Gift.Entity;
using Mc.Gift.MP.Repository;
using Mc.Mall.Enum;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Gift.MP.Business
{
    public class GiftCategoryBusiness
    {
        private static GiftCategoryRepo GiftCategoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GiftCategoryRepo>();
            }
        }

        /// <summary>
        /// 获取礼品分类列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<List<GiftCategory>> GetGiftCategoryList(long mallID, DateTime? startTime, DateTime? endTime, string Desc,int pageIndex = 1, int pageSize = 10)
        {
            return await GiftCategoryRepo.GetList(mallID, startTime, endTime,Desc,pageIndex, pageSize);
        }

        /// <summary>
        /// 获取礼品分类列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<List<GiftCategory>> GetGiftCategoryListByMallID(long mallID)
        {
            return await GiftCategoryRepo.GetListByMall(mallID);
        }

        /// <summary>
        /// 获取礼品分类数量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<long> GetGiftCategoryListCount(long mallID, DateTime? startTime, DateTime? endTime, string Desc)
        {
            return await GiftCategoryRepo.GetListCount(mallID, startTime, endTime, Desc);
        }

        /// <summary>
        /// 编辑分类信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="UID"></param>
        /// <returns></returns>
        public static async Task EditGiftCategory(GiftCategory model)
        {
            await GiftCategoryRepo.EditGiftCategory(model);
        }

        /// <summary>
        /// 查询详情
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public static async Task<GiftCategory> GetGiftCategoryDetail(long ID)
        {
            return await GiftCategoryRepo.GetGiftCategoryDetail(ID);
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static async Task Add(GiftCategory model)
        {
            await GiftCategoryRepo.InsertAsync(model);
        }

        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static async Task UpdateStatus(long ID, Status status = Status.Normal)
        {
            await GiftCategoryRepo.UpdateGiftCategory(ID, status);
        }

        /// <summary>
        /// 更新权重
        /// </summary>
        /// <param name="id"></param>
        /// <param name="sort"></param>
        /// <returns></returns>
        public static async Task UpdateSort(long id, int sort)
        {
            await GiftCategoryRepo.UpdateGiftCategorySort(id, sort);
        }

        /// <summary>
        /// 更新权重
        /// </summary>
        /// <param name="iD"></param>
        /// <param name="sort"></param>
        /// <returns></returns>
        public static async Task<GiftCategory> UpdateSort(long id, long mallId, int sort)
        {
            return await GiftCategoryRepo.UpdateGiftCategorySort(id, mallId, sort);
        }
    }
}
