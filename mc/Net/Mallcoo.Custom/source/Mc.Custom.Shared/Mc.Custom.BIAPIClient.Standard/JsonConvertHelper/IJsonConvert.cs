using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Custom.BIAPIClient.JsonConvertHelper
{
    public interface IJsonConvert
    {
        string Serialize(object data);
        string Serialize<T>(T data);
        object Deserialize(string data);
        T Deserialize<T>(string data);
    }
    public interface IJsonConvert<TOptions> : IJsonConvert
    {
        TOptions GetJsonSerializeOption();
    }
}
