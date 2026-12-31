using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Entity.ThirdParty;
using Mc.OpenPlatform.Enum;
using Mc.OpenPlatform.Repository.Mongo;
using Mc.OpenPlatform.Service.Repository.Basic;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.Repository.Custom
{
    public class CouponPutInInfoRepositoryAsync: OpenPlatformBaseRepositoryAsync_Mongo<CouponPutInInfo, long>
    {        /// 后台日志记录-异步仓储
             /// </summary>
        private MPOperatingLogRepositoryAsync mplogRepAsync
        {
            get { return RepositoryContainer.Resolve<MPOperatingLogRepositoryAsync>(); }
        }
        /// <summary>
        /// 表名
        /// </summary>
        public const string TableName = nameof(CouponPutInInfo);
        public async Task<List<CouponPutInInfo>> GetByCVRIDs(string appId, List<long> addCVRIDs)
        {
            var filter = Filter.Where(x => x.AppID == appId && addCVRIDs.Contains(x.CVRID) && x.State == Mall.Enum.Status.Normal);

            var list = await base.GetListAsync(filter, readPreference: ReadPreference.Primary);

            return list;
        }
        public Task<CouponPutInInfo> GetByPCIMIDAsync(long picmId)
        {
            return this.GetAsync(Filter.Eq(x => x.PICMID, picmId));
        }
        public async Task<List<CouponPutInInfo>> GetByIdsAsync(List<long> ids)
        {
            if (ids.Count == 0)
            {
                return new List<CouponPutInInfo>();
            }
            return await this.GetListAsync(Filter.In(x => x.ID, ids));
        }
        public Task ModifyPICMID(long CouponPutInInfoID, long PICMID)
        {
            var filter = Filter.Eq(nameof(CouponPutInInfo.ID), CouponPutInInfoID);
            var update = Update
                .Set(nameof(CouponPutInInfo.PICMID), PICMID)
                .Set(nameof(CouponPutInInfo.State), Mc.Mall.Enum.Status.Normal)
                .Set(nameof(CouponPutInInfo.UpdateTime), DateTime.Now);
            return this.FindOneAndUpdateAsync(filter, update);
        }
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
    }
}
