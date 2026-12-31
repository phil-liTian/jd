using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.AppStore.BaseRepository.Mongo;
using Mc.AppStore.Entity.Developer;
using MongoDB.Repository;

namespace Mc.AppStore.MP.Repository
{
    public class DeveloperInfoRepository : AppStoreBaseRepository_Mongo<DeveloperInfo, long>
    {
        /// <summary>
        /// 构造方法
        /// </summary>
        /// <param name="dbName"></param>
        public DeveloperInfoRepository(string dbName = "OpenPlatform") : base(dbName)
        {
            
        }

        /// <summary>
        /// 查询开发者
        /// </summary>
        /// <param name="keyWord"></param>
        /// <returns></returns>
        public async Task<List<DeveloperInfo>> QueryDeveloperInfos(string keyWord)
        {
            var filter = Filter.Where(e=>e.State ==1);
            if (!string.IsNullOrEmpty(keyWord))
            {
                filter = Filter.And(filter, Filter.Where(e => e.Name.Contains(keyWord.Trim())));
            }
            return await base.GetListAsync(filter,sort:Sort.Descending(e=>e.ID),limit:10);
        }
    }
}
