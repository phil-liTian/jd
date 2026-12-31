using MallCoo.Framework.MongoDB;
using Mc.Gift.BaseRepository;
using Mc.Gift.BaseRepository.Mongo;
using Mc.Redeem.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Redeem.MP.Repository
{
    public class RedeemRecordRepo : RedeemBaseRepository_Mongo<RedeemRecord, long>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public RedeemRecordRepo(GiftDataAccess dataAccess, MongoClientOptions options) : base(dataAccess, options)
        {

        }
        public async Task Add(RedeemRecord model)
        {
            await InsertAsync(model);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task UpdateRecord(RedeemRecord model)
        {
            await UpdateOneAsync(Filter.Where(e=>e.ID == model.ID),model);
        }

        public async Task<List<RedeemRecord>> GetList(long mallID, long? iD, string nickName, string mobile, DateTime? startTime, DateTime? endTime, int pageIndex, int pageSize)
        {
            var filter = Filter.Where(e=>e.MallID == mallID);
            if(iD.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.RCID == iD.Value));
            }
            if (!string.IsNullOrEmpty(nickName))
            {
                filter = Filter.And(filter, Filter.Where(e => e.NickName.Contains(nickName)));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filter = Filter.And(filter, Filter.Where(e => e.Mobile == mobile));
            }
            if (startTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.CreateTime >= startTime.Value));
            }
            if (endTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.CreateTime <= endTime.Value));
            }
            if (pageIndex==0) {//pageIndex=0表示全部
                return await GetListAsync(filter, sort: Sort.Descending(e => e.CreateTime));
            }
            return await GetListAsync(filter,sort:Sort.Descending(e=>e.CreateTime),limit:pageSize,skip:(pageSize*(pageIndex-1)));
        }

        public async Task<long> GetListCount(long mallID, long? iD, string nickName, string mobile, DateTime? startTime, DateTime? endTime)
        {
            var filter = Filter.Where(e => e.MallID == mallID);
            if (iD.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.RCID == iD.Value));
            }
            if (!string.IsNullOrEmpty(nickName))
            {
                filter = Filter.And(filter, Filter.Where(e => e.NickName.Contains(nickName)));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filter = Filter.And(filter, Filter.Where(e => e.Mobile == mobile));
            }
            if (startTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.CreateTime >= startTime.Value));
            }
            if (endTime.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.CreateTime <= endTime.Value));
            }

            return await CountAsync(filter);
        }
        /// <summary>
        /// c端使用//获取列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<RedeemRecord>> GetRecords(long mallID,string openid,long uid, int pageIndex, int pageSize) {
            var filter = Filter.Where(e => e.MallID == mallID);
            if (uid > 0)//登录用户
            {
                var subFilter = Filter.Where(e => e.UID == uid);
                if (!string.IsNullOrEmpty(openid))
                {
                    subFilter = Filter.Or(subFilter, Filter.Where(e => e.UID <= 0 && e.OpenId == openid));
                }
                filter = Filter.And(filter, subFilter);
            }
            else 
            {
                if (!string.IsNullOrEmpty(openid))
                {
                    filter = Filter.And(filter, Filter.Where(e => e.UID <= 0 && e.OpenId == openid));
                }
            }
            return await GetListAsync(filter, sort: Sort.Descending(e => e.CreateTime), limit: pageSize, skip: (pageSize * (pageIndex - 1)));
        }
    }
}
