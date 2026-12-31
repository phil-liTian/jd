using Mallcoo.Mall.BaseRepository;
using Mallcoo.Mall.Repository;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.Mall.Job.Service
{
    public class SmallTicketQrCodeInfoService
    {
        #region 仓储
        /// <summary>
        /// 异步
        /// </summary>
        private SmallTicketQrCodeInfoRepository stqciRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<SmallTicketQrCodeInfoRepository>();
            }
        }
        /// <summary>
        /// 同步
        /// </summary>
        private SmallTicketQrCodeInfoSyncRepository stqciRepSync
        {
            get
            {
                return RepositoryContainer.Resolve<SmallTicketQrCodeInfoSyncRepository>();
            }
        }
        #endregion


        #region 根据投放ID查询 
        /// <summary>
        /// 根据投放ID查询
        /// </summary>
        /// <param name="pointID"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<long> GetByPointID(long pointID)
        {
            return await stqciRepAsync.GetByPointID(pointID: pointID);
        }
        #endregion

        #region 查询最近一次生成记录
        /// <summary>
        /// 查询最近一次生成的记录
        /// </summary>
        /// <param name="pointID"></param>
        /// <returns></returns>
        public async Task<bool> GetCreateTimeByPointID(long pointID, DateTime time)
        {
            return await stqciRepAsync.GetCreateTimeByPointID(pointID: pointID, time: time);
        }
        #endregion


        #region 同步

        /// <summary>
        /// 根据投放ID查询_同步
        /// </summary>
        /// <param name="pointID"></param>
        /// <returns></returns>
        public long GetByPointID_Sync(long pointID)
        {
            return stqciRepSync.GetByPointID_Sync(pointID: pointID);
        }

        /// <summary>
        /// 新增<同步>
        /// </summary>
        /// <param name="entity"></param>
        public void Add_Sync(SmallTicketQrCodeInfo entity)
        {
            entity.ID = Mc.Util.GUDIHelper.GetBy16();
            while (entity.ID.Contains("-"))
            {
                entity.ID = Mc.Util.GUDIHelper.GetBy16();
            }
            stqciRepSync.Insert(entity: entity);
        }

        /// <summary>
        /// 根据小票ID查询
        /// </summary>
        /// <param name="ticketID"></param>
        /// <returns></returns>
        public List<SmallTicketQrCodeInfo> GetByTicketID_Sync(long ticketID)
        {
            return stqciRepSync.GetByTicketID_Sync(ticketID: ticketID);
        }

        /// <summary>
        /// 把下载的数据变为已下载
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        public bool ModifyIsGeneratePDF_Sync(List<string> idList)
        {
            return stqciRepSync.ModifyIsGeneratePDF_Sync(idList: idList);
        }

        #endregion

    }
}
