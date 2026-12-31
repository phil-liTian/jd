using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity.Tuan;
using Mc.Tuan.Util;

namespace Mc.Tuan.MP.Repository
{

    [DependencyIoc(typeof(OrderExtendRepository))]
    public class OrderExtendRepository :  BaseRepository_Mongo<OrderExtend, String>
    {
        public Task<List<OrderExtend>> GetByIds(IEnumerable<string> oids)
        {
            var filter = Filter.In(nameof(OrderExtend.ID), oids);
            return GetListAsync(filter);
        }
    }
}
