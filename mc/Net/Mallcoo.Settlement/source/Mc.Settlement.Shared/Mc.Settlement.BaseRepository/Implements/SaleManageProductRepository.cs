using Mc.Settlement.Entity;
using Mc.Settlement.Repository.Base;
using Mc.Settlement.Repository.Model;

namespace Mc.Settlement.Repository.Implements
{
    public class SaleManageProductRepository : BaseRepository<SaleManageProduct, long>
    {
        public SaleManageProductRepository(IRepositoryModel rModel):base(rModel)
        {
        }
    }
}
