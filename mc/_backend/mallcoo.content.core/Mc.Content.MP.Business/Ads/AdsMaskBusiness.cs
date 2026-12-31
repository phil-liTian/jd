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
    public class AdsMaskBusiness
    {
        private static PageLocationRepo pageLocationRepo => RepositoryContainer.Resolve<PageLocationRepo>();
        private static AdsMaskRepo adsMaskRepo => RepositoryContainer.Resolve<AdsMaskRepo>();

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
        public static async Task<AdsMask> GetAdsMaskAsync(long id)
        {
            var result = await adsMaskRepo.GetAsync(id);

            return result;
        }

        /// <summary>
        /// 获取遮罩广告列表
        /// </summary>
        /// <returns></returns>
        public static async Task<Tuple<List<AdsMask>, long>> GetAdsMaskListAsync(long mallID, string title, long? refPageId, UserGroupType? userGroup, DateTime? startTime, DateTime? endTime, string sortBy, string sortDirection, int pageIndex = 1, int pageSize = 10)
        {
            var result = await adsMaskRepo.GetListAsync(mallID, title, refPageId, userGroup, startTime, endTime, sortBy, sortDirection, pageIndex, pageSize);

            return result;
        }

        /// <summary>
        /// 新增遮罩广告
        /// </summary>
        /// <returns></returns>
        public static async Task<bool> InsertAsync(AdsMask model)
        {
            return await adsMaskRepo.InsertAsync(model);
        }

        #region 修改资格核心ID
        public static async Task SetCommpageID(long promotionID, string commpageID)
        {
            await adsMaskRepo.SetCommpageID(promotionID, commpageID);
        }
        #endregion

        /// <summary>
        /// 编辑遮罩广告
        /// </summary>
        /// <returns></returns>
        public static async Task<bool> UpdateAsync(AdsMask model)
        {
            return await adsMaskRepo.UpdateAsync(model.ID,model);
        }

        /// <summary>
        /// 更改遮罩广告状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public static async Task<bool> ChangeAdsMaskStatus(long id, Status status)
        {
            var model = await GetAdsMaskAsync(id);
            if (model == null || model.Status == Status.Deleted)
            {
                throw new Exception("不存在或已被删除");
            }

            var res = await adsMaskRepo.ChangeStatusAsync(id, status);

            return res;
        }
        #endregion
    }
}
