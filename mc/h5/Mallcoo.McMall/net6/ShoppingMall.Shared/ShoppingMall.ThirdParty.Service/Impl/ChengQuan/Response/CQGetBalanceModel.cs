using Newtonsoft.Json;

namespace ShoppingMall.ThirdParty.Service.Impl.ChengQuan.Response
{
    /// <summary>
    /// 余额查询
    /// </summary>
    public class CQGetBalanceModel
    {
        public string app_id { get; set; }


        public decimal balance { get; set; }
    }
}
