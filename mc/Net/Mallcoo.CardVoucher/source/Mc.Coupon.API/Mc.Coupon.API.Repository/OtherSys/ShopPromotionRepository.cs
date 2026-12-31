using Mc.CardVoucher.Repository.Mongo;
using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Repository
{
    /// <summary>
    /// 商户优惠表-异步仓储
    /// </summary>
    public class ShopPromotionRepositoryAsync : MallBaseRepositoryAsync_Mongo<ShopPromotion, string>
    {
    }
}
