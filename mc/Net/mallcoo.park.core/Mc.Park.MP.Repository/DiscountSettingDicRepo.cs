using Mc.Park.BaseRepository.Mongo;
using Mc.Park.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    public class DiscountSettingDicRepo : DiscountBaseRepository_Mongo<DiscountSettingDic, long>
    {
        public async Task<List<DiscountSettingDic>> GetAllList(int busiTyoe)
        {
            var filter = GetFilter("", busiTyoe);
            var list = await GetListAsync(filter);
            return list;
        }

        /// <summary>
        ///  根据层级优惠名称获取Dict
        /// </summary>
        /// <param name="discoutnName"></param>
        /// <returns></returns>
        public async Task<List<DiscountSettingDic>> GetList(string discoutnName)
        {
            var filter = GetFilter(discoutnName);
            var list = await GetListAsync(filter);
            return list;
        }

        public FilterDefinition<DiscountSettingDic> GetFilter(string discoutnName, int busiType = 0)
        {
            List<FilterDefinition<DiscountSettingDic>> filterList = new List<FilterDefinition<DiscountSettingDic>>();

            if (!string.IsNullOrEmpty(discoutnName))
            {
                filterList.Add(Filter.Where(x => x.DiscountName == discoutnName));
            }
            filterList.Add(Filter.Where(x => x.BusiType == busiType));
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
