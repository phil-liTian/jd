using Mc.CatCoupon.Job.Repository;
using Mc.CatCoupon.Util;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace Mc.CatCoupon.Job
{
    public class ExportCore
    {
        #region GetInstance
        private static Lazy<ExportCore> _lazy = new Lazy<ExportCore>(() => { return new ExportCore(); });
        public static ExportCore GetInstance
        {
            get { return _lazy.Value; }
        }
        private ExportCore() { }
        #endregion

        #region Repository Init
        /// <summary>
        /// 用户导出任务表仓储
        /// </summary>
        private ExportExcelRespository ExportExcelRep
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<ExportExcelRespository>(); }
        }
        #endregion

        #region 把任务状态改为失败

        /// <summary>
        /// 把任务状态改为失败
        /// </summary>
        /// <param name="uet">用户导出任务表</param>
        /// <returns></returns>
        public async Task Failure(ExportExcel uet)
        {
            await ExportExcelRep.ExportFail(uet.ID, uet.Desc, uet.ExportExcelType).ConfigureAwait(false);
        }

        #endregion

        #region 把任务状态改为成功

        /// <summary>
        /// 把任务状态改为成功
        /// </summary>
        /// <param name="uet">用户导出任务表</param>
        /// <returns></returns>
        public async Task Success(ExportExcel uet)
        {
            await ExportExcelRep.ExportSuccess(uet.ID, uet.DownloadUrl, uet.ExportExcelType).ConfigureAwait(false);
        }

        #endregion

        #region 把任务状态改为导出中

        /// <summary>
        /// 把任务状态改为导出中
        /// </summary>
        /// <param name="uet">用户导出任务表</param>
        /// <returns></returns>
        public async Task ExportIn(ExportExcel uet)
        {
            var update = ExportExcelRespository.Update
                .Set(nameof(ExportExcel.ExportExcelStatus), ExportExcelStatus.ExportIn)
                .Set(nameof(ExportExcel.ExportInTime), DateTime.Now);
            await ExportExcelRep.FindOneAndUpdateAsync(p => p.ID == uet.ID, update: update).ConfigureAwait(false);
        }

        #endregion

        #region 检查此导出任务是否已经执行

        /// <summary>
        /// 检查此导出任务是否已经执行
        /// </summary>
        /// <param name="id">任务ID</param>
        /// <returns>false :尚未执行 true :已经执行过</returns>
        public async Task<bool> CheckExportIn(long id)
        {
            var data = await ExportExcelRep.GetAsync(p => p.ID == id).ConfigureAwait(false);
            if (data.ExportExcelStatus == ExportExcelStatus.Queue)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        #endregion

        public bool IsFileExits(string TempPath)
        {
            return System.IO.Directory.Exists(TempPath) && System.IO.Directory.GetFiles(TempPath, "*.xls").Length > 0;
        }
    }
}
