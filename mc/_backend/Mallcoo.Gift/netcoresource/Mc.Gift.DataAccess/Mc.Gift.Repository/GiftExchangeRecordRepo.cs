using MallCoo.Framework.MongoDB;
using Mc.Gift.BaseRepository;
using Mc.Gift.BaseRepository.Mongo;
using Mc.Gift.Entity;
using Mc.Gift.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Repository
{
    public class GiftExchangeRecordRepo : GiftBaseRepository_Mongo<GiftExchangeRecord, long>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public GiftExchangeRecordRepo(GiftDataAccess dataAccess, MongoClientOptions options) : base(dataAccess, options)
        {

        }
        /// <summary>
        /// 添加礼品兑换日志
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task Add(GiftExchangeRecord model)
        {
            await InsertAsync(model);
        }


        /// <summary>
        /// 添加礼品兑换日志
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<GiftExchangeRecord> GetModel(long id)
        {
            return await GetAsync(id);
        }

        /// <summary>
        /// 更新礼品兑换日志
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task UpdateRecord(GiftExchangeRecord model)
        {
            await UpdateOneAsync(Filter.Where(e=>e.ID == model.ID),model);
        }

        /// <summary>
        /// 获取礼品兑换日志
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="gid"></param>
        /// <returns></returns>
        public async Task<List<GiftExchangeRecord>> GetList(long mallID, long uid, long gid)
        {
            var filter = Filter.Where(c => c.MallID == mallID && c.UID == uid && c.GiftID == gid && c.Status == Enum.OrderRecordStatus.ExchangeSuccess);
            return await GetListAsync(filter);
        }

        /// <summary>
        /// 获取礼品兑换日志
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="gid"></param>
        /// <returns></returns>
        public async Task<long> GetListCount(long mallID, long uid, long gid, DateTime? startTime = null, DateTime? endTime = null)
        {
            var filter = Filter.Where(c => c.MallID == mallID && c.UID == uid && c.GiftID == gid && c.Status == Enum.OrderRecordStatus.ExchangeSuccess);
            if(startTime.HasValue && endTime.HasValue)
            {
                filter = Filter.And(filter,Filter.Where(e=>e.CreateTime>= startTime && e.CreateTime < endTime));
            }
            return await CountAsync(filter);
        }

        public async Task<List<GiftExchangeRecord>> GetList(long mallID, long? GID, string keyWord, DateTime? startTime, DateTime? endTime, Enum.OrderRecordStatus? status, GiftType? giftType, string sortBy, string sortDirection, int pageIndex = 1, int pageSize = 10,long? uid = null)
        {
            var filter = Filter.Where(c => c.MallID == mallID);
            if(GID.HasValue && GID.Value>0)
            {
                filter = Filter.And(filter, Filter.Where(c => c.GiftID == GID.Value));
            }
            if (!string.IsNullOrEmpty(keyWord))
            {
                filter = Filter.And(filter, Filter.Where(c => c.OrderNo.Contains(keyWord) || c.CardNo.Contains(keyWord) || c.Mobile.Contains(keyWord) || c.GiftName.Contains(keyWord) || c.UserName.Contains(keyWord)));
            }
            if (status.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(c => c.Status == status.Value));
            }
            if (startTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(c => c.CreateTime >= startTime.Value));
            }
            if (endTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(c => c.CreateTime <= endTime.Value.Date.AddDays(1)));
            }

            if(giftType.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(c => c.GiftType == giftType.Value));
            }
            if(uid.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(c => c.UID == uid.Value));
            }
            var orderBy = Sort.Descending(c => c.CreateTime);
            if (!string.IsNullOrEmpty(sortBy))
            {

            }
            if (!string.IsNullOrEmpty(sortDirection))
            {

            }
            return await GetListAsync(filter, sort: orderBy, limit: pageSize, skip: (pageSize * (pageIndex - 1)));
        }

        public  Tuple<string,string> ExportUtil(long mallID, long? gID, DateTime? startTime, DateTime? endTime, string keyword, Enum.OrderRecordStatus? status)
        {
            // 序列化方式
            var serializerRegistry = BsonSerializer.SerializerRegistry;
            var documentSerializer = serializerRegistry.GetSerializer<GiftExchangeRecord>();

            // 拼接查询条件
            #region 拼接查询条件
            var filter = Filter.Where(c => c.MallID == mallID);
            if (gID.HasValue && gID.Value > 0)
            {
                filter = Filter.And(filter, Filter.Where(c => c.GiftID == gID.Value));
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                filter = Filter.And(filter, Filter.Where(c => c.OrderNo.Contains(keyword) || c.CardNo.Contains(keyword) || c.Mobile.Contains(keyword) || c.GiftName.Contains(keyword) || c.UserName.Contains(keyword)));
            }
            if (status.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(c => c.Status == status.Value));
            }
            if (startTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(c => c.CreateTime >= startTime.Value));
            }
            if (endTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(c => c.CreateTime <= endTime.Value.Date.AddDays(1)));
            }
            #endregion

            return new Tuple<string, string>(filter.Render(documentSerializer, serializerRegistry).ToJson(), Sort.Descending(x => x.ID).Render(documentSerializer, serializerRegistry).ToJson());
        }

        public async Task<long> GetListCount(long mallID, long? GID, string keyWord, DateTime? startTime, DateTime? endTime, Enum.OrderRecordStatus? status,GiftType? giftType,long? uid = null)
        {
            var filter = Filter.Where(c => c.MallID == mallID);
            if (GID.HasValue && GID.Value > 0)
            {
                filter = Filter.And(filter, Filter.Where(c => c.GiftID == GID.Value));
            }
            if (!string.IsNullOrEmpty(keyWord))
            {
                filter = Filter.And(filter, Filter.Where(c => c.OrderNo.Contains(keyWord) || c.CardNo.Contains(keyWord) || c.Mobile.Contains(keyWord) || c.GiftName.Contains(keyWord) || c.UserName.Contains(keyWord)));
            }
            if (status.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(c => c.Status == status.Value));
            }
            if (startTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(c => c.CreateTime >= startTime.Value));
            }
            if (endTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(c => c.CreateTime <= endTime.Value.Date.AddDays(1)));
            }
            if (giftType.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(c => c.GiftType == giftType.Value));
            }
            if (uid.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(c => c.UID == uid.Value));
            }
            return await CountAsync(filter);
        }

        /// <summary>
        /// 获取兑换记录(分页)
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="status"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<List<GiftExchangeRecord>> GetRecordList(long mallID,  Enum.OrderRecordStatus? status, int pageIndex = 1, int pageSize = 10, long? uid = null)
        {
            var filter = Filter.Where(c => c.MallID == mallID);
            if (status.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(c => c.Status == status.Value));
            }
            if (uid.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(c => c.UID == uid.Value));
            }
            var orderBy = Sort.Descending(c => c.CreateTime);
            return await GetListAsync(filter, sort: orderBy, limit: pageSize, skip: (pageSize * (pageIndex - 1)));
        }

        public async Task<long> GetRecordListCount(long mallID, long? uid = null)
        {
            var filter = Filter.Where(c => c.MallID == mallID);
            if (uid.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(c => c.UID == uid.Value));
            }
            return await CountAsync(filter);
        }
    }
}
