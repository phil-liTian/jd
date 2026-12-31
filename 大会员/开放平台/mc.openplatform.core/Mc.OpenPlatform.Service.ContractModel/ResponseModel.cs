using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.Service.ContractModel;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.ContractModel
{
    /// <summary>
    /// 接口结果返回
    /// </summary>
    //[DataContract]
    public class ResponseModel<T> : ResponseModel<T, int>
    {
        public ResponseModel()
        {
            Code = (int)ClientCode.Success;
            Message = ClientCode.Success.Description();
        }
        /// <summary>
        /// 返回状态
        /// </summary>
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
    //[DataContract]
    public class ResponseModel : ResponseModel<int>
    {
        /// <summary>
        /// 返回状态
        /// </summary>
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
}
