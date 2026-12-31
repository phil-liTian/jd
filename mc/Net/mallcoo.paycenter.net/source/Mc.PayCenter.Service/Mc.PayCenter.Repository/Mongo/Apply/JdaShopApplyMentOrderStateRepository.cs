using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo.Apply
{
    /// <summary>
    /// 京东进件工单状态表仓储
    /// </summary>
    [DependencyIoc(typeof(IJdaShopApplyMentOrderStateRepository))]
    public class JdaShopApplyMentOrderStateRepository : PayCenterBaseRepository<JdaShopApplyMentOrderState, string>, IJdaShopApplyMentOrderStateRepository
    {

    }
}
