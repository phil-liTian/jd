using Mc.Settlement.Entity;
using Mc.Settlement.Repository.Base;
using Mc.Settlement.Repository.Model;
using MongoDB.Driver;
using System.Threading.Tasks;

namespace Mc.Settlement.Repository.Implements
{
    public class BusinessUseDetailRepository : BaseRepository<BusinessUseDetail, long>
    {
        public BusinessUseDetailRepository(IRepositoryModel rModel):base(rModel)
        {

        }


        public async Task FillPushStatus(BusinessUseDetail businessUseDetail)
        {
            var filter = Filter.Eq(nameof(BusinessUseDetail.ID), businessUseDetail.ID);
            var update = Update.Set(nameof(businessUseDetail.PushStatus), businessUseDetail.PushStatus)
                .Set(nameof(businessUseDetail.PushTime), businessUseDetail.PushTime)
                .Set(nameof(businessUseDetail.UpdateTime), businessUseDetail.UpdateTime);
            await this.UpdateOneAsync(filter, update);
        }
    }
}
