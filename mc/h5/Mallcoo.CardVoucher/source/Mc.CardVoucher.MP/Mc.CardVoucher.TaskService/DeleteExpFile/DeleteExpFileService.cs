using Mc.CardVoucher.MP.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService
{
    /// <summary>
    /// 导出文件删除任务
    /// </summary>
    public class DeleteExpFileService
    {
        #region 初始化

        /// <summary>
        /// 文件删除服务
        /// </summary>
        private static DelExpFileService deleteExpFileService = new DelExpFileService();

        #endregion

        #region 启动

        /// <summary>
        /// 启动
        /// </summary>
        /// <returns></returns>
        public async Task Start()
        {
            try
            {
                await deleteExpFileService.ExpiredFileDelete(AppDomain.CurrentDomain.BaseDirectory + "CouponExport/", ConfigHelper.ExportSaveDays).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Mallcoo.Extensions.NLogFactory.Instance.Info("DeleteExpFileService Error，Message：{0}", ex.ToString());
            }
        }

        #endregion
    }
}
