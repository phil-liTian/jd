using System.Runtime.Serialization;
using Mc.ClientUser.API.ContractModel;
using Newtonsoft.Json;

namespace Mc.ClientUser.API.Business.Model.SlideCaptcha;

[DataContract]
public class GetCaptchaVersionResponse : ResponseModel<int>
{
}

