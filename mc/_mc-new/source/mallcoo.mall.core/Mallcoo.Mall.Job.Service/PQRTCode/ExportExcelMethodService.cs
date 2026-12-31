using Mallcoo.Mall.BaseRepository;
using Mallcoo.Mall.Repository;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.Mall.Job.Service
{
    public class ExportExcelMethodService
    {
        #region 仓储
        /// <summary>
        /// 数据列表
        /// </summary>
        private ExportExcelRepository exportExcelRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ExportExcelRepository>();
            }
        }


        #endregion


        #region 查询需要导数据的列表
        /// <summary>
        /// 查询需要导数据的列表
        /// </summary>
        /// <param name="exportExcelType"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<ExportExcel>> GetList(ExportExcelType exportExcelType, int pageIndex = 1, int pageSize = 10)
        {
            return await exportExcelRepo.GetList(exportExcelType: exportExcelType, pageIndex: pageIndex, pageSize: pageSize);
        }

        #endregion

        #region 
        /// <summary>
        /// 修改记录
        /// </summary>
        /// <param name="id"></param>
        /// <param name="exportExcelStatus"></param>
        /// <param name="desc"></param>
        /// <param name="downLoadUrl"></param>
        /// <returns></returns>
        private async Task ModifyResult(long id, ExportExcelStatus exportExcelStatus, string desc, string downLoadUrl)
        {
            await exportExcelRepo.ModifyResult(id: id, exportExcelStatus: exportExcelStatus, desc: desc, downLoadUrl: downLoadUrl);
        }
        #endregion

        #region 导出失败
        /// <summary>
        /// 导出失败记录失败原因
        /// </summary>
        /// <param name="id"></param>
        /// <param name="desc"></param>
        /// <returns></returns>
        public async Task Failure(long id,string desc)
        {
            await ModifyResult(id: id, exportExcelStatus: ExportExcelStatus.Failure, desc: desc, downLoadUrl: "");
        }

        #endregion

        #region 导出失败
        /// <summary>
        /// 导出失败记录失败原因
        /// </summary>
        /// <param name="id"></param>
        /// <param name="desc"></param>
        /// <returns></returns>
        public async Task Success(long id, string desc,string downLoadUrl)
        {
            await ModifyResult(id: id, exportExcelStatus: ExportExcelStatus.ExportSuccess, desc: desc, downLoadUrl: downLoadUrl);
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
            return await exportExcelRepo.CheckExportIn(id: id);
        }

        #endregion

    }
}
