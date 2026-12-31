using Raven.Rpc.IContractModel;
using System.Runtime.Serialization;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 支付中心响应类
    /// </summary>
    public class PayResponse : ResponseModel<int>
    {
        /// <summary>
        /// 错误内容
        /// </summary>
        public override string Message { get; set; }


        /// <summary>
        /// 成功构造函数
        /// </summary>
        /// <param name="code"></param>
        /// <param name="des"></param>
        public PayResponse(int code = 1, string des = "")
        {
            this.Code = code;
            Message = des;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static PayResponse Error(string msg)
        {
            return new PayResponse(-1, msg);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="code"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static PayResponse Error(int code, string msg)
        {
            return new PayResponse(code, msg);
        }

    }

    /// <summary>
    /// 支付接口响应
    /// </summary>
    public class PayResponse<T> : ResponseModel<T, int>
    {
        /// <summary>
        /// 无参构造
        /// </summary>
        public PayResponse() : base()
        {
        }
        /// <summary>
        /// 成功响应
        /// </summary>
        /// <param name="t"></param>
        /// <param name="code"></param>
        /// <param name="des"></param>
        public PayResponse(T t, int code = 1, string des = "")
        {
            Data = t;
            Code = code;
            Message = des;
        }

        /// <summary>
        /// 错误响应
        /// </summary>
        /// <param name="code"></param>
        /// <param name="des"></param>
        /// <returns></returns>
        public static PayResponse<T> Error(int code, string des)
        {
            return new PayResponse<T>
            {
                Code = code,
                Message = des,
            };
        }

        /// <summary>
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static PayResponse<T> Success(T data)
        {
            return new PayResponse<T>
            {
                Code = 1,
                Message = "成功",
                Data = data
            };
        }


    }

    /// <summary>
    /// 专门给结算中心使用的response
    /// </summary>
    [DataContract]
    public class SettlePayResponse : PayResponse
    {
        [DataMember(Name = "m")]
        public override int Code { get => base.Code; set => base.Code = value; }
    }

    /// <summary>
    /// 专门给结算中心使用的response
    /// </summary>
    /// <typeparam name="T"></typeparam>
    [DataContract]
    public class SettlePayResponse<T> : PayResponse<T>
    {
        [DataMember(Name = "m")]
        public override int Code { get => base.Code; set => base.Code = value; }

        [DataMember(Name = "d")]
        public override T Data { get => base.Data; set => base.Data = value; }
    }

    /// <summary>
    /// java channel pay 使用
    /// </summary>
    /// <typeparam name="T"></typeparam>
    [DataContract]
    public class ChannelPayResponse<T>
    {
        [DataMember(Name = "m")]
        public int Code { get; set; }

        [DataMember(Name = "d")]
        public T Data { get; set; }

        [DataMember(Name = "e")]
        public string Message { get; set; }
    }

}
