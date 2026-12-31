using MallCoo.Framework.MongoDB;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.BaseRepository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MP.Repository.MPHui
{
    /// <summary>
    /// 报名字段
    /// </summary>
    public class PromotionSignFieldRepo: MallSPBaseRepository_Mongo<PromotionSignField, long>
    {
        /// <summary>
        /// 获取所有预定义字段
        /// </summary>
        /// <returns></returns>
        public async Task<List<PromotionSignField>> GetAllPreset()
        {
            return await base.GetListAsync(x => x.FieldSource == 1 && x.Status == Status.Normal, sortExp: x => x.ID, sortType: SortType.Ascending);
        }
        /// <summary>
        /// 获取字段
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<PromotionSignField>> GetList(long mallID)
        {
            return await base.GetListAsync(x => x.MallID == mallID && x.Status == Status.Normal, null, x => x.Rank, SortType.Descending);
        }
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<List<PromotionSignField>, long>> GetListAsync(long? mallID, string desc, Status? status, int? fieldSource, string sf = "Rank", string sd = "desc", int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallID, desc, status, fieldSource);

            SortDefinition<PromotionSignField> sort = null;
            switch (sf)
            {
                case "_id":
                    sort = sd == "desc" ? Sort.Descending(t => t.ID) : Sort.Ascending(t => t.ID);
                    break;
                case "Rank":
                    sort = sd == "desc" ? Sort.Descending(t => t.Rank) : Sort.Ascending(t => t.Rank);
                    break;
                default:
                    sort = Sort.Descending(t => t.Rank).Descending(t => t.CreateTime);
                    break;
            }
            long count = await base.CountAsync(filter);
            var list = await base.GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);

            return new Tuple<List<PromotionSignField>, long>(list, count);
        }

        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="tuanCount"></param>
        /// <returns></returns>
        public async Task<bool> ChangeStatusAsync(long id, Mall.Enum.Status status)
        {
            var filter = Filter.Eq(nameof(PromotionSignField.ID), id);
            var update = Update.Set(nameof(PromotionSignField.Status), status);

            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

        /// <summary>
        /// 条件组合
        /// </summary>
        /// <returns></returns>
        private FilterDefinition<PromotionSignField> GetFilter(long? mallID, string desc, Status? status, int? fieldSource)
        {
            List<FilterDefinition<PromotionSignField>> filter = new List<FilterDefinition<PromotionSignField>> { Filter.Where(x => x.Status != Status.Deleted) };
            if (mallID.HasValue)
            {
                filter.Add(Filter.Where(x => x.MallID == mallID.Value));
            }
            else
            {
                filter.Add(Filter.Where(x => x.MallID == null));
            }
            if (!string.IsNullOrEmpty(desc))
            {
                filter.Add(Filter.Where(x => x.Desc.Contains(desc)));
            }
            if (status.HasValue)
            {
                filter.Add(Filter.Where(x => x.Status == status.Value));
            }
            if (fieldSource.HasValue)
            {
                filter.Add(Filter.Where(x => x.FieldSource == fieldSource.Value));
            }

            return Filter.And(filter);
        }
        /// <summary>
        /// 验证是否存在
        /// </summary>
        /// <returns></returns>
        public async Task<bool> CheckExists(long? mallID, string name, long? fid = 0)
        {
            bool res = false;
            if (fid.HasValue && fid.Value > 0)
            {
                res = await base.ExistsAsync(x => x.ID != fid.Value && x.FieldSource == 2 && x.MallID == mallID && x.Desc == name && x.Status == Mc.Mall.Enum.Status.Normal);
            }
            else
            {
                res = await base.ExistsAsync(x => x.FieldSource == 2 && x.MallID == mallID && x.Desc == name && x.Status == Mc.Mall.Enum.Status.Normal);
            }

            return res;
        }
        /// <summary>
        /// 获取字段
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<PromotionSignField>> GetList(List<long> ids)
        {
            return await base.GetListAsync(x => ids.Contains(x.ID) && x.Status == Status.Normal, null, x => x.Rank, SortType.Descending);
        }
    }
}
