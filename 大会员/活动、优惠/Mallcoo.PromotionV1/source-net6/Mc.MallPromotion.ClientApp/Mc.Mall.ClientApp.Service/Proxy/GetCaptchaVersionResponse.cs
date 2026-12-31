using System.Runtime.Serialization;
using Mc.Mall.ClientApp.Service.ContractModel;
using Newtonsoft.Json;

namespace Mc.Mall.ClientApp.Service.Proxy;

[DataContract]
public class GetCaptchaVersionResponse : ResponseModel<int>
{
}