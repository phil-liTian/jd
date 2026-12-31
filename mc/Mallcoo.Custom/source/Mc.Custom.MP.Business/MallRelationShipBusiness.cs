using Mc.Custom.Entity;
using Mc.Custom.Entity.LD;
using Mc.Custom.MP.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    /// <summary>
    /// 商户关系
    /// </summary>
    public  class MallRelationShipBusiness : BaseBusiness
    {
        private MallRelationShipRepository mallRelationShipRepository = MongoDB.Repository.RepositoryContainer.Resolve<MallRelationShipRepository>();

        private static SyncRecordRepository syncRecordRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<SyncRecordRepository>(); }
        }

        /// <summary>
        /// 根据mallid获取商户关系
        /// </summary>
        /// <returns></returns>
        public async Task<MallRelationShip> GetMallRelationShipByMallID(long mallid) 
        {
            return await mallRelationShipRepository.GetAsync(x=>x.MallID==mallid&&x.IsDel==false);
        }
        /// <summary>
        /// 根据id获取商户关系
        /// </summary>
        /// <returns></returns>
        public async Task<MallRelationShip> GetMallRelationShipByID(long id)
        {
            return await mallRelationShipRepository.GetAsync(x => x.ID == id && x.IsDel == false);
        }
        /// <summary>
        ///更新
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> UpdateMallRelationShip(MallRelationShip entity) 
        {
            var oldEntity = await mallRelationShipRepository.GetAsync(x => x.ID== entity.ID&&x.MallID== entity.MallID&&x.IsDel==false);
            if (oldEntity==null) 
            {
                return new Tuple<bool, string>(false, "未查询到商户映射配置");
            }
            oldEntity = DefaultVal<MallRelationShip>(oldEntity);
            #region 赋值
            oldEntity.OfflineMallID = entity.OfflineMallID;
            oldEntity.HasDeafultComm = entity.HasDeafultComm;
            oldEntity.CommercialTypeID = entity.CommercialTypeID;
            oldEntity.ThirdMallCategoryID = entity.ThirdMallCategoryID;
            oldEntity.SubCommercialTypeID = entity.SubCommercialTypeID;
            oldEntity.Month = entity.Month;
            oldEntity.MallScope = entity.MallScope;
            oldEntity.CrmMallID = entity.CrmMallID;
            oldEntity.BlockRelationShips = entity.BlockRelationShips;
            oldEntity.IsOpenCommercialTypeAutoSync = entity.IsOpenCommercialTypeAutoSync;
            oldEntity.UseDevShopID = entity.UseDevShopID;
            oldEntity.DevelopID = entity.DevelopID;
            #endregion
            await mallRelationShipRepository.UpdateMallRelationShipAsync(oldEntity.ID,oldEntity);
            return new Tuple<bool, string>(true, "");
        }
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> InsertMallRelationShip(MallRelationShip entity)
        {
            entity = DefaultVal<MallRelationShip>(entity);
            var oldEntity = await mallRelationShipRepository.GetAsync(x=>x.MallID == entity.MallID && x.IsDel == false);
            if (oldEntity!=null) 
            {
                return new Tuple<bool, string>(false, "该商场的配置已经存在");
            }
            await mallRelationShipRepository.InsertAsync(entity);
            return new Tuple<bool, string>(true, "");
        }
        /// <summary>
        /// 获取配置列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyWorld"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public async Task<Tuple<List<MallRelationShip>, long>> GetList(long? mallID, string crmMallID, int pageSize = 10, int pageIndex = 1)
        {
            var filter = Builders<MallRelationShip>.Filter.Where(x=>x.IsDel==false);
            if (mallID>0) {
                filter = Builders<MallRelationShip>.Filter.And(filter, Builders<MallRelationShip>.Filter.Where(x => x.MallID == mallID));
            }
            if (!string.IsNullOrEmpty(crmMallID)) {
                filter = Builders<MallRelationShip>.Filter.And(filter, Builders<MallRelationShip>.Filter.Where(x => x.CrmMallID .Contains( crmMallID)));
            }
            var sort = Builders<MallRelationShip>.Sort.Descending(x => x.UpdateTime);
            var result =await mallRelationShipRepository.TupleList(filter, sort, pageIndex, pageSize);
            return result;
        }
        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Tuple<bool,string>> RmoveConfig(long id) 
        {
            var entity = await mallRelationShipRepository.GetAsync(x => x.ID == id && x.IsDel == false);
            if (entity==null) {
                return new Tuple<bool, string>(false, "该配置不存在");
            }
            await mallRelationShipRepository.RmoveConfig(id, Builders<MallRelationShip>.Update.Set(x => x.IsDel, true).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Updator, CurrentUser.UserName).Set(x => x.UpdatorID, CurrentUser.UserId));
            return new Tuple<bool, string>(true, "操作成功");

        }
        #region  重新格式化同步时间，根据配置首次同步时间，重新计算
        public  async Task ReSyncData(long mallid, int month = 6)
        {
            // 从六个月前重新同步
            var ls = DateTime.Now.AddMonths(-month);
            await syncRecordRepository.UpdateManyAsync(e => e.MallID == mallid, Builders<SyncRecord>.Update.Set(e => e.LastSyncTime, ls));
        }
        #endregion
    }
}
