using Mc.MemberPro.Code;
using System.Runtime.Serialization;

namespace Mc.MemberPro.ContractModel
{
    /// <summary>
    /// 返回DTO基类
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    [DataContract]
    public class ResponseModel<TData> : Raven.Rpc.IContractModel.ResponseModel<TData, int>
    {
        /// <summary>
        /// 构造函数，默认成功
        /// </summary>
        public ResponseModel()
        {
            //默认为成功
            Code = 1;
        }

        /// <summary>
        /// 状态码
        /// </summary>
        [DataMember(Name = "m")]
        public override int Code
        {
            get { return code; }
            set
            {
                code = value;
                CodeEnum codeEnum = (CodeEnum)code;
                Message = codeEnum.GetDesc();
            }
        }
        private int code;

        /// <summary>
        /// 泛型Data
        /// </summary>
        [DataMember(Name = "d")]
        public override TData Data { get; set; }

        /// <summary>
        /// 状态描述
        /// </summary>
        [DataMember(Name = "e")]
        public override string Message { get; set; }
    }

    /// <summary>
    /// 返回DTO基类
    /// </summary>
    [DataContract]
    public class ResponseModel : Raven.Rpc.IContractModel.ResponseModel<int>
    {
        /// <summary>
        /// 构造函数，默认成功
        /// </summary>
        public ResponseModel()
        {
            //默认为成功
            Code = 1;
        }
        /// <summary>
        /// 状态码
        /// </summary>
        [DataMember(Name = "m")]
        public override int Code
        {
            get { return code; }
            set
            {
                code = value;
                CodeEnum codeEnum = (CodeEnum)code;
                Message = codeEnum.GetDesc();
            }
        }
        private int code;

        /// <summary>
        /// 状态描述
        /// </summary>
        [DataMember(Name = "e")]
        public override string Message { get; set; }
    }
}
