using Newtonsoft.Json;

namespace Mc.OpenPlatform.Aigc.WebApi.Core
{
    public class JavaResponse<T>
    {
        public int M { get; set; }
        public object E { get; set; }
        public DataWrapper<T> D { get; set; }
    }

    public class DataWrapper<T>
    {
        public int BizCode { get; set; }
        public string Msg { get; set; }
        public T Data { get; set; }
    }

}
