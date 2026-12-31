using Mc.Park.BaseRepository.Mongo;
using Mc.Park.Entity.QualificationDiscount;
using Mc.Park.Enum.QualificationDiscount;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository.QualificationDiscount
{
    /// <summary>
    /// 
    /// </summary>
    public class QDSettingDicRepo : DiscountCoreBaseRepository_Mongo<QDSettingDic, long>
    {
        public async Task<List<QDSettingDic>> GetAllList(BusiType busiTyoe)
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
        public async Task<List<QDSettingDic>> GetList(string discoutnName)
        {
            var filter = GetFilter(discoutnName);
            var list = await GetListAsync(filter);
            return list;
        }

        public FilterDefinition<QDSettingDic> GetFilter(string discoutnName, BusiType? busiType = null)
        {
            List<FilterDefinition<QDSettingDic>> filterList = new List<FilterDefinition<QDSettingDic>>();

            if (!string.IsNullOrEmpty(discoutnName))
            {
                filterList.Add(Filter.Where(x => x.DiscountName == discoutnName));
            }
            if (busiType.HasValue)
            {
                filterList.Add(Filter.Where(x => x.BusiType == busiType.Value));
            }
            
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
