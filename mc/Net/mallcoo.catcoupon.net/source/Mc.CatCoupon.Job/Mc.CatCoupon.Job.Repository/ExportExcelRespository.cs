using Mc.CatCoupon.Repository.Mongo;
using Mc.CatCoupon.Util;
using Mc.Mall.Entity;
using MongoDB.Driver;

namespace Mc.CatCoupon.Job.Repository
{
    [DependencyIoc(typeof(ExportExcelRespository))]
    public class ExportExcelRespository :  MallBaseRepositoryAsync_Mongo<ExportExcel, long>
    {
        /// <summary>
        /// 完成指定的一条导出任务
        /// </summary>
        /// <param name="id">任务ID</param>
        /// <param name="downloadUrl">下载完成路径</param>
        /// <returns></returns>
        public async Task ExportSuccess(long id, string downloadUrl, Mall.Enum.ExportExcelType exportExcelType)
        {
            var filter = Filter.Where(x => x.ID == id && x.ExportExcelType == exportExcelType && x.ExportExcelStatus == Mall.Enum.ExportExcelStatus.ExportIn);
            var update = Update.Set(x => x.ExportExcelStatus, Mall.Enum.ExportExcelStatus.ExportSuccess).Set(x => x.DownloadUrl, downloadUrl);

            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 将指定的一条导出任务置为失败
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="desc">错误描述</param>
        /// <returns></returns>
        public async Task ExportFail(long id, string desc, Mall.Enum.ExportExcelType exportExcelType)
        {
            var filter = Filter.Where(x => x.ID == id && x.ExportExcelType == exportExcelType && x.ExportExcelStatus == Mall.Enum.ExportExcelStatus.ExportIn);
            var update = Update.Set(x => x.ExportExcelStatus, Mall.Enum.ExportExcelStatus.Failure).Set(x => x.Desc, desc);

            await this.UpdateOneAsync(filter, update);
        }
    }
}
