using ShoppingMall.ContractModel.Product;
using ShoppingMall.Enum;
using ShoppingMall.Service.Repository.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMallService.Business
{
    public interface IProductPriceService
    {
        Tuple<PromotionCatetory, Dictionary<long, List<ProductPriceDTO>>> GetProductPrice(List<ProductRepModel> products, long mallId, List<long> productIds);

        List<ProductPriceDTO> GetPriceList(long productId,PromotionCatetory catetory, Dictionary<long, List<ProductPriceDTO>> promotionDict);

        PromotionDTO GetPrmotionCategory(long productId, PromotionCatetory catetory, Dictionary<long, List<ProductPriceDTO>> promotionDict);
    }
}
