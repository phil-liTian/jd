using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service
{
    public class DeliveryPointService
    {
        /// <summary>
        /// 投放点-异步仓储
        /// </summary>
        private DeliveryPointRepositoryAsync dpRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<DeliveryPointRepositoryAsync>();
            }
        }

        /// <summary>
        /// 同步
        /// </summary>
        private DeliveryPointRepositorySync dpRepSync
        {
            get
            {
                return RepositoryContainer.Resolve<DeliveryPointRepositorySync>();
            }
        }

        /// <summary>
        /// 一次插入多条记录
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public Task BatchInsert(List<DeliveryPoint> list)
        {
            return dpRepAsync.BatchInsert(list: list);
        }

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="stqcID">二维码ID</param>
        /// <param name="skip">跳过</param>
        /// <param name="limit">每页</param>
        /// <returns></returns>
        public Task<Tuple<List<DeliveryPoint>, long>> GetList(long stqcID, int skip = 0, int limit = 10)
        {
            return dpRepAsync.GetList(stqcID: stqcID, skip: skip, limit: limit);
        }

        /// <summary>
        /// 根据小票二维码ID查询
        /// </summary>
        /// <param name="stqcID"></param>
        /// <returns></returns>
        public Task<List<DeliveryPoint>> GetListByStqcID(long stqcID)
        {
            return dpRepAsync.GetListByStqcID(stqcID: stqcID);
        }

        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        public async Task<List<DeliveryPoint>> GetListByIDList(List<long> idList)
        {
            return await dpRepAsync.GetListByIDList(idList: idList);
        }

        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<DeliveryPoint> GetListByID(long id)
        {
            return await dpRepAsync.GetAsync(id: id);
        }

        #region 同步

        /// <summary>
        /// 根据ID查询（同步）
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public DeliveryPoint GetByID_Sync(long id)
        {
            return dpRepSync.Get(id: id);
        }

        /// <summary>
        /// 根据小票ID查询
        /// </summary>
        /// <param name="stqcID"></param>
        /// <returns></returns>
        public List<DeliveryPoint> GetListByStqcID_Sync(long stqcID)
        {
            return dpRepSync.GetListByStqcID_Sync(stqcID: stqcID);
        }

        #endregion 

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
        //public async Task<List<DeliveryPoint>> GetBySomeQuestion(long mallid, string stqcID, List<long> putList, long? id, Mc.CardVoucher.Enum.DownLoadType type, int downLoadCount, int endDownLoadCount)
        //{
        //    return await dpRepAsync.GetBySomeQuestion(mallid: mallid, stqcID: stqcID, putList: putList, id: id, type: type, downLoadCount: downLoadCount, endDownLoadCount: endDownLoadCount);
        //}

        /// <summary>
        /// 根据商场ID与投放点名称查询二维码ID
        /// </summary>
        /// <param name="mallid">商场ID</param>
        /// <param name="name">投放点名称</param>
        /// <returns></returns>
        public Task<List<long>> GetSTQCIDListByName(long mallid, string name)
        {
            return dpRepAsync.GetSTQCIDListByName(mallid: mallid, name: name);
        }

        /// <summary>
        /// 根据小票二维码IDList查询投放点信息
        /// </summary>
        /// <param name="idlist"></param>
        /// <returns></returns>
        public Task<List<DeliveryPoint>> GetByTicketIDList(List<long> idlist)
        {
            return dpRepAsync.GetByTicketIDList(idlist: idlist);
        }
    }
}
