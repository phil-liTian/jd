using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

using ShoppingMall.CMS.BusinessModel;

namespace ShoppingMall.CMS.ServiceModel
{
    [DataContract]
    public class ResponseModel
    {
        /// <summary>
        /// 结果编码，1为成功
        /// </summary>
        [DataMember]
        public CodeEnum Code { get; set; }

        /// <summary>
        /// 错误消息
        /// </summary>
        [DataMember]
        public string Message { get; set; }

        /// <summary>
        /// 异常
        /// </summary>
        [DataMember]
        public Exception Exception { get; set; }
    }

    [DataContract]
    public class ResponseModel<T> : ResponseModel
    {
        /// <summary>
        /// 数据
        /// </summary>
        [DataMember]
        public T Data { get; set; }
    }

    [DataContract]
    public class ResponseModel<T, T2> : ResponseModel<T>
    {
        /// <summary>
        /// 数据
        /// </summary>
        [DataMember]
        public T2 Data2 { get; set; }
    }
    
    [DataContract]
    public class ResponseModel<T, T2, T3> : ResponseModel<T, T2>
    {
        /// <summary>
        /// 数据
        /// </summary>
        [DataMember]
        public T3 Data3 { get; set; }
    }

    [DataContract]
    public class ResponseModel<T, T2, T3, T4> : ResponseModel<T, T2, T3>
    {
        /// <summary>
        /// 数据
        /// </summary>
        [DataMember]
        public T4 Data4 { get; set; }
    }

    [DataContract]
    public class ResponseModel<T, T2, T3, T4, T5> : ResponseModel<T, T2, T3, T4>
    {
        /// <summary>
        /// 数据
        /// </summary>
        [DataMember]
        public T5 Data5 { get; set; }
    }
}
