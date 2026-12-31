using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.BFC;
using Mc.Custom.MP.Repository.BFC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class BFCBlackCardCustomerServiceBusiness : BaseBusiness
    {
        BFCBlackCardCustomerServiceConfigRepository customerServiceConfigRepo => MongoDB.Repository.RepositoryContainer.Resolve<BFCBlackCardCustomerServiceConfigRepository>();

        public async Task<List<BFCBlackCardCustomerServiceConfig>> GetConfigs(long mallId, int? status)
        {
            if (status.HasValue == true)
            {
                return await customerServiceConfigRepo.GetListAsync(o => o.MallID == mallId && o.Statue == status.Value);
            }
            else
            {
                return await customerServiceConfigRepo.GetListAsync(o => o.MallID == mallId);
            }
        }

        public async Task<Tuple<List<BFCBlackCardCustomerServiceConfig>, long>> GetConfigs(long mallId, int? status = null, int pageIndex = 1, int pageSize = 10)
        {
            if (status.HasValue == true)
            {
                return await customerServiceConfigRepo.TupleList(o => o.MallID == mallId && o.Statue == status.Value, null, pageIndex: pageIndex, pageSize: pageSize);
            }
            else
            {
                return await customerServiceConfigRepo.TupleList(o => o.MallID == mallId, null, pageIndex: pageIndex, pageSize: pageSize);
            }
        }

        public async Task<BFCBlackCardCustomerServiceConfig> GetConfig(long mallId, long id)
        {
            return await customerServiceConfigRepo.GetAsync(o => o.MallID == mallId && o.ID == id);
        }

        public async Task Save(BFCBlackCardCustomerServiceConfig entity)
        {
            if (entity.ID == 0)
            {
                entity.CreateTime = DateTime.Now;
                entity.CreatorID = CurrentUser.UserId;
                entity.Creator = CurrentUser.UserName;
                await customerServiceConfigRepo.InsertAsync(entity);
            }
            else
            {
                entity.UpdateTime = DateTime.Now;
                entity.UpdatorID = CurrentUser.UserId;
                entity.Updator = CurrentUser.UserName;

                await customerServiceConfigRepo.UpdateOneAsync(o => o.ID == entity.ID, entity);
            }
        }
    }

}
