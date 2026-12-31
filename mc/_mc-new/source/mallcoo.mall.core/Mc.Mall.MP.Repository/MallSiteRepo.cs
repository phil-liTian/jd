using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;

namespace Mc.Mall.MP.Repository.Index
{
    public class MallSiteRepo : MallBase_OPLog_Repository_Mongo<MallSite, long>
    {
        #region 获取商场应用列表
        /// <summary>
        /// 获取商场应用列表
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<List<MallSite>, long>> GetList(long mallID,string name, int? status,int pageIndex, int pageSize = 10)
        {
            var filter = Filter.Empty;
            filter = Filter.And(filter, Filter.Eq(nameof(MallSite.MallID), mallID));
            if (!string.IsNullOrEmpty(name)) {
                filter = Filter.And(filter, Filter.Where(x => x.Name.Contains(name)));
            }
            if (status.HasValue) {
                filter = Filter.And(filter, Filter.Eq(nameof(Status), status));
            }
            //查询当前条件下数据的数量
            long count = await this.CountAsync(filter: filter);
            //跳过的数量
            int skip = (pageIndex - 1) * pageSize;
            var dataList = await this.GetListAsync(filter: filter, limit: pageSize, sort: Sort.Ascending(p => p.ID), skip: skip);
            return new Tuple<List<MallSite>, long>(dataList, count);
        }

        /// <summary>
        /// 工作台取应用列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<MallSite>> GetList(long mallID)
        {
            var filter = Filter.Empty;
            filter = Filter.And(filter, Filter.Eq(nameof(Status), Status.Normal));
            filter = Filter.And(filter, Filter.Eq(nameof(MallSite.MallID), mallID));
            var dataList = await this.GetListAsync(filter: filter, sort: Sort.Descending(p => p.Rank).Descending(p => p.UpdateTime));
            return dataList;
        }
        #endregion

        #region 新增
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns></returns>
        public async Task<bool> InsertMallSite(MallSite entity)
        {
            await InsertAsync(entity);
            if (entity.ID > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        #endregion

        #region 修改
        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns></returns>

        public async Task<bool> ModifyMallSite(MallSite entity)
        {
            var filter = Filter.Eq(nameof(MallSite.ID), entity.ID);

            var update = Update.Set(nameof(MallSite.Name), entity.Name)
                               .Set(nameof(MallSite.Url), entity.Url)
                               .Set(nameof(MallSite.Photo), entity.Photo)
                               .Set(nameof(MallSite.Rank), entity.Rank)
                               .Set(nameof(MallSite.UpdateTime), entity.UpdateTime)
                               .Set(nameof(MallSite.UpdatorID), entity.UpdatorID)
                               .Set(nameof(MallSite.Updator), entity.Updator);

            var updateEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return updateEn != null;

        }
        #endregion

        #region 删除
        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="id">唯一ID</param>
        /// <param name="updateId">修改人ID</param>
        /// <param name="updateName">修改人姓名</param>
        /// <returns></returns>

        public async Task<bool> UpdateStatus(long id, long updateId, string updateName)
        {
            var filter = Filter.Eq(nameof(MallSite.ID), id);
            var update = Update.Set(nameof(MallSite.Status), Status.Deleted).Set(nameof(MallSite.UpdatorID), updateId).Set(nameof(MallSite.Updator), updateName).Set(nameof(MallSite.UpdateTime), DateTime.Now);
            var updateEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            if (updateEn != null) return true; else return false;
        }

        #endregion

        /// <summary>
        /// 根据Name查询是否存在
        /// </summary>
        /// <param name="ID">ID</param>
        /// <param name="name">名称</param>
        /// <returns></returns>
        public async Task<bool> IsExistsName(string name,long mallID)
        {
            var isExistsName = false;
            var filter = Filter.Empty;
            if (!string.IsNullOrEmpty(name))
            {
                filter = Filter.And(filter, Filter.Eq(nameof(MallSite.Name), name));
            }
            filter = Filter.And(filter, Filter.Eq(nameof(Status), Status.Normal));
            filter = Filter.And(filter, Filter.Eq(nameof(MallSite.MallID), mallID));
            long count = await this.CountAsync(filter: filter);
            if (count > 0)
            {
                isExistsName = true;
            }
            return isExistsName;
        }
    }
}
