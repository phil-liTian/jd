using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.Mongo.GoodsTag
{
    [DependencyIoc(typeof(IGoodsTagBindUserInfoRepository))]
    public class GoodsTagBindUserInfoRepository : PayCenterBaseRepository<GoodsTagBindUserInfo, string>, IGoodsTagBindUserInfoRepository
    {

    }
}
