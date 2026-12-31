using Mc.Incentive.ClientApp.Code;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp
{
    /// <summary>
    /// 接口结果返回
    /// </summary>
    [DataContract]
    public class LappResponse<T> : ResponseModel<T, ClientCode>
    {
        /// <summary>
        /// 返回状态
        /// </summary>
        [DataMember(Name = "m")]
        public override ClientCode Code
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
        [DataMember(Name = "d")]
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
        [DataMember(Name = "e")]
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

        public LappResponse()
        {
            this.Code = ClientCode.Success;
            this.Message = this.Code.Desc();
        }
    }

    /// <summary>
    /// 接口结果返回
    /// </summary>
    [DataContract]
    public class LappResponse : ResponseModel<ClientCode>
    {
        /// <summary>
        /// 返回状态
        /// </summary>
        [DataMember(Name = "m")]
        public override ClientCode Code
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
        [DataMember(Name = "e")]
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

        public LappResponse()
        {
            this.Code = ClientCode.Success;
            this.Message = this.Code.Desc();
        }
    }
}
