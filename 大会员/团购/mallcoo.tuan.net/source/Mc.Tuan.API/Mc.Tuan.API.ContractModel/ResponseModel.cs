using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel
{
    [DataContract]
    public class ResponseModel<TData> : Raven.Rpc.IContractModel.ResponseModel<TData, int>
    {
        public ResponseModel()
        {
            //默认为成功
            Code = 1;
        }

        [DataMember(Name = "m")]
        public override int Code { get; set; }

        [DataMember(Name = "d")]
        public override TData Data { get; set; }

        [DataMember(Name = "e")]
        public override string Message { get; set; }

        /// <summary>
        /// 静态方法，提供快捷Success方法
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static ResponseModel<TData> Success(TData data)
        {
            return new ResponseModel<TData>()
            {
                Code = 1,
                Data = data,
                Message = "成功"
            };
        }
    }

    [DataContract]
    public class ResponseModel : Raven.Rpc.IContractModel.ResponseModel<int>
    {
        public ResponseModel()
        {
            Code = 1;
        }
        [DataMember(Name = "m")]
        public override int Code { get; set; }

        [DataMember(Name = "e")]
        public override string Message { get; set; }
    }
}
