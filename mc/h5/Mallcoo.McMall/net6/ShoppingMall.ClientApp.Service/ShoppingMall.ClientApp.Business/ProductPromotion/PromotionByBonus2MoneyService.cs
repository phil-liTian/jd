using Mc.ClientUser.Service.ContractModel;
using ShoppingMall.ClientApp.Business.ProductPromotion.Model;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business.ProductPromotion
{
    /// <summary>
    /// 积分动态抵扣
    /// </summary>
    [PromotionOrder(Order = 3)]
    public class PromotionByBonus2MoneyService : ProductPromotionAbstract, IProductPromotionService
    {
        public void GetExtendOutResult(GetExtendOutResultRequest request, List<ExtendOut> outList)
        {
            if (request.DiscountInData.Where(o => o.OrderRecord == DataDict.BonusToMoney).Count() == 0) { return; }
            foreach (var item in request.DiscountInData)
            {
                Entity.MallConfig mallConfig = MallConfigBusiness.GetInstance.GetByMallID(request.MallID);
                List<ExtendOut_Points> extendOut_Points = new List<ExtendOut_Points>();
                PromotionBusiness.Instance.VerifyPointRule(request.MallID, request.UserPoints, request.ExtendIn, mallConfig, extendOut_Points, item.RightsID);
                outList.Add(new ExtendOut
                {
                    ExtendOut_PointsItems = extendOut_Points
                });
            }
        }

        public void GetPromotion(long mallId, List<ProductSModel> sModels, int version)
        {
            return;
        }
    }
}
