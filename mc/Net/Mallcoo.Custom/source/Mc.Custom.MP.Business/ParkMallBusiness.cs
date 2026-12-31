using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.ParkMall;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class ParkMallBusiness : BaseBusiness
    {
        MLong_CustomRepostory<ShareItConfig> ShareItConfigRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<ShareItConfig>>();

        public async Task<ShareItConfig> GetShareItConfig(long mallid)
        {
            var entity = await ShareItConfigRepostory.GetAsync(x => x.MallID == mallid);
            if (entity == null)
            {
                entity = new ShareItConfig();
            }
            return entity;
        }


        public async Task<Tuple<bool,string>> SaveShareItConfig(ShareItConfig entity)
        {
            try
            {
                entity = DefaultVal<ShareItConfig>(entity);
                await ShareItConfigRepostory.FindOneAndUpdateAsync(x => x.MallID == entity.MallID, entity, true);
                return new Tuple<bool, string>(true,"");
            }
            catch (Exception ex)
            {
                return new Tuple<bool, string>(false, ex.Message);
            }
        }
    }
}
