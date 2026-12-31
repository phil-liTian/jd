using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Model;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Service
{
    /// <summary>
    /// 创建/更新多SKU商品的SKU列表
    /// </summary>
    public class SkuSaveBacthService : TiktokAppletService<TiktokAppletBaseModel, SkuSaveBacthRequest>
    {
        #region GetInstance

        private static Lazy<SkuSaveBacthService> _instance = new Lazy<SkuSaveBacthService>(() => new SkuSaveBacthService());
        public static SkuSaveBacthService GetInstance => _instance.Value;
        private SkuSaveBacthService()
        { }
        #endregion
        public override string ActionUrl { get => "goodlife/v1/goods/sku/batch_save/"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "创建/更新多SKU商品的SKU列表"; set => throw new NotImplementedException(); }
    }
}
