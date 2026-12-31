using ShoppingMall.ClientApp.BusinessModel.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business.ProductPromotion
{
    public abstract class ProductPromotionAbstract
    {
        public virtual RefType REF_TYPE => 0;


        public virtual bool IsPromotion(List<long> refIds , RefType refType)
        {
            if (refIds != null && refIds.Count != 0 && refType == REF_TYPE)
            {
                return true;
            }
            return false;
        }


        public virtual Tuple<bool, List<long>, List<long>> GetShopIdsByRefIds(List<long> refIds, RefType refType)
        {

            return null;
        }

    }
}
