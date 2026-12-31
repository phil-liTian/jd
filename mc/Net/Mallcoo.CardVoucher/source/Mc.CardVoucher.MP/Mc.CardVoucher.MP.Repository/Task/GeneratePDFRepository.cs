using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository
{
    /// <summary>
    /// 生成PDF
    /// </summary>
    public class GeneratePDFRepository : CardVoucherBaseRepositoryAsync_Mongo<GeneratePDF, long>
    {
        #region 查询生成PDF的数据
        /// <summary>
        /// 查询生成PDF的数据
        /// </summary>
        /// <param name="mallid">商场ID</param>
        /// <param name="ticketID">二维码ID</param>
        /// <param name="dpointID">投放点ID</param>
        /// <param name="dltype">下载类型</param>
        /// <param name="skip">跳过多少条记录</param>
        /// <param name="limit">查询多少条记录</param>
        /// <returns></returns>
        public async Task<List<GeneratePDF>> GetList(long mallid,long ticketID,long? dpointID, DownLoadType dltype,int skip,int limit)
        {
            var filter = Filter.Eq(nameof(GeneratePDF.MallID), mallid) & Filter.Eq(nameof(GeneratePDF.SmallTicketQrCodeID), ticketID);
            if(dpointID.HasValue && dpointID.Value>0)
            {
                filter = filter & Filter.Eq(nameof(GeneratePDF.DeliveryPointID), dpointID.Value);
            }
            int _skip = 0;//跳过多少
            int _limit = 0;//查询多少条数据
            switch (dltype)
            {
                case DownLoadType.All:
                    _limit = int.MaxValue;
                    break;
                case DownLoadType.NotDownLoad:
                    filter = filter & Filter.Eq(nameof(GeneratePDF.IsDownLoad), false);
                    _limit = limit;
                    break;
                case DownLoadType.SelSection:
                    _skip = skip;
                    _limit = limit;
                    break;
            }
            return await base.GetListAsync(filter: filter, skip: _skip, limit: _limit);
        }

        #endregion 

        /// <summary>
        /// 获取需要下载PDF的数据
        /// </summary>
        /// <returns></returns>
        public async Task<List<GeneratePDF>> GetDownLoadList()
        {
            var filter = Filter.Eq(nameof(GeneratePDF.IsDownLoad), false);
            return await base.GetListAsync(filter: filter);
        }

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
        public async Task<Tuple<List<GeneratePDF>,long>> GetTupleList(long mid,long uid, ExportTaskStatus status, DateTime? startTime,DateTime? endTime,bool? isSuccess,int skip=0,int limit=10)
        {
            //取得查询条件
            var filter = GetSelWhere(mid: mid, uid: uid, status: status, startTime: startTime, endTime: endTime, isSuccess: isSuccess);
            //查询当前条件下数据的数量
            long count = await this.CountAsync(filter: filter);
            var list =await base.GetListAsync(filter: filter, skip: skip, limit: limit,sort:Sort.Descending(x=>x.ID));
            return new Tuple<List<GeneratePDF>, long>(list, count);
        }

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="isSuccess">是否成功</param>
        /// <returns></returns>
        private FilterDefinition<GeneratePDF> GetSelWhere(long mid, long uid, ExportTaskStatus status, DateTime? startTime, DateTime? endTime, bool? isSuccess)
        {
           var filter = Filter.Eq(nameof(GeneratePDF.MallID), mid) & Filter.Eq(nameof(GeneratePDF.UID), uid);
            if(isSuccess.HasValue)
            {
                filter = filter & Filter.Eq(nameof(GeneratePDF.IsDownLoad), isSuccess.Value);
            }
            if(startTime.HasValue)
            {
                filter = filter & Filter.Gte(nameof(GeneratePDF.DownLoadTime), startTime.Value);
            }
            if (endTime.HasValue)
            {
                filter = filter & Filter.Lt(nameof(GeneratePDF.DownLoadTime), endTime.Value.AddDays(1));
            }
            if(status>0)
            {
                filter = filter & Filter.Gte(nameof(GeneratePDF.Status), status);
            }

            return filter;
        }

        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> ModifyIsDownLoad(long id,string downloadurl)
        {
            var filter = Filter.Eq(nameof(GeneratePDF.ID), id);
            var update = Update.Set(nameof(GeneratePDF.IsDownLoad), true).Set(nameof(GeneratePDF.DownLoadUrl), downloadurl).Set(nameof(GeneratePDF.DownLoadTime),DateTime.Now);
            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

        public async Task<List<GeneratePDF>> GetExportInList()
        {
            var filter = Filter.Eq(nameof(GeneratePDF.IsDownLoad), false) & Filter.Eq(nameof(GeneratePDF.Status), ExportTaskStatus.ExportIn);
            //var udpate = Update.Set(nameof(GeneratePDF.Status), ExportTaskStatus.Queue);
            return await base.GetListAsync(filter: filter);
        }

        public async Task Call_Queue(long id, ExportTaskStatus status)
        {
            var filter = Filter.Eq(nameof(GeneratePDF.ID), id);
            var update = Update.Set(nameof(GeneratePDF.Status), status);
            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 修改描述
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> ModifyDesc(long id, string desc)
        {
            var filter = Filter.Eq(nameof(GeneratePDF.ID), id);
            var update = Update.Set(nameof(GeneratePDF.DownLoadDesc), desc).Set(nameof(GeneratePDF.IsDownLoad), true);
            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

    }

    public class GeneratePDFRepository_Sync : CardVoucherBaseRepository_Mongo<GeneratePDF, long>
    {
        /// <summary>
        /// 获取需要下载PDF的数据
        /// </summary>
        /// <returns></returns>
        public List<GeneratePDF> GetDownLoadList_Sync()
        {
            var filter = Filter.Eq(nameof(GeneratePDF.IsDownLoad), false) & Filter.Eq(nameof(GeneratePDF.Status), ExportTaskStatus.Queue);
            return base.GetList(filter: filter);
        }


        public void ModifyStatus_Sync(long id, ExportTaskStatus status)
        {
            var filter = Filter.Eq(nameof(GeneratePDF.ID), id);
            var update = Update.Set(nameof(GeneratePDF.Status), status);
            base.FindOneAndUpdate(filter: filter, update: update);
        }

        ///// <summary>
        ///// 修改状态
        ///// </summary>
        ///// <param name="id"></param>
        ///// <param name="status"></param>
        ///// <param name="desc"></param>
        ///// <param name="isDownLoad"></param>
        //public void ModifyStatus_Sync(long id,ExportTaskStatus status,string desc,bool isDownLoad=false)
        //{
        //    var filter = Filter.Eq(nameof(GeneratePDF.ID), id);
        //    if(string.IsNullOrEmpty(desc))
        //    {
        //        var update = Update.Set(nameof(GeneratePDF.Status), status).Set(nameof(GeneratePDF.IsDownLoad), isDownLoad);
        //        base.FindOneAndUpdate(filter: filter, update: update);
        //    }else
        //    {
        //        var update = Update.Set(nameof(GeneratePDF.Status), status).Set(nameof(GeneratePDF.DownLoadDesc), desc).Set(nameof(GeneratePDF.IsDownLoad), isDownLoad);
        //        base.FindOneAndUpdate(filter: filter, update: update);
        //    }           
        //}

        /// <summary>
        /// 下载成功更新下载地址
        /// </summary>
        /// <param name="id"></param>
        /// <param name="downloadurl"></param>
        /// <returns></returns>
        public bool ModifyIsDownLoad_Sync(long id, string downloadurl)
        {
            var filter = Filter.Eq(nameof(GeneratePDF.ID), id);
            var update = Update.Set(nameof(GeneratePDF.IsDownLoad), true).Set(nameof(GeneratePDF.DownLoadUrl), downloadurl).Set(nameof(GeneratePDF.DownLoadTime), DateTime.Now).Set(nameof(GeneratePDF.Status),ExportTaskStatus.ExportSuccess);
            return (base.FindOneAndUpdate(filter: filter, update: update)) != null;
        }

    }

}
