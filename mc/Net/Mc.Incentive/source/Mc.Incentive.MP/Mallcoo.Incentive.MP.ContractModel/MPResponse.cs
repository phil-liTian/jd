using Mc.Incentive.Enum;
using Mc.Incentive.MP.Code;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.MP.ContractModel
{
    public class MPResponse<TData> : ResponseModel<TData, CodeEnum>
    {
        /// <summary>
        /// 构造函数，默认成功
        /// </summary>
        public MPResponse()
        {
            //默认为成功
            Code = CodeEnum.Success;
        }

        /// <summary>
        /// 状态码
        /// </summary>
        public override CodeEnum Code
        {
            get { return code; }
            set
            {
                code = value;
                Message = code.Description();
            }
        }
        private CodeEnum code;

        /// <summary>
        /// 泛型Data
        /// </summary>
        public override TData Data { get; set; }

        /// <summary>
        /// 状态描述
        /// </summary>
        public override string Message { get; set; }
    }

    /// <summary>
    /// 返回DTO基类
    /// </summary>
    public class MPResponse : Raven.Rpc.IContractModel.ResponseModel<CodeEnum>
    {
        /// <summary>
        /// 构造函数，默认成功
        /// </summary>
        public MPResponse()
        {
            //默认为成功
            Code = CodeEnum.Success;
        }

        /// <summary>
        /// 状态码
        /// </summary>
        public override CodeEnum Code
        {
            get { return code; }
            set
            {
                code = value;
                Message = code.Description();
            }
        }
        private CodeEnum code;

        /// <summary>
        /// 状态描述
        /// </summary>
        public override string Message { get; set; }
    }
}
