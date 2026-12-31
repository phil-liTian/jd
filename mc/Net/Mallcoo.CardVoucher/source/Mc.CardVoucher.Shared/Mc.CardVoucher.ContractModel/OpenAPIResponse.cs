using Mc.CardVoucher.ClientCode;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 接口结果返回
    /// </summary>
    public class OpenAPIResponse<T> : ResponseModel<T, ClientCode_OpenAPI>
    {
        /// <summary>
        /// 返回状态
        /// </summary>
        public override ClientCode_OpenAPI Code
        {
            get { return base.Code; }

            set { base.Code = value; }
        }

        /// <summary>
        /// 返回数据
        /// </summary>
        public override T Data
        {
            get { return base.Data; }

            set { base.Data = value; }
        }

        /// <summary>
        /// 返回状态描述
        /// </summary>
        public override string Message
        {
            get { return base.Message; }

            set { base.Message = value; }
        }
    }

    /// <summary>
    /// 接口结果返回
    /// </summary>
    public class OpenAPIResponse : ResponseModel<ClientCode_OpenAPI>
    {
        /// <summary>
        /// 返回状态
        /// </summary>
        public override ClientCode_OpenAPI Code
        {
            get { return base.Code; }

            set { base.Code = value; }
        }

        /// <summary>
        /// 返回状态描述
        /// </summary>
        public override string Message
        {
            get { return base.Message; }

            set { base.Message = value; }
        }
    }
}
