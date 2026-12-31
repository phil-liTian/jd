using Raven.Rpc.IContractModel;
using RequestModel = Mc.ClientUser.API.ContractModel.RequestModel;

namespace Mallcoo.ClientUser.WebApi.Models.EnterpriseWX;

public class EnterpriseWxCheckRequest : RequestModel, ISearchKey
{
    /// <summary>
    /// 商场ID
    /// </summary>
    public long MallID { get; set; }

    public string GetSearchKey() => $"mid:{(object)this.MallID}";
}