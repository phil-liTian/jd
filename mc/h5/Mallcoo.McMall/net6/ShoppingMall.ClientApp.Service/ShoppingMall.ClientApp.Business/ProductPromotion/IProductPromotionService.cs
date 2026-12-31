using ShoppingMall.ClientApp.Business.ProductPromotion.Model;
using ShoppingMall.ClientApp.BusinessModel.Request;
using ShoppingMall.ClientApp.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business.ProductPromotion
{
    /// <summary>
    /// 商品详情 优惠展示
    /// </summary>
    public interface IProductPromotionService
    {
        /// <summary>
        /// 获取优惠类型
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="sModels"></param>
        /// <param name="version"></param>
        /// <param name="handleRepeat">处理重复项</param>
        /// <returns></returns>
        void GetPromotion(long mallId, List<ProductSModel> sModels,int version);

        /// <summary>
        /// 根据活动ID获取对应的商户
        /// </summary>
        /// <param name="refIds"></param>
        /// <param name="refType"></param>
        /// <returns></returns>
        Tuple<bool,List<long>, List<long>> GetShopIdsByRefIds(List<long> refIds, RefType refType);


        /// <summary>
        /// 获取商品优惠金额
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <param name="vcodes"></param>
        /// <param name="extendIn"></param>
        /// <param name="discountInData"></param>
        /// <param name="outList"></param>
        void GetExtendOutResult(GetExtendOutResultRequest request, List<ExtendOut> outList);
    }
}
