using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Entity.PayChannels;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IPayGroupRepository:IMongoRepository<PayChannelGroup,int>
    {
        Task<List<PayChannelGroup>> GetByMallId(long mallId, int appid);

        /// <summary>
        /// 根据gidss获取支付渠道组
        /// </summary>
        /// <param name="gids"></param>
        /// <returns></returns>
        Task<List<PayChannelGroup>> GetByGids(List<int> gids);
    }
}
