using Mc.CatCoupon.Repository.Mongo;
using Mc.CatCoupon.Util;
using Mc.Mall.Entity;

namespace Mc.CatCoupon.MP.Repository
{
    [DependencyIoc(typeof(ExportExcelRespository))]
    public class ExportExcelRespository : MallBaseRepositoryAsync_Mongo<ExportExcel, long>
    {
        /// <summary>
        /// 创建一条下载任务
        /// </summary>
        /// <param name="entity">任务实体</param>
        /// <returns></returns>
        public async Task CreateExportTask(Mc.Mall.Entity.ExportExcel entity)
        {
            await this.InsertAsync(entity);
        }


        #region 判断用户在限定时间内条件是否再次使用
        /// <summary>
        /// 判断用户在限定时间内条件是否再次使用
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="conditions">条件</param>
        /// <param name="minute">时间限制</param>
        public async Task<bool> SearchByTimeSlot(long userId, string queryString, int minute, Mc.Mall.Enum.ExportExcelType exportTaskType)
        {
            var list = await base.GetListAsync(x => x.UID == userId && x.ExportExcelType == exportTaskType && x.FilterExp == queryString && x.CreateTime >= DateTime.Now.AddMinutes(-minute) && x.ExportExcelStatus != Mall.Enum.ExportExcelStatus.Failure);
            if (list != null && list.Count > 0)
            {
                return true;
            }
            else
                return false;
        }

        #endregion
    }
}
