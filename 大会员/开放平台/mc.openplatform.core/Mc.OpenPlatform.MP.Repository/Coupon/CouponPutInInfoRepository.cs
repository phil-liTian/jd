using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Enum;
using Mc.OpenPlatform.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.OpenPlatform.MP.Repository.Coupon
{
    /// <summary>
    /// 券投放信息-异步仓储
    /// </summary>
    public class CouponPutInInfoRepositoryAsync : OpenPlatformBaseRepositoryAsync_Mongo<CouponPutInInfo, long>
    {
        #region 初始化

        /// <summary>
        /// 表名
        /// </summary>
        public const string TableName = nameof(CouponPutInInfo);

        /// <summary>
        /// 后台日志记录-异步仓储
        /// </summary>
        private MPOperatingLogRepositoryAsync mplogRepAsync
        {
            get { return RepositoryContainer.Resolve<MPOperatingLogRepositoryAsync>(); }
        }

        #endregion

        #region 新增券投放信息

        /// <summary>
        /// 新增券投放信息
        /// </summary>
        /// <param name="entity">券投放信息实体集合</param>
        /// <param name="OperatingID">操作人ID</param>
        /// <param name="OperatingName">操作人姓名</param>
        /// <returns></returns>
        public async Task Add(CouponPutInInfo entity, long OperatingID, string OperatingName)
        {
            await this.InsertAsync(entity);

            #region 新增日志

            await mplogRepAsync.Add(new MPOperatingLog()
            {
                ContentAfter = entity,
                MallID = entity.MallID,
                OperatingID = OperatingID,
                OperatingName = OperatingName,
                OperatingTime = DateTime.Now,
                TableName = TableName,
                Type = MPLogType.Add
            });

            #endregion
        }

        #endregion

        #region 获取投放信息集合

        /// <summary>
        /// 获取投放信息集合
        /// </summary>
        /// <param name="APPID">应用ID</param>
        /// <param name="State">状态</param>
        /// <returns></returns>
        public Task<List<CouponPutInInfo>> GetList(string APPID)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(CouponPutInInfo.AppID), APPID));
            return this.GetListAsync(filter);
        }

        #endregion

        #region 删除投放信息

        /// <summary>
        /// 删除投放信息
        /// </summary>
        /// <param name="PICMID">投放ID</param>
        /// <param name="OperatingID">操作人ID</param>
        /// <param name="OperatingName">操作人姓名</param>
        /// <returns></returns>
        public async Task Delete(long PICMID, long OperatingID, string OperatingName)
        {
            var filter = Filter.Eq(nameof(CouponPutInInfo.PICMID), PICMID);
            var update = Update.Set(nameof(CouponPutInInfo.State), Mc.Mall.Enum.Status.Deleted);
            var entity = await this.FindOneAndUpdateAsync(filter, update);

            #region 新增日志

            await mplogRepAsync.Add(new MPOperatingLog()
            {
                ContentAfter = entity,
                MallID = entity.MallID,
                OperatingID = OperatingID,
                OperatingName = OperatingName,
                OperatingTime = DateTime.Now,
                TableName = TableName,
                Type = MPLogType.Delete
            });

            #endregion
        }

        #endregion

        #region 更新投放ID和投放信息的状态

        /// <summary>
        /// 更新投放ID和投放信息的状态
        /// </summary>
        /// <param name="CouponPutInInfoID">主键ID</param>
        /// <param name="PICMID">投放ID</param>
        /// <returns></returns>
        public Task ModifyPICMID(long CouponPutInInfoID, long PICMID)
        {
            var filter = Filter.Eq(nameof(CouponPutInInfo.ID), CouponPutInInfoID);
            var update = Update
                .Set(nameof(CouponPutInInfo.PICMID), PICMID)
                .Set(nameof(CouponPutInInfo.State), Mc.Mall.Enum.Status.Normal);
            return this.FindOneAndUpdateAsync(filter, update);
        }
        #endregion

        /// <summary>
        /// 根据投放ID查询
        /// </summary>
        /// <param name="picmId">投放ID</param>
        /// <returns></returns>
        public Task<CouponPutInInfo> GetByPCIMIDAsync(long picmId)
        {
            return this.GetAsync(Filter.Eq(x => x.PICMID, picmId));
        }

        /// <summary>
        /// 判断新增投放是否已存在
        /// </summary>
        /// <returns></returns>
        public async Task<bool> AddCVRIDIsExists(string appId, List<long> addCVRIDs)
        {
            var filter = Filter.Where(x => x.AppID == appId && addCVRIDs.Contains(x.CVRID) && x.State == Mall.Enum.Status.Normal);

            var exist = await base.ExistsAsync(filter, readPreference:ReadPreference.Primary);

            return exist;
        }

        /// <summary>
        /// 按投放ID批量查询
        /// </summary>
        public Task<List<CouponPutInInfo>> GetByPICMIDList(List<long> picmIds)
        {
            if (picmIds == null || picmIds.Count == 0)
            {
                return Task.FromResult(new List<CouponPutInInfo>());
            }
            var filter = Filter.Where(x => picmIds.Contains(x.PICMID));
            return this.GetListAsync(filter);
        }

        /// <summary>
        /// 同一应用下批量软删除仍有效的投放关系，并记一条操作日志
        /// </summary>
        public async Task DeleteMany(List<CouponPutInInfo> entities, string appId, long operatingID, string operatingName)
        {
            var picmIds = entities.Select(x => x.PICMID).Distinct().ToList();
            var filter = Filter.Where(x => x.AppID == appId && picmIds.Contains(x.PICMID) && x.State == Mall.Enum.Status.Normal);
            var update = Update
                .Set(nameof(CouponPutInInfo.State), Mc.Mall.Enum.Status.Deleted)
                .Set(nameof(CouponPutInInfo.UpdateTime), DateTime.Now)
                .Set(nameof(CouponPutInInfo.OperatingID), operatingID)
                .Set(nameof(CouponPutInInfo.OperatingName), operatingName ?? "");
            await this.UpdateManyAsync(filter, update);
            await WriteBatchDeleteLog(entities.First().MallID, operatingID, operatingName, entities, new
            {
                Result = "Success",
                DeletedCount = entities.Count,
                AppID = appId,
                DeveloperInfoID = entities.First().DeveloperInfoID,
                PICMIDList = picmIds,
                CVRIDList = entities.Select(x => x.CVRID).ToList(),
                CouponRuleNoList = entities.Select(x => x.CouponRuleNo).ToList(),
                CouponNameList = entities.Select(x => x.CouponName).ToList()
            }, true, null);
        }

        /// <summary>
        /// 记录批量删除操作日志（成功或失败）
        /// </summary>
        public Task WriteBatchDeleteLog(long mallId, long operatingID, string operatingName, object before, object after, bool success, string error)
        {
            return mplogRepAsync.Add(new MPOperatingLog()
            {
                ContentBefore = before,
                ContentAfter = after,
                MallID = mallId,
                OperatingID = operatingID,
                OperatingName = operatingName,
                OperatingTime = DateTime.Now,
                TableName = TableName,
                Type = MPLogType.Delete,
                SysErrorMsg = success ? null : error
            });
        }
    }
}
