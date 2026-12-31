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
    /// 生成二维码数据
    /// </summary>
    public class GenerateQRCodeService
    {
        #region 仓储
        /// <summary>
        /// 异步
        /// </summary>
        private GenerateQRCodeRepository createQCode
        {
            get
            {
                return RepositoryContainer.Resolve<GenerateQRCodeRepository>();
            }
        }
        /// <summary>
        /// 同步
        /// </summary>
        private GenerateQRCodeSyncRepository createQCode_sync
        {
            get
            {
                return RepositoryContainer.Resolve<GenerateQRCodeSyncRepository>();
            }
        }
        #endregion


        #region 查询导出中的数据
        /// <summary>
        /// 查询导出中的数据
        /// </summary>
        /// <returns></returns>
        public async Task<List<GenerateQRCode>> GetExportInList()
        {
            return await createQCode.GetExportInList();
        }
        #endregion

        #region 把未完成的数据并且状态为生成中的更改为排队中
        /// <summary>
        /// 把未完成的数据并且状态为生成中的更改为排队中
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task ModifyStatuByIDAIsCom(long id, ExportExcelStatus status)
        {
            await createQCode.ModifyStatuByIDAIsCom(id: id, status: status);
        }
        #endregion

        #region 修改执行状态
        /// <summary>
        /// 修改执行状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <param name="desc"></param>
        /// <param name="isComplate"></param>
        /// <returns></returns>
        public async Task ModifyStatus(long id, ExportExcelStatus status, string desc, bool isComplate = false)
        {
            await createQCode.ModifyStatus(id: id, status: status, desc: desc, isComplate: isComplate);
        }
        #endregion


        #region 同步

        #region 查询生存码的数据(同步)
        /// <summary>
        /// 查询生存码的数据(同步)
        /// </summary>
        /// <returns></returns>
        public List<GenerateQRCode> GetList_sync()
        {
            return createQCode_sync.GetList_sync();
        }
        #endregion

        #region 把排队中更改为导出中
        /// <summary>
        /// 把排队中更改为导出中
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status">更改状态</param>
        /// <returns></returns>
        public bool ModifyStatusQu_Sync(long id, ExportExcelStatus status)
        {
            return createQCode_sync.ModifyStatusQu_Sync(id: id, status: status);
        }
        #endregion

        #region 修改状态
        /// <summary>
        /// 修改状态<同步>
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool ModifyState_Sync(long id, string desc, bool isComplate = true)
        {
            return createQCode_sync.ModifyState_Sync(id: id, desc: desc, isComplate: isComplate);
        }
        #endregion

        #region 记录错误次数
        /// <summary>
        /// 记录错误次数
        /// </summary>
        /// <param name="id"></param>
        /// <param name="desc"></param>
        /// <param name="errCount"></param>
        /// <returns></returns>
        public bool ModifyStateErr_Sync(long id, string desc, int errCount, int differCount)
        {
            return createQCode_sync.ModifyStateErr_Sync(id: id, desc: desc, errCount: errCount, differCount: differCount);
        }

        #endregion

        #region 修改执行状态
        /// <summary>
        ///  修改执行状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="desc"></param>
        /// <param name="status"></param>
        public bool ModifyStatus_Sync(long id, string desc, ExportExcelStatus status, bool isComplate = false)
        {
            return createQCode_sync.ModifyStatus_Sync(id: id, desc: desc, status: status, isComplate: isComplate);
        }
        #endregion


        #endregion


    }
}
