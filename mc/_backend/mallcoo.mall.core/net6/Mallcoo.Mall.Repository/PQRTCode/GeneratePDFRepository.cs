using Mallcoo.Mall.BaseRepository;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.Mall.Repository
{
    /// <summary>
    /// 异步
    /// </summary>
    public class GeneratePDFRepository : MallSPBaseRepository_Mongo<GeneratePDF, long>
    {
    }

    /// <summary>
    /// 同步
    /// </summary>
    public class GeneratePDFRepository_Sync : MallSPBaseRepositorySync_Mongo<GeneratePDF, long>
    {
        #region 获取需要下载PDF的数据
        /// <summary>
        /// 获取需要下载PDF的数据
        /// </summary>
        /// <returns></returns>
        public List<GeneratePDF> GetDownLoadList_Sync()
        {
            var filter = Filter.Eq(nameof(GeneratePDF.IsDownLoad), false) & Filter.Eq(nameof(GeneratePDF.Status), ExportExcelStatus.Queue);
            return base.GetList(filter: filter);
        }
        #endregion

        #region 修改状态
        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        public bool ModifyStatus_Sync(long id, ExportExcelStatus status)
        {
            var filter = Filter.Eq(nameof(GeneratePDF.ID), id);
            var update = Update.Set(nameof(GeneratePDF.Status), status);
            return base.FindOneAndUpdate(filter: filter, update: update) != null;
        }
        #endregion

        #region 下载成功更新下载地址
        /// <summary>
        /// 下载成功更新下载地址
        /// </summary>
        /// <param name="id"></param>
        /// <param name="downloadurl"></param>
        /// <returns></returns>
        public bool ModifyIsDownLoad_Sync(long id, string downloadurl,bool isDownLoad=true, ExportExcelStatus status= ExportExcelStatus.ExportSuccess,string strErr="")
        {
            var filter = Filter.Eq(nameof(GeneratePDF.ID), id);
            var update = Update.Set(nameof(GeneratePDF.IsDownLoad), isDownLoad)
                               .Set(nameof(GeneratePDF.DownLoadUrl), downloadurl)
                               .Set(nameof(GeneratePDF.DownLoadTime), DateTime.Now)
                               .Set(nameof(GeneratePDF.DownLoadDesc),strErr)
                               .Set(nameof(GeneratePDF.Status), status);
            return (base.FindOneAndUpdate(filter: filter, update: update)) != null;
        }
        #endregion

    }
}
