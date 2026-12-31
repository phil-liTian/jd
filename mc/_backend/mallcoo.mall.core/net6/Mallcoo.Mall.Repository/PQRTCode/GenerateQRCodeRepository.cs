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
    /// 二维码生成任务表【异步】
    /// </summary>
    public class GenerateQRCodeRepository : MallSPBaseRepository_Mongo<GenerateQRCode, long>
    {
        #region 查询导出中的数据
        /// <summary>
        /// 查询导出中的数据
        /// </summary>
        /// <returns></returns>
        public async Task<List<GenerateQRCode>> GetExportInList()
        {
            var filter = Filter.Eq(nameof(GenerateQRCode.IsComplate), false) & Filter.Eq(nameof(GenerateQRCode.Status), ExportExcelStatus.ExportIn);
            return await base.GetListAsync(filter: filter, sort: Sort.Ascending(nameof(GenerateQRCode.ID)), limit: 10);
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
            var filter = Filter.Eq(nameof(GenerateQRCode.ID), id) & Filter.Eq(nameof(GenerateQRCode.Status), ExportExcelStatus.ExportIn) & Filter.Eq(nameof(GenerateQRCode.IsComplate), false);
            var update = Update.Set(nameof(GenerateQRCode.Status), status).Set(nameof(GenerateQRCode.ErrCount), 0).Set(nameof(GenerateQRCode.Desc), "");
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        #region 修改执行状态
        /// <summary>
        /// 修改执行状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task ModifyStatus(long id, ExportExcelStatus status, string desc, bool isComplate = false)
        {
            var filter = Filter.Eq(nameof(GenerateQRCode.ID), id);
            if (isComplate)
            {
                var update = Update.Set(nameof(GenerateQRCode.Status), status).Set(nameof(GenerateQRCode.Desc), desc).Set(nameof(GenerateQRCode.IsComplate), isComplate);
                await base.FindOneAndUpdateAsync(filter: filter, update: update);
            }
            else
            {
                var update = Update.Set(nameof(GenerateQRCode.Status), status).Set(nameof(GenerateQRCode.Desc), desc);
                await base.FindOneAndUpdateAsync(filter: filter, update: update);
            }
        }

        #endregion

    }

    /// <summary>
    /// 二维码生成任务表【同步】
    /// </summary>
    public class GenerateQRCodeSyncRepository : MallSPBaseRepositorySync_Mongo<GenerateQRCode, long>
    {
        #region 查询生存码的数据
        /// <summary>
        /// 查询生存码的数据
        /// </summary>
        /// <returns></returns>
        public List<GenerateQRCode> GetList_sync()
        {
            var filter = Filter.Eq(nameof(GenerateQRCode.IsComplate), false) & Filter.Eq(nameof(GenerateQRCode.Status), ExportExcelStatus.Queue);
            return base.GetList(filter: filter);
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
            var filter = Filter.Eq(nameof(GenerateQRCode.ID), id) & Filter.Eq(nameof(GenerateQRCode.Status), ExportExcelStatus.Queue);
            var update = Update.Set(nameof(GenerateQRCode.Status), status);
            return (base.FindOneAndUpdate(filter: filter, update: update)) != null;
        }
        #endregion

        #region 修改状态
        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool ModifyState_Sync(long id, string desc, bool isComplate = true)
        {
            var filter = Filter.Eq(nameof(GenerateQRCode.ID), id);
            var update = Update.Set(nameof(GenerateQRCode.IsComplate), isComplate).Set(nameof(GenerateQRCode.Desc), desc);
            return (base.FindOneAndUpdate(filter: filter, update: update)) != null;
        }
        #endregion

        #region 记录错误次数
        /// <summary>
        /// 记录错误次数
        /// </summary>
        /// <param name="id"></param>
        /// <param name="desc">错误描述</param>
        /// <param name="errCount">允许出现错误次数</param>
        /// <returns></returns>
        public bool ModifyStateErr_Sync(long id, string desc, int errCount, int differCount)
        {
            var filter = Filter.Eq(nameof(GenerateQRCode.ID), id) & Filter.Gt(nameof(GenerateQRCode.ErrCount), errCount);
            var findEn = base.Get(filter);
            if (findEn != null)
            {
                var update = Update.Set(nameof(GenerateQRCode.IsComplate), true).Set(nameof(GenerateQRCode.Desc), desc).Set(nameof(GenerateQRCode.IsBackGroudOpe), true).Set(nameof(GenerateQRCode.ErrCount), 1);
                return (base.FindOneAndUpdate(filter: filter, update: update)) != null;
            }
            else
            {

                var filter1 = Filter.Eq(nameof(GenerateQRCode.ID), id);
                if (differCount < 2)
                {
                    var update = Update.Set(nameof(GenerateQRCode.IsComplate), true).Set(nameof(GenerateQRCode.Desc), desc).Set(nameof(GenerateQRCode.IsBackGroudOpe), true).Set(nameof(GenerateQRCode.ErrCount), 1);
                    base.FindOneAndUpdate(filter: filter1, update: update);
                    return true;
                }
                else
                {
                    var update = Update.Set(nameof(GenerateQRCode.Desc), desc).Inc(nameof(GenerateQRCode.ErrCount), 1);
                    base.FindOneAndUpdate(filter: filter1, update: update);
                    return false;
                }
            }
        }
        #endregion

        #region 修改执行状态
        /// <summary>
        /// 修改执行状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="desc"></param>
        /// <param name="status"></param>
        public bool ModifyStatus_Sync(long id, string desc, ExportExcelStatus status, bool isComplate = false)
        {
            var filter = Filter.Eq(nameof(GenerateQRCode.ID), id);

            if (isComplate)
            {
                var update = Update.Set(nameof(GenerateQRCode.Status), status).Set(nameof(GenerateQRCode.Desc), desc).Set(nameof(GenerateQRCode.IsComplate), true).Set(nameof(GenerateQRCode.IsBackGroudOpe), false);
                return (base.FindOneAndUpdate(filter: filter, update: update)) != null;
            }
            else
            {
                var update = Update.Set(nameof(GenerateQRCode.Status), status).Set(nameof(GenerateQRCode.Desc), desc);
                return (base.FindOneAndUpdate(filter: filter, update: update)) != null;
            }
        }
        #endregion

    }
}
