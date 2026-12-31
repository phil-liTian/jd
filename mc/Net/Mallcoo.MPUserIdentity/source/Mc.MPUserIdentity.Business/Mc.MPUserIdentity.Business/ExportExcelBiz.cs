
using Mc.Mall.Entity;
using Mc.MPUserIdentity.Repository;

namespace Mc.MPUserIdentity.Business
{
    /// <summary>
    /// 下载中心业务层
    /// </summary>
    public class ExportExcelBiz
    {
        #region 初始化

        /// <summary>
        /// 下载中心仓储
        /// </summary>
        ExportExcelRepo excelRepo { get { return RepositoryContainer.Resolve<ExportExcelRepo>(); } }

        #endregion

        /// <summary>
        /// 新增文件下载
        /// </summary>
        /// <param name="model">文件下载model</param>
        /// <returns></returns>
        public void Insert(ExportExcel model)
        {
            excelRepo.Insert(model);
        }

        /// <summary>
        /// 更新文件下载
        /// </summary>
        /// <param name="model">文件下载model</param>
        /// <returns></returns>
        public void Update(ExportExcel model)
        {
            excelRepo.UpdateOne(a=>a.ID == model.ID, model);
        }

    }
}
