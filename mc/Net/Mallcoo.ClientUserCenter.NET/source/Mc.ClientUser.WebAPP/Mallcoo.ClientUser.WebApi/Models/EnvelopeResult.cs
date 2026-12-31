using System.Runtime.Serialization;
using Mc.Mall.Code;
using Raven.Rpc.IContractModel;

namespace Mc.ClientUser.API.HostCore
{
    [DataContract]
    public class EnvelopeResult : ResponseModel<int>
    {
        public static EnvelopeResult Empty() => Of(0, string.Empty);
        public static EnvelopeResult OK() => Of(1, string.Empty);
        public static EnvelopeResult Of(ResponseModel<int> response) => Of(response, null);
        public static EnvelopeResult Of(ResponseModel<int> response, string data) => Of(response.Code, response.Message, data);
        
        public static EnvelopeResult Of(CodeEnum codeEnum) => Of(codeEnum, null);
        public static EnvelopeResult Of(CodeEnum codeEnum, string data) => Of(codeEnum.GetValue(), codeEnum.GetDesc(), data);
        public static EnvelopeResult Of(int code, string message, string data = null) => new EnvelopeResult
        {
            Code = code,
            Message = message,
            Data = data ?? string.Empty
        };

        public EnvelopeResult WithOK() => With(1, string.Empty);
        public EnvelopeResult With(ResponseModel<int> response) => With(response.Code, response.Message);
        public EnvelopeResult With(CodeEnum codeEnum) => With(codeEnum.GetValue(), codeEnum.GetDesc());
        public EnvelopeResult With(int code, string message)
        {
            Code = code;
            Message = message;
            return this;
        }

        [DataMember(Name = "d")] public string Data { get; set; }
        [DataMember(Name = "m")] public override int Code { get; set; }
        [DataMember(Name = "e")] public override string Message { get; set; }

    }

    [DataContract]
    public class EnvelopeResult<T> : ResponseModel<T, int> where T : class, new()
    {
        public static EnvelopeResult<T> Empty() => Of(0, string.Empty);
        public static EnvelopeResult<T> OK() => Of(1, string.Empty);
        
        public static EnvelopeResult<T> Of(ResponseModel<int> response) => Of(response, null);
        public static EnvelopeResult<T> Of(ResponseModel<int> response, T data) => Of(response.Code, response.Message, data);
        
        public static EnvelopeResult<T> Of(CodeEnum codeEnum) => Of(codeEnum, null);
        public static EnvelopeResult<T> Of(CodeEnum codeEnum, T data) => Of(codeEnum.GetValue(), codeEnum.GetDesc(), data);
        
        public static EnvelopeResult<T> Of(OPService.ContractModel.ResponseModel<T> response) => Of(response.Code.GetValue(), response.Message, response.Data);
        public static EnvelopeResult<T> Of(int code, string message, T data = null) => new EnvelopeResult<T>
        {
            Code = code,
            Message = message,
            Data = data ?? new T()
        };

        public EnvelopeResult<T> WithOK() => With(1, string.Empty);
        public EnvelopeResult<T> With(ResponseModel<int> response) => With(response.Code, response.Message);
        public EnvelopeResult<T> With(OPService.ContractModel.ResponseModel<T> response) => With(response.Code.GetValue(), response.Message);
        public EnvelopeResult<T> With(CodeEnum codeEnum) => With(codeEnum.GetValue(), codeEnum.GetDesc());
        public EnvelopeResult<T> With(int code, string message)
        {
            Code = code;
            Message = message;
            return this;
        }

        [DataMember(Name = "d")] public override T Data { get; set; }
        [DataMember(Name = "m")] public override int Code { get; set; }
        [DataMember(Name = "e")] public override string Message { get; set; }
    }
}