using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;

namespace ShoppingMall.General.GeneralRepository
{
    public class MallConfigGeneralRepository : ShoppingMallBaseRepository_Mongo<MallConfig, long>
    {
        public List<MallConfig> GetAllPointMallUseGroup()
        {
            return GetList(x => x.IsPointMall && x.IsUseGroup);
        }
    }
}
