using Mc.Content.Entity;
using Mc.Content.Enum;
using Mc.Content.MP.Repository;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.MP.Business
{
    /// <summary>
    /// 遮罩广告逻辑
    /// </summary>
    public class AdsFloatBusiness
    {
        private static PageLocationRepo pageLocationRepo => RepositoryContainer.Resolve<PageLocationRepo>();
        private static AdsFloatRepo adsFloatRepo => RepositoryContainer.Resolve<AdsFloatRepo>();

        private static SPMallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<SPMallConfigRepo>();
            }
        }
        /// <summary>
        /// 获取对象
        /// </summary>
        /// <returns></returns>
        public static async Task<bool> GetAsync11(long mallID, bool isOpenAdsMask)
        {
            var result = await mallConfigRepo.UpdateAsync(mallID, isOpenAdsMask);

            return result;
        }

        #region 页面位置配置
        /// <summary>
        /// 获取对象
        /// </summary>
        /// <returns></returns>
        public static async Task<PageLocation> GetAsync(long id)
        {
            var result = await pageLocationRepo.GetAsync(id);

            return result;
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <returns></returns>
        public static async Task<Tuple<List<PageLocation>, long>> GetListAsync(string pageName, Status? status, string sortBy, string sortDirection, int pageIndex = 1, int pageSize = 10)
        {
            var result = await pageLocationRepo.GetListAsync(pageName, status, sortBy, sortDirection, pageIndex, pageSize);

            return result;
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <returns></returns>
        public static async Task<bool> InsertAsync(PageLocation model)
        {
            return await pageLocationRepo.InsertAsync(model);
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <returns></returns>
        public static async Task<bool> UpdateAsync(PageLocation model)
        {
            return await pageLocationRepo.UpdateAsync(model);
        }

        /// <summary>
        /// 更改状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public static async Task<bool> ChangeStatus(long id, Status status)
        {
            var model = await GetAsync(id);
            if (model == null || model.Status == Status.Deleted)
            {
                throw new Exception("不存在或已被删除");
            }

            var res = await pageLocationRepo.ChangeStatusAsync(id, status);

            return res;
        }

        /// <summary>
        /// 获取全部列表
        /// </summary>
        /// <returns></returns>
        public static async Task<List<PageLocation>> GetAllListAsync()
        {
            var result = await pageLocationRepo.GetAllListAsync();

            return result;
        }
        #endregion

        #region 遮罩广告
        /// <summary>
        /// 获取对象
        /// </summary>
        /// <returns></returns>
        public static async Task<AdsFloat> GetAdsMaskAsync(long id)
        {
            var result = await adsFloatRepo.GetAsync(id);

            return result;
        }

        public static async Task<AdsFloat> GetAdsFloatAsync(long id, long mallId)
        {

            var result = await adsFloatRepo.GetByIdMallId(id, mallId);
            return result;
        }


        /// <summary>
        /// 获取遮罩广告列表
        /// </summary>
        /// <returns></returns>
        public static async Task<Tuple<List<AdsFloat>, long>> GetAdsMaskListAsync(long mallID, string title, long? refPageId, UserGroupType? userGroup, DateTime? startTime, DateTime? endTime, string sortBy, string sortDirection, int pageIndex = 1, int pageSize = 10)
        {
            var result = await adsFloatRepo.GetListAsync(mallID, title, refPageId, userGroup, startTime, endTime, sortBy, sortDirection, pageIndex, pageSize);

            return result;
        }

        /// <summary>
        /// 新增遮罩广告
        /// </summary>
        /// <returns></returns>
        public static async Task<bool> InsertAsync(AdsFloat model)
        {
            return await adsFloatRepo.InsertAsync(model);
        }

        /// <summary>
        /// 编辑遮罩广告
        /// </summary>
        /// <returns></returns>
        public static async Task<bool> UpdateAsync(AdsFloat model)
        {
            return await adsFloatRepo.UpdateAsync(model.ID,model);
        }

        /// <summary>
        /// 更改遮罩广告状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public static async Task<bool> ChangeAdsFloatStatus(long id, Status status)
        {
            var model = await GetAdsMaskAsync(id);
            if (model == null || model.Status == Status.Deleted)
            {
                throw new Exception("不存在或已被删除");
            }

            var res = await adsFloatRepo.ChangeStatusAsync(id, status);

            return res;
        }

        /// <summary>
        ///删除
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public static async Task<bool> Del(long id)
        {
            var model = await GetAdsMaskAsync(id);
            if (model == null || model.Status == Status.Deleted)
            {
                throw new Exception("不存在或已被删除");
            }

            var res = await adsFloatRepo.Del(id);

            return res;
        }


        #endregion

        #region 修改资格核心ID
        public static async Task SetCommpageID(long promotionID, string commpageID)
        {
            await adsFloatRepo.SetCommpageID(promotionID, commpageID);
        }
        #endregion
    }
}
