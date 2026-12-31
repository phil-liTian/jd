using Mc.Incentive.Task.Repository;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Task.Service
{
    /// <summary>
    /// 到数据
    /// </summary>
    public class ExportExcelService
    {
        #region 仓储
        public ExportExcelRepository exportRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<ExportExcelRepository>();
            }
        }
        #endregion

        #region Init

        private static readonly Lazy<ExportExcelService> _lazy = new Lazy<ExportExcelService>(() => { return new ExportExcelService(); });
        public static ExportExcelService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private ExportExcelService() { }

        #endregion


        /// <summary>
        /// 查询出一条待导出的用户数据
        /// </summary>
        /// <returns></returns>
        public async Task<ExportExcel> GetOneOfExportExcel()
        {
            return await exportRep.GetOneOfExportExcel();
        }
        
        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="id">Id</param>
        /// <param name="status">修改状态</param>
        /// <param name="url">下载地址</param>
        /// <param name="desc">描述</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task ModifyStatus(long id, ExportExcelStatus status, string url, string desc)
        {
            await exportRep.ModifyStatus(id: id, status: status, url: url, desc: desc);
        }

    }
}
