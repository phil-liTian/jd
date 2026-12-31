using ShoppingMall.Entity;
using ShoppingMall.Entity.Agreement;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;

namespace ShoppingMall.CMS.Repository
{
    public class ThirdAgreementRepository : ShoppingMallBaseRepository_Mongo<ThirdAgreement, long>
    {

        public ThirdAgreement GetInfoByType(ThirdApiType type)
        {
            return base.Get(o => o.Type == type);
        }
    }
}
