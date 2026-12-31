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
    public class VoucherCodeRepo : RedeemBaseRepository_Mongo<VoucherCode, long>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public VoucherCodeRepo(GiftDataAccess dataAccess, MongoClientOptions options) : base(dataAccess, options)
        {

        }
        /// <summary>
        /// 根据code获取信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public async Task<VoucherCode> GetByCode(long mallID, string code)
        {
            var filter = Filter.Where(v => v.MallID == mallID && v.Code.ToLower() == code.ToLower());

            return await GetAsync(filter);
        }

        public async Task<VoucherCode> GetLastOne(long mallID)
        {
            var filter = Filter.Where(v => v.MallID == mallID);
            return await GetAsync(filter, sort: Sort.Descending(e => e.ID));
        }


        public async Task<List<VoucherCode>> GetVoucherCodeList(long mallID, long rCID, int? pageIndex = null, int? pageSize = null)
        {
            var filter = Filter.Where(v => v.MallID == mallID && v.RCID == rCID);
            if (pageIndex.HasValue && pageSize.HasValue)
            {
                return await GetListAsync(filter, sort: Sort.Descending(e => e.ID), limit: pageSize.Value, skip: ((pageIndex.Value - 1) * pageSize.Value));
            }
            return await GetListAsync(filter);
        }

        public async Task<long> VoucherCodeListCount(long mallID, long rCID)
        {
            var filter = Filter.Where(v => v.MallID == mallID && v.RCID == rCID);
            return await CountAsync(filter);
        }

        /// <summary>
        /// 根据code获取信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public async Task<VoucherCode> UpdateStatus(long mallID, string code, CodeStatus status)
        {
            var filter = Filter.Where(v => v.MallID == mallID && v.Code.ToLower() == code.ToLower());
            if (status == CodeStatus.Used)
            {
                filter = Filter.And(filter, Filter.Where(v => v.CodeStatus == CodeStatus.Normal));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(v => v.CodeStatus == CodeStatus.Used));
            }

            return await FindOneAndUpdateAsync(filter, Builders<VoucherCode>.Update.Set(s => s.CodeStatus, status));
        }

        /// <summary>
        /// 添加兑换码
        /// </summary>
        /// <param name="iD"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public async Task UpdateVCodeAsync(long iD, string code)
        {
            var filter = Filter.Where(v => v.ID == iD);
            await UpdateOneAsync(filter, Builders<VoucherCode>.Update.Set(s => s.Code, code));
        }
    }
}
