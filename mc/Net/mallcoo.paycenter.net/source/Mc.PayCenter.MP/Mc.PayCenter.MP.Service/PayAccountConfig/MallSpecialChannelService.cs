using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Repository.PayAccountConfig;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Service.PayAccountConfig
{
    [DependencyIoc(typeof(MallSpecialChannelService))]
    public class MallSpecialChannelService
    {
        static readonly MallSpecialChannelRepository Repository=new MallSpecialChannelRepository();

        public async Task<MallSpecialPayChannel> GetById(long mallId)
        {
            return await Repository.GetAsync(mallId);
        }

        public  Task<Tuple<List<MallSpecialPayChannel>,long> > GetPage(List<long> mallList, long mallId, int pageIndex,
            int pageSize)
        {
            return Repository.GetPage(mallList, mallId, pageIndex, pageSize);
        }

        public Task Save(MallSpecialPayChannel model)
        {
            return Repository.InserOrUpdate(model);
        }

        public Task Remove(long id)
        {
            return Repository.DeleteOneAsync(a => a.ID == id);
        }
    }
}
