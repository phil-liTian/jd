using Mc.Incentive.Service.Code;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Service.ContractModel.DTO.V1
{
    /// <summary>
    /// 接口结果返回
    /// </summary>
    [DataContract]
    public class ResponseModel<T> : ResponseModel<T, ServiceCode>
    {
        /// <summary>
        /// 返回状态
        /// </summary>
        [DataMember(Name = "m")]
        public override ServiceCode Code
        {
            get { return base.Code; }

            set { base.Code = value; }
        }

        /// <summary>
        /// 返回数据
        /// </summary>
        [DataMember(Name = "d")]
        public override T Data
        {
            get { return base.Data; }

            set { base.Data = value; }
        }

        /// <summary>
        /// 返回状态描述
        /// </summary>
        [DataMember(Name = "e")]
        public override string Message
        {
            get { return base.Message; }

            set { base.Message = value; }
        }

        public ResponseModel()
        {
            this.Code = ServiceCode.Success;
            this.Message = this.Code.Desc();
        }

        /// <summary>
        /// 设置返回参数为ParamsError
        /// </summary>
        /// <returns></returns>
        public void SetCodeAndMessage(ServiceCode serviceCode, string messageSuffix = "")
        {
            Code = serviceCode;
            Message = Code.Desc() + messageSuffix;
        }

        /// <summary>
        /// 设置返回参数为ParamsError
        /// </summary>
        /// <returns></returns>
        public void SetParamError(string messageSuffix = "") => SetCodeAndMessage(ServiceCode.ParamsError, messageSuffix);

        /// <summary>
        /// 设置返回参数为DataIsNull
        /// </summary>
        /// <returns></returns>
        public void SetDataIsNull(string messageSuffix = "") => SetCodeAndMessage(ServiceCode.DataIsNull, messageSuffix);
    }

    /// <summary>
    /// 接口结果返回
    /// </summary>
    [DataContract]
    public class ResponseModel : ResponseModel<ServiceCode>
    {
        /// <summary>
        /// 返回状态
        /// </summary>
        [DataMember(Name = "m")]
        public override ServiceCode Code
        {
            get { return base.Code; }

            set { base.Code = value; }
        }

        /// <summary>
        /// 返回状态描述
        /// </summary>
        [DataMember(Name = "e")]
        public override string Message
        {
            get { return base.Message; }

            set { base.Message = value; }
        }

        public ResponseModel()
        {
            this.Code = ServiceCode.Success;
            this.Message = this.Code.Desc();
        }
    }
}