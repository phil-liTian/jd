using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business.ProductPromotion
{
    /// <summary>
    /// 优惠服务顺序
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)]
    public class PromotionOrderAttribute : Attribute
    {
        public int Order { get; set; }
    }
}
