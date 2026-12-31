using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Base
{
    /// <summary>
    /// 接口返回值基类
    /// </summary>
    [DataContract]
    public class BaseResponse<T> : ResponseModel<T, int>
    {
        /// <summary>
        /// 无参构造方法
        /// </summary>
        public BaseResponse()
        {
            Code = 1;
        }
        /// <summary>
        /// 返回状态
        /// </summary>
        [DataMember(Name = "m")]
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
    }
    /// <summary>
    /// 接口返回值基类
    /// </summary>
    [DataContract]
    public class BaseResponse : ResponseModel<int>
    {
        /// <summary>
        /// 无参构造方法
        /// </summary>
        public BaseResponse()
        {
            Code = 1;
        }
        /// <summary>
        /// 返回状态
        /// </summary>
        [DataMember(Name = "m")]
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

        /// <summary>
        /// 返回数据
        /// </summary>
        [DataMember(Name = "retId")]
        public long? RetID { get; set; }


        public string Err { get; set; }
    }
}
