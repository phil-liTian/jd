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
    /// <summary>
    /// 生成PDF
    /// </summary>
    public class GeneratePDFInfoService
    {
        #region 仓储
        /// <summary>
        /// 同步
        /// </summary>
        private GeneratePDFRepository_Sync gpdf_Sync
        {
            get
            {
                return RepositoryContainer.Resolve<GeneratePDFRepository_Sync>();
            }
        }
        #endregion


        #region 同步
        /// <summary>
        /// 获取需要导出PDF的数据
        /// </summary>
        /// <returns></returns>
        public List<GeneratePDF> GetDownLoadList_Sync()
        {
            return gpdf_Sync.GetDownLoadList_Sync();
        }

        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        public bool ModifyStatus_Sync(long id, ExportExcelStatus status)
        {
           return gpdf_Sync.ModifyStatus_Sync(id: id, status: status);
        }
        /// <summary>
        /// 更改状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="downloadurl"></param>
        /// <returns></returns>
        public bool ModifyIsDownLoad_Sync(long id, string downloadurl, bool isDownLoad = true, ExportExcelStatus status = ExportExcelStatus.ExportSuccess, string strErr = "")
        {
            return gpdf_Sync.ModifyIsDownLoad_Sync(id: id, downloadurl: downloadurl, isDownLoad: isDownLoad, status: status, strErr: strErr);
        }

        #endregion
    }
}
