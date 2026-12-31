using Newtonsoft.Json;

namespace ShoppingMall.ThirdParty.Service.Impl.ChengQuan.Response
{
    public class CQBaseResponse<T>
    {
        public int code { get; set; }

        public string message { get; set; }

        public T data { get; set; }
    }
}
