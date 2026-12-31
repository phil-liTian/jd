using Mc.Custom.Entity;
using Mc.Custom.Entity.YDYun;
using Mc.Custom.Enum;
using Mc.Custom.MP.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;
using Mc.Custom.Entity.LD;
using Mc.Custom.Enum.LD;

namespace Mc.Custom.MP.Business
{
    /// <summary>
    /// 关键字
    /// </summary>
    public class CrmDataSyncLogBusiness
    {
        private static CrmDataSyncLogRepository dataSyncLogRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<CrmDataSyncLogRepository>(); }
        }

        private static SyncRecordRepository syncRecordRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<SyncRecordRepository>(); }
        }

        private static CommercialTypeShipRepository commercialTypeShipRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<CommercialTypeShipRepository>(); }
        }

        private static ShopFloorShipRepository shopFloorShipRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<ShopFloorShipRepository>(); }
        }

        private static MallRelationShipRepository mallRelationShipRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<MallRelationShipRepository>(); }
        }


        public static async Task<Tuple<long, List<CrmDataSyncLog>>> GetSyncLogList(long mallId, string keyword, DateTime? startTime, 
            DateTime? endTime,int? status,
            int pageIndex = 1, int pageSize = 10, SyncType? syncType = null)
        {
            var filter = CrmDataSyncLogRepository.Filter.Where(e => e.MallID == mallId);
            
            if (!string.IsNullOrEmpty(keyword))
            {
                filter = CrmDataSyncLogRepository.Filter.And(filter, CrmDataSyncLogRepository.Filter.Where(e => e.Name.Contains(keyword)));
            }
            if (status.HasValue)
            {
                filter = CrmDataSyncLogRepository.Filter.And(filter, CrmDataSyncLogRepository.Filter.Where(e => e.SyncResult == Convert.ToBoolean(status)));
            }
            if(syncType.HasValue)
            {
                filter = CrmDataSyncLogRepository.Filter.And(filter, CrmDataSyncLogRepository.Filter.Where(e => e.SyncType == syncType));
            }
            if (startTime.HasValue)
            {
                filter = CrmDataSyncLogRepository.Filter.And(filter, CrmDataSyncLogRepository.Filter.Where(e => e.SyncTime >= startTime));
            }
            if (endTime.HasValue)
            {
                filter = CrmDataSyncLogRepository.Filter.And(filter, CrmDataSyncLogRepository.Filter.Where(e => e.SyncTime < endTime));
            }

            var count = await dataSyncLogRepository.CountAsync(filter);
            var list = await dataSyncLogRepository.GetListAsync(filter, sort: CrmDataSyncLogRepository.Sort.Descending(e => e.SyncTime), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<CrmDataSyncLog>>(count, list);
        }

        public static async Task ReSyncData(long id,long mallid = 0)
        {
            if(id == 0)
            {
                // 所有绿地数据
                await dataSyncLogRepository.UpdateManyAsync(CrmDataSyncLogRepository.Filter.Where(e => 
                    e.SyncStatus == SyncStatus.Fail && e.SyncType == SyncType.SalesData && e.MallID == mallid),
                    CrmDataSyncLogRepository.Update.Set(e=>e.SyncStatus, SyncStatus.Doing));
            }
            else
            {
                var log = await dataSyncLogRepository.GetAsync(id);
                if (log != null)
                {
                    log.SyncStatus = Enum.LD.SyncStatus.Doing;
                }
                await dataSyncLogRepository.UpdateOneAsync(e => e.ID == id, log);
            }
        }

        public static async Task ReAllSyncData(long mallid,int month = 6)
        {
            // 从六个月前重新同步
            var ls = DateTime.Now.AddMonths(-month);
            await syncRecordRepository.UpdateManyAsync(e => e.MallID == mallid, Builders<SyncRecord>.Update.Set(e=>e.LastSyncTime, ls));
        }

        public static async Task InsertAddComm(CommercialTypeShip commercialTypeShip)
        {
           
            // 存在则更新,不存在则新增
            await commercialTypeShipRepository.FindOneAndUpdateAsync(e => e.MallID == commercialTypeShip.MallID && e.Crm_First_Code == commercialTypeShip.Crm_First_Code
                && e.Crm_Second_Code == commercialTypeShip.Crm_Second_Code, commercialTypeShip,true);
        }
        public static async Task InsertAddShopFloor(ShopFloorShip floorShip)
        {
            // 存在则更新,不存在则新增
            await shopFloorShipRepository.FindOneAndUpdateAsync(e => e.MallID == floorShip.MallID && e.Crm_Floor_ID == floorShip.Crm_Floor_ID,
                floorShip, true);
        }


        #region 获取映射列表
       /// <summary>
       /// 获取业态映射数据
       /// </summary>
       /// <returns></returns>
        public static async Task<Tuple<List<CommercialTypeShip>, long>> getCommercialTypeShipList(long mallId, string keyword, int pageIndex , int pageSize) {
            var filter = CommercialTypeShipRepository.Filter.Where(e => e.MallID == mallId);
            if (!string.IsNullOrEmpty(keyword)) {
                filter = CommercialTypeShipRepository.Filter.And(filter, CommercialTypeShipRepository.Filter.Where(e => e.Crm_First_Code == keyword || e.Crm_Second_Code == keyword || e.Mallcoo_First_Code == keyword || e.Mallcoo_Second_Code == keyword||e.Crm_Name== keyword));
            }
            return  await commercialTypeShipRepository.TupleList(filter, CommercialTypeShipRepository.Sort.Ascending(x => x.ID), pageIndex, pageSize);
        }
        /// <summary>
        /// 获取楼层映射
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="keyword"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<Tuple<List<ShopFloorShip>, long>> getShopFloorShipList(long mallId, string keyword, int pageIndex, int pageSize)
        {
            var filter = ShopFloorShipRepository.Filter.Where(e => e.MallID == mallId);
            if (!string.IsNullOrEmpty(keyword))
            {
                filter = ShopFloorShipRepository.Filter.And(filter, ShopFloorShipRepository.Filter.Where(e => e.Crm_Floor_ID == keyword || e.Crm_Floor_Name == keyword || e.Mallcoo_Floor_ID == keyword || e.Mallcoo_Floor_Name == keyword));
            }
            return await shopFloorShipRepository.TupleList(filter, ShopFloorShipRepository.Sort.Ascending(x => x.ID), pageIndex, pageSize);
        }

        public static async Task EditFloorShip(ShopFloorShip request)
        {
            if (request.ID > 0)
            {
                // 编辑
                await shopFloorShipRepository.UpdateOneAsync(e => e.ID == request.ID, request);
            }
            else
            {
                await shopFloorShipRepository.InsertAsync(request);
            }
        }

        public static async Task DelRelationShip(long id,int ot)
        {
            if(ot == 2)
                await shopFloorShipRepository.DeleteOneAsync(e => e.ID == id);
            else
                await commercialTypeShipRepository.DeleteOneAsync(e => e.ID == id);
        }

        public static async Task EditCategoryShip(CommercialTypeShip request)
        {
            if(request.IsDefaultCommercialType)
            {
                // 设置其他业务为非默认
                await commercialTypeShipRepository.UpdateManyAsync(e => e.MallID == request.MallID, Builders<CommercialTypeShip>.Update.Set(e => e.IsDefaultCommercialType, false));
            }
            if (request.ID > 0)
            {
                // 编辑
                await commercialTypeShipRepository.UpdateOneAsync(e => e.ID == request.ID, request);
            }
            else
            {
                await commercialTypeShipRepository.InsertAsync(request);
            }
            // 查询是否存在默认业态
            var defaultComm = await commercialTypeShipRepository.GetAsync(e => e.MallID == request.MallID && e.IsDefaultCommercialType);
           
            await mallRelationShipRepository.UpdateOneAsync(e => e.MallID == request.MallID && !e.IsDel,
                Builders<MallRelationShip>.Update.Set(e => e.HasDeafultComm, defaultComm != null)
                    .Set(e => e.CommercialTypeID, int.Parse(defaultComm?.Mallcoo_First_Code ?? "0"))
                    .Set(e => e.SubCommercialTypeID, int.Parse(defaultComm?.Mallcoo_Second_Code ?? "0")));
        }
        #endregion

    }
}