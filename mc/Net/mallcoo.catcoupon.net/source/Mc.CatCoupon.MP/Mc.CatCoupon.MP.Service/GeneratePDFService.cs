using Mc.CatCoupon.Entity;
using Mc.CatCoupon.MP.Repository;
using Mc.CatCoupon.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.CatCoupon.MP.Service
{
    [DependencyIoc(typeof(GeneratePDFService))]
    public class GeneratePDFService
    {
        private GeneratePDFRepository gpdf
        {
            get
            {
                return GlobalAppContext.ServiceProvider.GetRequiredService<GeneratePDFRepository>();
            }
        }

        private GeneratePDFRepository_Sync gpdf_Sync
        {
            get
            {
                return GlobalAppContext.ServiceProvider.GetRequiredService<GeneratePDFRepository_Sync>();
            }
        }

        #region 新增

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task PDFInsert(GeneratePDF entity)
        {
            await gpdf.InsertAsync(entity);
        }

        #endregion

        /// <summary>
        /// 获取需要下载PDF的数据
        /// </summary>
        /// <returns></returns>
        public async Task<List<GeneratePDF>> GetDownLoadList()
        {
            return await gpdf.GetDownLoadList();
        }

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
        public void ModifyStatus_Sync(long id,Mc.CatCoupon.Enum.ExportTaskStatus status)
        {
            gpdf_Sync.ModifyStatus_Sync(id: id, status: status);
        }

        #endregion

        /// <summary>
        /// 查询列表
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="uid">用户ID</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="isSuccess">是否下载成功</param>
        /// <param name="skip"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<Tuple<List<GeneratePDF>, long>> GetTupleList(long mid, long uid,Enum.ExportTaskStatus status, DateTime? startTime, DateTime? endTime, bool? isSuccess, int skip = 0, int limit = 10)
        {
            return await gpdf.GetTupleList(mid: mid, uid: uid,status:status, startTime: startTime, endTime: endTime, isSuccess: isSuccess, skip: skip, limit: limit);
        }

        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> ModifyIsDownLoad(long id,string downloadurl)
        {
            return await gpdf.ModifyIsDownLoad(id: id,downloadurl:downloadurl);
        }

        public async Task<List<GeneratePDF>> GetExportInList()
        {
            return await gpdf.GetExportInList();
        }

        public async Task Call_Queue(long id,Enum.ExportTaskStatus status)
        {
            await gpdf.Call_Queue(id: id, status: status);
        }

        /// <summary>
        /// 修改描述
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> ModifyDesc(long id, string desc)
        {
            return await gpdf.ModifyDesc(id: id, desc: desc);
        }

        #region 同步

        public bool ModifyIsDownLoad_Sync(long id, string downloadurl)
        {
            return gpdf_Sync.ModifyIsDownLoad_Sync(id: id, downloadurl: downloadurl);
        }


        #endregion 

    }
}
