using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Model.JCQ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JCQ.Service
{
    /// <summary>
    /// 云交易商品价格变更
    /// </summary>
    public class CTSkuPriceChangeService : JCQBaseService<CT_SKU_Price_CHANGE_Body>
    {
        #region GetInstance
        private static Lazy<CTSkuPriceChangeService> _instance = new Lazy<CTSkuPriceChangeService>(() => new CTSkuPriceChangeService());
        public static CTSkuPriceChangeService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private string _ApiName = "云交易商品价格变更";

        private string _Topic = JCQTopics.ct_sku_price_change;

        private string _Ack = "false";

        private int _Size = 1;
        public override string ApiName { get => _ApiName; set => _ApiName = value; }
        public override string Topic { get => _Topic; set => _Topic = value; }
        public override string Ack { get => _Ack; set => _Ack = value; }
        public override int Size { get => _Size; set => _Size = value; }
    }
}
