using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;

namespace Mc.ClientUser.Service.ContractModel
{
    /// <summary>
    /// 第三方SNS平台自动积分授权查询是否存在
    /// </summary>
    public class AutoIntegralAuthSNSExistsRequest : RequestModel, ISearchKey
    {
        public bool IsValid() => this != null && MallID > 0 && !string.IsNullOrWhiteSpace(OpenID) && SNSType != 0;
        public bool IsInvalid() => !IsValid();

        public long MallID { get; set; }
        public string AppID { get; set; }
        public string OpenID { get; set; }
        public SNSType SNSType { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}, {OpenID}, {SNSType}";
        }
    }
}