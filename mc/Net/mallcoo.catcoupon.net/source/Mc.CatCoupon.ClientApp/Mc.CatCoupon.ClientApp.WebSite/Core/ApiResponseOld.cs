using System.Runtime.Serialization;
using Raven.Rpc.IContractModel;

namespace Mc.CatCoupon.ClientApp.WebSite.Core;
using Mc.CatCoupon.API.ClientCode;

[DataContract]
public class ApiResponseOld<T> : ResponseModel<T, int>
{
    /// <summary>
    /// 返回状态
    /// </summary>
    [DataMember]
    public override int Code
    {
        get
        {
            return base.Code;
        }

        set
        {
            base.Code = value;
        }
    }

    /// <summary>
    /// 返回数据
    /// </summary>
    [DataMember]
    public override T Data
    {
        get
        {
            return base.Data;
        }

        set
        {
            base.Data = value;
        }
    }

    /// <summary>
    /// 返回状态描述
    /// </summary>
    [DataMember]
    public override string Message
    {
        get
        {
            return base.Message;
        }

        set
        {
            base.Message = value;
        }
    }
}

/// <summary>
/// 接口结果返回
/// </summary>
[DataContract]
public class ApiResponseOld : ApiResponseOld<int>
{
    /// <summary>
    /// 返回状态
    /// </summary>
    [DataMember]
    public override int Code
    {
        get
        {
            return base.Code;
        }

        set
        {
            base.Code = value;
        }
    }

    /// <summary>
    /// 返回状态描述
    /// </summary>
    [DataMember]
    public override string Message
    {
        get
        {
            return base.Message;
        }

        set
        {
            base.Message = value;
        }
    }
}