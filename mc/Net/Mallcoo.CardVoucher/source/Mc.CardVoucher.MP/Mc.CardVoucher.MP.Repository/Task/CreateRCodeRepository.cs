using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository
{
    public class CreateRCodeRepository : CardVoucherBaseRepositoryAsync_Mongo<GenerateQRCode, long>
    {
        #region 判断是否已经启动生成
        /// <summary>
        /// 判断是否已经启动生成
        /// </summary>
        /// <param name="ticketCodeID"></param>
        /// <param name="deliverPointID"></param>
        /// <returns></returns>
        public async Task<bool> SearchByTimeSlot(long ticketCodeID,long deliverPointID)
        {
            var filter = Filter.Eq(nameof(GenerateQRCode.SmallTicketQrCodeID), ticketCodeID) & Filter.Eq(nameof(GenerateQRCode.DeliveryPointID), deliverPointID);
            var list = await base.GetListAsync(filter: filter);
            if (list != null && list.Count > 0)
            {
                return true;
            }
            else
                return false;
        }
        #endregion

        #region 修改生成状态
        /// <summary>
        /// 修改生成状态
        /// </summary>
        /// <param name="ticketCodeID"></param>
        /// <param name="deliverPointID"></param>
        /// <returns></returns>
        public async Task<bool> ContinueGenerate(long ticketCodeID, long deliverPointID)
        {
            var filter = Filter.Eq(nameof(GenerateQRCode.SmallTicketQrCodeID), ticketCodeID) & Filter.Eq(nameof(GenerateQRCode.DeliveryPointID), deliverPointID);
            var update = Update.Set(nameof(GenerateQRCode.IsComplate), false).Set(nameof(GenerateQRCode.Status), Enum.ExportTaskStatus.Queue).Set(nameof(GenerateQRCode.IsBackGroudOpe), false).Set(nameof(GenerateQRCode.ErrCount),0).Set(nameof(GenerateQRCode.Desc),"");
            return (await base.FindOneAndUpdateAsync(filter: filter, update: update) != null);
        }
        #endregion 

        #region 根据TicketID查询
        /// <summary>
        /// 根据TicketID查询
        /// </summary>
        /// <param name="ticketID"></param>
        /// <returns></returns>
        public async Task<List<GenerateQRCode>> GetByTicketID(long ticketID)
        {
            var filter = Filter.Eq(nameof(GenerateQRCode.SmallTicketQrCodeID), ticketID);
            return await base.GetListAsync(filter: filter,sort:Sort.Descending(nameof(GenerateQRCode.ID)));
        }

        #endregion

        #region 生成二维码之后更新状态
        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> ModifyState(long id,string desc,Enum.ExportTaskStatus status,bool isComplate=true)
        {
            var filter = Filter.Eq(nameof(GenerateQRCode.ID), id);
            var update = Update.Set(nameof(GenerateQRCode.IsComplate), isComplate).Set(nameof(GenerateQRCode.Desc), desc).Set(nameof(GenerateQRCode.Status), status);
            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }


        /// <summary>
        /// 修改执行状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task ModifyStatus(long id, Enum.ExportTaskStatus status, string desc, bool isComplate = false)
        {
            var filter = Filter.Eq(nameof(GenerateQRCode.ID), id);
            if (isComplate)
            {
                var update = Update.Set(nameof(GenerateQRCode.Status), status).Set(nameof(GenerateQRCode.Desc), desc).Set(nameof(GenerateQRCode.IsComplate), isComplate);
                await base.FindOneAndUpdateAsync(filter: filter, update: update);
            }
            else
            {
                var update = Update.Set(nameof(GenerateQRCode.Status), status).Set(nameof(GenerateQRCode.Desc),desc);
                await base.FindOneAndUpdateAsync(filter: filter, update: update);
            }
        }

        /// <summary>
        /// 把未完成的数据并且状态为生成中的更改为排队中
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task ModifyStatuByIDAIsCom(long id, Enum.ExportTaskStatus status)
        {
            var filter = Filter.Eq(nameof(GenerateQRCode.ID), id) & Filter.Eq(nameof(GenerateQRCode.Status),Enum.ExportTaskStatus.ExportIn) & Filter.Eq(nameof(GenerateQRCode.IsComplate), false);
            var update = Update.Set(nameof(GenerateQRCode.Status), status).Set(nameof(GenerateQRCode.ErrCount), 0).Set(nameof(GenerateQRCode.Desc), "");
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion

        #region 查询需要

        /// <summary>
        /// 查询生存码的数据
        /// </summary>
        /// <returns></returns>
        public async Task<List<GenerateQRCode>> GetList()
        {
            var filter = Filter.Eq(nameof(GenerateQRCode.IsComplate), false);
            return await base.GetListAsync(filter: filter);
        }

        /// <summary>
        /// 查询最早的排队中的数据
        /// </summary>
        /// <returns></returns>
        public async Task<GenerateQRCode> GetTheEarliest()
        {
            var filter = Filter.Eq(nameof(GenerateQRCode.IsComplate), false) & Filter.Eq(nameof(GenerateQRCode.Status), Enum.ExportTaskStatus.Queue);
            var sort = Sort.Ascending(nameof(GenerateQRCode.ID));
            return await base.GetAsync(filter: filter, sort: sort);
        }

        /// <summary>
        /// 查询导出中的数据
        /// </summary>
        /// <returns></returns>
        public async Task<List<GenerateQRCode>> GetExportInList()
        {
            var filter = Filter.Eq(nameof(GenerateQRCode.IsComplate), false) & Filter.Eq(nameof(GenerateQRCode.Status), Enum.ExportTaskStatus.ExportIn);
            return await base.GetListAsync(filter: filter,sort:Sort.Ascending(nameof(GenerateQRCode.ID)),limit:10);
        }

        #endregion

    }

    /// <summary>
    /// 同步创建QRCode
    /// </summary>
    public class CreateRCodeRepository_Sync : CardVoucherBaseRepository_Mongo<GenerateQRCode, long>
    {
        #region 查询需要获取QRCode的数据

        /// <summary>
        /// 查询生存码的数据
        /// </summary>
        /// <returns></returns>
        public List<GenerateQRCode> GetList_sync()
        {
            var filter = Filter.Eq(nameof(GenerateQRCode.IsComplate), false) & Filter.Eq(nameof(GenerateQRCode.Status),Enum.ExportTaskStatus.Queue);
            return base.GetList(filter: filter);
        }

        /// <summary>
        ///  查找最早排队的数据
        /// </summary>
        /// <returns></returns>
        public GenerateQRCode GetTheEarliest()
        {
            var filter = Filter.Eq(nameof(GenerateQRCode.IsComplate), false) & Filter.Eq(nameof(GenerateQRCode.Status), Enum.ExportTaskStatus.Queue);
            var sort = Sort.Ascending(nameof(GenerateQRCode.ID));
            return base.Get(filter: filter, sort: sort);
        }

        /// <summary>
        /// 修改执行状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="desc"></param>
        /// <param name="status"></param>
        public bool ModifyStatus_Sync(long id, string desc, Enum.ExportTaskStatus status, bool isComplate = false)
        {
            var filter = Filter.Eq(nameof(GenerateQRCode.ID), id);
            
            if(isComplate)
            {
                var update = Update.Set(nameof(GenerateQRCode.Status), status).Set(nameof(GenerateQRCode.Desc), desc).Set(nameof(GenerateQRCode.IsComplate), true).Set(nameof(GenerateQRCode.IsBackGroudOpe), false);
                return (base.FindOneAndUpdate(filter: filter, update: update)) != null;
            }
            else
            {
                var update = Update.Set(nameof(GenerateQRCode.Status), status).Set(nameof(GenerateQRCode.Desc), desc);
                return (base.FindOneAndUpdate(filter: filter, update: update))!=null;
            }
        }

        /// <summary>
        /// 把排队中更改为导出中
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status">更改状态</param>
        /// <returns></returns>
        public bool ModifyStatusQu_Sync(long id, Enum.ExportTaskStatus status)
        {
            var filter = Filter.Eq(nameof(GenerateQRCode.ID), id) & Filter.Eq(nameof(GenerateQRCode.Status),Enum.ExportTaskStatus.Queue);
            var update = Update.Set(nameof(GenerateQRCode.Status), status);
            return (base.FindOneAndUpdate(filter: filter, update: update)) != null;
        }


        #endregion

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

        /// <summary>
        /// 记录错误次数
        /// </summary>
        /// <param name="id"></param>
        /// <param name="desc">错误描述</param>
        /// <param name="errCount">允许出现错误次数</param>
        /// <returns></returns>
        public bool ModifyStateErr_Sync(long id, string desc,int errCount,int differCount)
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
                
                var filter1= Filter.Eq(nameof(GenerateQRCode.ID), id);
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
    }
}
