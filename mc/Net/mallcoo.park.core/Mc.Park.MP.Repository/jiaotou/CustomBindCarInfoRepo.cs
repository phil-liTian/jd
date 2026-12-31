using Mallcoo.BzLog.AOP;
using Mallcoo.BzLog.Enum;
using Mc.Park.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    public class CustomBindCarInfoRepo : BaseRepository.Mongo.ParkBaseRepository_Mongo<Mc.Park.Entity.CustomBindCarInfo, string>
    {
        public async Task<List<CustomBindCarInfo>> GetBindCarInfo(long mallId, string plateNo, string mobile, string cardNo, int pageIndex = 1, int pageSize = 10, bool? isDel = null)
        {
            var filter = GetFilter(mallId, plateNo, mobile, cardNo, isDel: isDel);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        public async Task<long> GetCount(long mallId, string plateNo, string mobile, string cardNo, int pageIndex = 1, int pageSize = 10, bool? isDel = null)
        {
            var filter = GetFilter(mallId, plateNo, mobile, cardNo, isDel: isDel);
            long count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="status"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public FilterDefinition<CustomBindCarInfo> GetFilter(long mallId, string plateNo, string mobile, string cardNo, int status = 1, bool? isDel = null)
        {
            List<FilterDefinition<CustomBindCarInfo>> filterList = new List<FilterDefinition<CustomBindCarInfo>>();

            filterList.Add(Filter.Where(x => x.MallID == mallId));
            filterList.Add(Filter.Where(x => x.Status == status));
            if (isDel.HasValue)
            {
                filterList.Add(Filter.Where(x => x.IsDel == isDel.Value));
            }

            if (!string.IsNullOrEmpty(plateNo))
            {
                filterList.Add(Filter.Where(x => x.PlateNo == plateNo));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filterList.Add(Filter.Where(x => x.Mobile == mobile));
            }
            if (!string.IsNullOrEmpty(cardNo))
            {
                filterList.Add(Filter.Where(x => x.CardNo == cardNo));
            }


            var filter = Filter.And(filterList);
            return filter;
        }

        [BzLogAdviceAsync(BzType = 11, ConnName = "MongoDB_SP_Mall", DBName = "SP_Park", EntityName = "Mc.Park.Entity.CustomBindCarInfo", IDFieldName = "_id", IDFieldType = IDFieldType.ObjectId)]
        public async Task UpdateAsync(string id, Mc.Park.Entity.CustomBindCarInfo entity, MongoDB.Bson.BsonDocument entityold, bool isUpset = false)
        {
            await this.UpdateOneAsync(x => x.ID == id, entity);
        }


        public async Task<List<CustomBindCarInfo>> GetMPBindCarInfo(long mallId, string plateNo, string mobile, string cardNo, int pageIndex = 1, int pageSize = 10, bool isDel = false)
        {
            var filter = GetMPFilter(mallId, plateNo, mobile, cardNo, isDel: isDel);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        public async Task<long> GetMPCount(long mallId, string plateNo, string mobile, string cardNo, int pageIndex = 1, int pageSize = 10, bool isDel = false)
        {
            var filter = GetMPFilter(mallId, plateNo, mobile, cardNo, isDel: isDel);
            long count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="status"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public FilterDefinition<CustomBindCarInfo> GetMPFilter(long mallId, string plateNo, string mobile, string cardNo, int status = 1, bool isDel = false)
        {
            List<FilterDefinition<CustomBindCarInfo>> filterList = new List<FilterDefinition<CustomBindCarInfo>>();

            filterList.Add(Filter.Where(x => x.MallID == mallId));
            filterList.Add(Filter.Where(x => x.Status == status));
            //filterList.Add(Filter.Where(x => x.IsDel == isDel));
            // 只查后台绑定
            filterList.Add(Filter.Where(x => x.BindType == 1));

            if (!string.IsNullOrEmpty(plateNo))
            {
                filterList.Add(Filter.Where(x => x.PlateNo == plateNo));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filterList.Add(Filter.Where(x => x.Mobile == mobile));
            }
            if (!string.IsNullOrEmpty(cardNo))
            {
                filterList.Add(Filter.Where(x => x.CardNo == cardNo));
            }


            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
