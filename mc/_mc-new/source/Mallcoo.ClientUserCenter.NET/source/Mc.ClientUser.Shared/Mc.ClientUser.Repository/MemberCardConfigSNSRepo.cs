using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class MemberCardConfigSNSRepo : ClientUserBaseRepository_Mongo<MemberCardConfigSNS, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="memberCardConfigID"></param>
        /// <param name="snsType"></param>
        /// <returns></returns>
        public async Task<List<MemberCardConfigSNS>> GetList(long? mallID, long? memberCardConfigID,SNSType? snsType)
        {
            List<FilterDefinition<MemberCardConfigSNS>> filterList = new List<FilterDefinition<MemberCardConfigSNS>>();

            if (mallID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallID.Value));
            }
            if (memberCardConfigID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MemberCardConfigID, memberCardConfigID.Value));
            }
            if (snsType.HasValue && snsType.Value != 0)
            {
                filterList.Add(Filter.Eq(x => x.SNSType, snsType.Value));
            }
            
            var filter = Filter.And(filterList);

            var list = await GetListAsync(filter, null, Sort.Ascending(x => x.CreateTime));

            var rlis = list.ToList();
            return rlis;
        }
    }
}
