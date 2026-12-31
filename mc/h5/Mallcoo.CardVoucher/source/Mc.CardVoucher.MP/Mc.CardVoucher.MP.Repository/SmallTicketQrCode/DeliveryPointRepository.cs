using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository.Log;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository
{
    /// <summary>
    /// 投放点-异步仓储
    /// </summary>
    public class DeliveryPointRepositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<DeliveryPoint, long>
    {
        #region 初始化

        /// <summary>
        /// 表名
        /// </summary>
        private const string TableName = nameof(DeliveryPoint);

        /// <summary>
        /// 日志记录-异步仓储
        /// </summary>
        private OperatingLogRepositoryAsync olra
        {
            get { return RepositoryContainer.Resolve<OperatingLogRepositoryAsync>(); }
        }

        #endregion

        #region 插入多条

        /// <summary>
        /// 一次插入多条记录
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task BatchInsert(List<DeliveryPoint> list)
        {
            await base.InsertBatchAsync(list);
        }
        #endregion

        #region 查询

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="stqcID">小票二维码ID</param>
        /// <param name="skip"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<Tuple<List<DeliveryPoint>, long>> GetList(long stqcID, int skip = 0, int limit = 10)
        {
            var filter = Filter.Eq(nameof(DeliveryPoint.SmallTicketQrCodeID), stqcID);
            long count = await base.CountAsync(filter: filter);
            var list = await base.GetListAsync(filter: filter, skip: skip, limit: limit,sort:Sort.Ascending(nameof(DeliveryPoint.ID)));
            return new Tuple<List<DeliveryPoint>, long>(list, count);
        }

        /// <summary>
        /// 查找正常的投放点数据
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        public async Task<List<DeliveryPoint>> GetListByIDList(List<long> idList)
        {
            var filter = Filter.In(nameof(DeliveryPoint.ID), idList) & Filter.Eq(nameof(DeliveryPoint.State),Mc.CardVoucher.Enum.State.Normal);
            return await base.GetListAsync(filter: filter);
        }

        /// <summary>
        /// 根据二维码ID查询投放点信息
        /// </summary>
        /// <param name="stqcID"></param>
        /// <returns></returns>
        public async Task<List<DeliveryPoint>> GetListByStqcID(long stqcID)
        {
            var filter = Filter.Eq(nameof(DeliveryPoint.SmallTicketQrCodeID), stqcID);
            return await base.GetListAsync(filter: filter);
        }

        /// <summary>
        /// 获取生成二维码 数据
        /// </summary>
        /// <param name="mallid">商场ID</param>
        /// <param name="stqcID">二维码ID</param>
        /// <param name="putList">已投放的投放点List</param>
        /// <param name="id">投放ID</param>
        /// <param name="type">下载类型</param>
        /// <param name="downLoadCount">下载数量(或开始数量)</param>
        /// <param name="endDownLoadCount">结束数量</param>
        /// <returns></returns>
        //public async Task<List<DeliveryPoint>> GetBySomeQuestion(long mallid,string stqcID,List<long> putList, long? id,Mc.CardVoucher.Enum.DownLoadType type,int downLoadCount,int endDownLoadCount)
        //{
        //    var filter = Filter.Empty;
        //    int limit = Int32.MaxValue;

        //    if (type!= Enum.DownLoadType.All)
        //    {
        //        if (id.HasValue && id.Value > 0)
        //        {
        //            filter = filter & Filter.Eq(nameof(DeliveryPoint.ID), id.Value);
        //        }
        //        filter = filter & Filter.Eq(nameof(DeliveryPoint.MallID), mallid) & Filter.Eq(nameof(DeliveryPoint.SmallTicketQrCodeID), stqcID);

        //        int skip = 0;

        //        if (downLoadCount > 0)
        //        {
        //            limit = downLoadCount;
        //        }
        //        if (type== Enum.DownLoadType.NotDownLoad)
        //        {
        //            if (putList != null)
        //            {
        //                filter = filter & Filter.Nin(nameof(DeliveryPoint.DPID), putList);
        //            }
        //        }
        //        else if(type == Enum.DownLoadType.SelSection)
        //        {
        //            skip = downLoadCount;
        //            limit = (endDownLoadCount - downLoadCount);
        //        }

        //        return await base.GetListAsync(filter: filter, sort: Sort.Ascending(nameof(DeliveryPoint.DPID)), skip: skip, limit: limit);
        //    }
        //    else
        //    {
        //        if (id.HasValue && id.Value > 0)
        //        {
        //            filter = filter & Filter.Eq(nameof(DeliveryPoint.ID), id.Value);
        //        }
        //        filter = filter & Filter.Eq(nameof(DeliveryPoint.MallID), mallid) & Filter.Eq(nameof(DeliveryPoint.SmallTicketQrCodeID), stqcID);

        //        return await base.GetListAsync(filter: filter, sort: Sort.Ascending(nameof(DeliveryPoint.DPID)), limit: limit);
        //    }

        //}

        /// <summary>
        /// 获取生成全部二维码数据
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="stqcID"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<List<DeliveryPoint>> GetGenetaterVCode(long mallid, string stqcID,long id)
        {
            int limit = Int32.MaxValue;
            var filter = Filter.Eq(nameof(DeliveryPoint.ID), id) & Filter.Eq(nameof(DeliveryPoint.MallID), mallid) & Filter.Eq(nameof(DeliveryPoint.SmallTicketQrCodeID), stqcID);

            return await base.GetListAsync(filter: filter, sort: Sort.Ascending(nameof(DeliveryPoint.DPID)), limit: limit);
        }

        /// <summary>
        /// 下载未下载的
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="stqcID"></param>
        /// <param name="id"></param>
        /// <param name="dlcount">已经下载了多少张</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<List<DeliveryPoint>> GetNotDownLoad(long mallid, long stqcID,long? id,int alreadyDLCount, int downLoadCount)
        {
            var filter = Filter.Empty;
            if (id.HasValue && id.Value > 0)
            {
                filter = filter & Filter.Eq(nameof(DeliveryPoint.ID), id.Value);
            }
            filter = filter & Filter.Eq(nameof(DeliveryPoint.MallID), mallid) & Filter.Eq(nameof(DeliveryPoint.SmallTicketQrCodeID), stqcID);

            return await base.GetListAsync(filter: filter);
        }

        /// <summary>
        /// 根据商场ID与投放点名称查询二维码ID
        /// </summary>
        /// <param name="mallid">商场ID</param>
        /// <param name="name">投放点名称</param>
        /// <returns></returns>
        //public async Task<List<string>> GetSTQCIDListByName(long mallid, string name)
        public async Task<List<long>> GetSTQCIDListByName(long mallid, string name)
        {
            var filter = Filter.Eq(nameof(DeliveryPoint.MallID), mallid) & Filter.Eq(nameof(DeliveryPoint.ThirdPartyName), name);
            var list = await base.GetListAsync(filter: filter);
            if (list != null && list.Count > 0)
            {
                return list.Select(o => o.SmallTicketQrCodeID).ToList();
            }
            else
            {
                return new List<long>();
            }
        }

        /// <summary>
        /// 根据小票二维码IDList查询投放点信息
        /// </summary>
        /// <param name="idlist">小票二维码IDList</param>
        /// <returns></returns>
        public async Task<List<DeliveryPoint>> GetByTicketIDList(List<long> idlist)
        {
            var filter = Filter.In(nameof(DeliveryPoint.SmallTicketQrCodeID), idlist);
            return await base.GetListAsync(filter: filter);
        }


        #endregion

    }

    /// <summary>
    /// 同步
    /// </summary>
    public class DeliveryPointRepositorySync : CardVoucherBaseRepository_Mongo<DeliveryPoint, long>
    {
        /// <summary>
        /// 通过小票ID查询
        /// </summary>
        /// <param name="stqcID"></param>
        /// <returns></returns>
        public List<DeliveryPoint> GetListByStqcID_Sync(long stqcID)
        {
            var filter = Filter.Eq(nameof(DeliveryPoint.SmallTicketQrCodeID), stqcID);
            return base.GetList(filter: filter);
        }
    }

}
