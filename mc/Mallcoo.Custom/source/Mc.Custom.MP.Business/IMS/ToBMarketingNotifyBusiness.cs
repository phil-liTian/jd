using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.IMS;
using Mc.Custom.MP.Repository.IMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business.IMS
{
    public class ToBMarketingNotifyBusiness
    {
        Lazy<ToBMarketingNotifyConfigRepository> toBMarketingNotifyConfigRepository => new Lazy<ToBMarketingNotifyConfigRepository>(() =>
        {
            return MongoDB.Repository.RepositoryContainer.Resolve<ToBMarketingNotifyConfigRepository>();
        });

        public async Task<IMSToBMarketingNotifyConfig> GetNotifyConfigAsync(long id, long mallID)
        {
            return await toBMarketingNotifyConfigRepository.Value.GetAsync(o => o.ID == id && o.MallID == mallID);
        }

        public async Task<List<IMSToBMarketingNotifyConfig>> GetNotifyConfigListAsync(long mallId)
        {
            return await toBMarketingNotifyConfigRepository.Value.GetListAsync(o => o.MallID == mallId && !o.IsDel);
        }

        public async Task<Tuple<List<IMSToBMarketingNotifyConfig>, long>> GetNotifyConfigPageListAsync(long mallId, int pageIndex, int pageSize)
        {
            return await toBMarketingNotifyConfigRepository.Value.TupleList(o => o.MallID == mallId && !o.IsDel, pageIndex: pageIndex, pageSize: pageSize);
        }

        public async Task SaveNotifyConfigAsync(IMSToBMarketingNotifyConfig entity)
        {
            await toBMarketingNotifyConfigRepository.Value.SaveAsync(entity);
        }

        public async Task ChangeStatusAsync(IMSToBMarketingNotifyConfig entity)
        {
            await toBMarketingNotifyConfigRepository.Value.ChangeStatusAsync(entity);
        }

        public async Task DeleteAsync(IMSToBMarketingNotifyConfig entity)
        {
            await toBMarketingNotifyConfigRepository.Value.DeleteAsync(entity);
        }
    }
}
