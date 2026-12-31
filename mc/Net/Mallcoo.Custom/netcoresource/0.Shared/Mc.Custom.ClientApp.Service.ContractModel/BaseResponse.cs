using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using System.Xml.Linq;

namespace Mc.Custom.ClientApp.Service.ContractModel.Response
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
    public class BaseOpenResponse<T> : ResponseModel<T, int>
    {
        /// <summary>
        /// 无参构造方法
        /// </summary>
        public BaseOpenResponse()
        {
            Code = 1;
        }
        /// <summary>
        /// 返回状态
        /// </summary>
        [DataMember(Name = "Code")]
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
        [DataMember(Name = "Data")]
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
        [DataMember(Name = "Message")]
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
    }

    /// <summary>
    /// BasePageResponse
    /// </summary>
    /// <typeparam name="T"></typeparam>
    [DataContract]
    public class BasePageResponse<T> : BaseResponse
    {
        public BasePageResponse()
        {
            Code = 1;
        }
        /// <summary>
        /// 数据
        /// </summary>
        [DataMember(Name = "d")]
        public List<T> Data { get; set; }
        [DataMember(Name = "m")]
        public override int Code { get; set; }
        [DataMember(Name = "e")]
        public override string Message { get; set; }
        /// <summary>
        /// 是否最后一页
        /// </summary>
        [DataMember(Name = "last")]
        public bool IsLastPage { get; set; }
        /// <summary>
        /// 总记录数
        /// </summary>
        [DataMember(Name = "c")]
        public int Count { get; set; }
    }
}
