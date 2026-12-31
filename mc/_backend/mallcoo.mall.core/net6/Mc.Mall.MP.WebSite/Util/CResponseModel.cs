using Mc.MPUserIdentity.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace Mc.Mall.MP.WebSite.Util
{
    /// <summary>
    /// 接口结果返回
    /// </summary>
    //[DataContract]
    public class CResponseModel<T> : Raven.Rpc.IContractModel.ResponseModel<T, CodeEnum>
    {
        /// <summary>
        /// 返回状态
        /// </summary>
        //[DataMember(Name = "m")]
        public override CodeEnum Code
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
        //[DataMember(Name = "d")]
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
        //[DataMember(Name = "e")]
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

        public CResponseModel()
        {
            Code = CodeEnum.Success;
        }
    }

    /// <summary>
    /// 接口结果返回
    /// </summary>
    //[DataContract]
    public class CResponseModel : Raven.Rpc.IContractModel.ResponseModel<CodeEnum>
    {
        /// <summary>
        /// 返回状态
        /// </summary>
        //[DataMember(Name = "m")]
        public override CodeEnum Code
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
        //[DataMember(Name = "e")]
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