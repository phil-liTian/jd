using System.Runtime.Serialization;
using Raven.Rpc.IContractModel;

namespace Mc.ClientUser.MeiTuanOP.Client.DataContracts;

[DataContract]
public class MeiTuanPoiMappingQueryResponse : ResponseModel<List<MeiTuanPoiMappingQueryItem>, int>
{
    /// <summary>
    /// 
    /// </summary>
    public MeiTuanPoiMappingQueryResponse()
    {
        //默认为成功
        Code = 1;
    }

    [DataMember(Name = "m")]
    public override int Code { get; set; }

    [DataMember(Name = "d")]
    public override List<MeiTuanPoiMappingQueryItem> Data { get; set; }

    [DataMember(Name = "e")]
    public override string Message { get; set; }

}