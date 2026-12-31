using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository
{
    public class BodyDataRepo : CustomBaseRepository_Mongo<BodyData, string>
    {
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> Add(BodyData entity)
        {
            await base.InsertAsync(entity);
            return !string.IsNullOrEmpty(entity.ID);
        }

        public async Task<List<BodyData>> GetList(long mallID, string cardNo, int pageSize = 2)
        {
            var list = await base.GetListAsync(x => x.MallID == mallID && x.CardNo == cardNo, null, x => x.CreateTime, MongoDB.Repository.SortType.Descending, pageSize);
            return list;
        }

        /// <summary>
        /// 最后一次体测数据
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<BodyData> GetLastData(long uid)
        {
            return await base.GetAsync(Filter.Where(x => x.UID == uid), sort: Sort.Descending(e => e.CreateTime));
        }

        /// <summary>
        /// 最后两次体测数据
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<List<BodyData>> GetLastTwoDatas(long uid)
        {
            return await base.GetListAsync(Filter.Where(x => x.UID == uid), sort: Sort.Descending(e => e.CreateTime), limit: 2);
        }
    }
}
