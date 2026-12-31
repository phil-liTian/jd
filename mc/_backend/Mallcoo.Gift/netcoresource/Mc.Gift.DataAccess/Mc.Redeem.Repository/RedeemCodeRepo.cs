using MallCoo.Framework.MongoDB;
using Mc.Gift.BaseRepository;
using Mc.Gift.BaseRepository.Mongo;
using Mc.Redeem.Entity;
using Mc.Redeem.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Redeem.MP.Repository
{
    public class RedeemCodeRepo : RedeemBaseRepository_Mongo<RedeemCode, long>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public RedeemCodeRepo(GiftDataAccess dataAccess, MongoClientOptions options) : base(dataAccess, options)
        {

        }
        /// <summary>
        /// 查询列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="title"></param>
        /// <param name="provider"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<RedeemCode>> GetList(long mallID, string title, string provider, ExportCodeStatus? ExportCodeStatus, int pageIndex, int pageSize)
        {
            var filter = Filter.Where(e => e.MallID == mallID);
            if (!string.IsNullOrEmpty(title))
            {
                filter = Filter.And(filter, Filter.Where(e => e.Title.Contains(title.Trim())));
            }
            if (!string.IsNullOrEmpty(provider))
            {
                filter = Filter.And(filter, Filter.Where(e => e.Provider.Contains(provider.Trim())));
            }
            if(ExportCodeStatus.HasValue)
            {
                if(ExportCodeStatus.Value == Enum.ExportCodeStatus.Exported)
                {
                    filter = Filter.And(filter, Filter.Where(e => e.ExportCodeStatus == Enum.ExportCodeStatus.Exported));
                }
                else
                {
                    filter = Filter.And(filter, Filter.Where(e => e.ExportCodeStatus != Enum.ExportCodeStatus.Exported));
                }
            }
            var sort = Sort.Descending(e => e.UpdateTime);

            return await GetListAsync(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
        }

        /// <summary>
        /// 查询数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="title"></param>
        /// <param name="provider"></param>
        /// <returns></returns>
        public async Task<long> GetListCount(long mallID, string title, string provider, ExportCodeStatus? ExportCodeStatus)
        {
            var filter = Filter.Where(e => e.MallID == mallID);
            if (!string.IsNullOrEmpty(title))
            {
                filter = Filter.And(filter, Filter.Where(e => e.Title.Contains(title.Trim())));
            }
            if (!string.IsNullOrEmpty(provider))
            {
                filter = Filter.And(filter, Filter.Where(e => e.Provider.Contains(provider.Trim())));
            }
            if (ExportCodeStatus.HasValue)
            {
                if (ExportCodeStatus.Value == Enum.ExportCodeStatus.Exported)
                {
                    filter = Filter.And(filter, Filter.Where(e => e.ExportCodeStatus == Enum.ExportCodeStatus.Exported));
                }
                else
                {
                    filter = Filter.And(filter, Filter.Where(e => e.ExportCodeStatus != Enum.ExportCodeStatus.Exported));
                }
            }

            return await CountAsync(filter);
        }

        /// <summary>
        /// 更新兑换码导出状态
        /// </summary>
        /// <param name="iD"></param>
        /// <param name="IsExportCode"></param>
        /// <returns></returns>
        public async Task UpdateRedeemCodeExportStatus(long iD, ExportCodeStatus exportCodeStatus)
        {
            var filter = Filter.Where(e => e.ID == iD);
            var update = Builders<RedeemCode>.Update.Set(e=>e.ExportCodeStatus, exportCodeStatus);
            await UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task UpdateRedeemCode(RedeemCode model)
        {
            await UpdateOneAsync(Filter.Where(e=>e.ID == model.ID),model);
        }

        /// <summary>
        /// 更新库存
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<RedeemCode> UpdateCount(long mallID, long id)
        {
            var filter = Filter.Where(e => e.MallID == mallID && e.ID == id);
            return await FindOneAndUpdateAsync(filter, Builders<RedeemCode>.Update.Inc(s => s.Count, -1));
        }
        /// 查详情
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public async Task<RedeemCode> GetRedeemCodeDetail(long ID)
        {
            return await GetAsync(ID);
        }
    }
}
