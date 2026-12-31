using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.UnionPay;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.UnionPay
{
    public class UnionPayPayMemberInfoRepo : CustomBaseRepository_Mongo<UnionPayPayMemberInfo, long>
    {
        public async Task<UnionPayPayMemberInfo> GetAsync(string channelType, string mobile)
        {
            return await GetAsync(Filter.Where(o => o.ChannelType == channelType && o.UserMobile == mobile));
        }
    }
}
