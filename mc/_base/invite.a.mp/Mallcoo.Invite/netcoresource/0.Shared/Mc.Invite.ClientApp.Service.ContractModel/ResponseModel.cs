using System.Runtime.Serialization;

namespace Mc.Invite.ClientApp.Service.ContractModel
{
    [DataContract]
    public class ResponseModel<TData> : ResponseModel
    {
        /// <summary>
        /// 响应数据
        /// </summary>
        [DataMember(Name = "d")]
        public TData Data { get; set; }

    }

    [DataContract]
    public class PageResponseModel<TData> : ResponseModel<TData>
    {
        [DataMember(Name = "c")]
        public int Count { get; set; }
    }

    /// <summary>
    /// 响应基类
    /// </summary>
    [DataContract]
    public class ResponseModel : Raven.Rpc.IContractModel.ResponseModel<int>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public ResponseModel()
        {
            //默认为成功
            Code = 1;
        }
        /// <summary>
        /// 业务执行状态
        /// </summary>
        [DataMember(Name = "m")]
        public override int Code { get; set; }
        /// <summary>
        /// 消息
        /// </summary>
        [DataMember(Name = "e")]
        public override string Message { get; set; }
    }

    public class ReceiveResponse<T>
    {
        /// <summary>
        /// 返回数据
        /// </summary>
        public T d { get; set; }
        /// <summary>
        /// 返回代码
        /// </summary>
        public int m { get; set; }
        /// <summary>
        /// 异常信息
        /// </summary>
        public string e { get; set; }
    }
}
