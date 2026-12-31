using Mc.CardVoucher.Enum;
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
    /// 返回结果
    /// </summary>
    [DataContract]
    public class Result : ResponseModel<Enum.Code>
    {
        /// <summary>
        /// 返回代码
        /// </summary>        
        [DataMember(Name = "code", Order = 0)]
        public override Enum.Code Code { get; set; }

        /// <summary>
        /// 返回描述
        /// </summary>
        [DataMember(Name = "msg", Order = 1)]
        public override string Message { get; set; }

        /// <summary>
        /// 当前条件下数据的数量
        /// </summary>
        [DataMember(Name = "count", Order = 3)]
        public long Count { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public Result()
        {
            Code = Enum.Code.Success;
        }
    }

    /// <summary>
    /// 返回结果
    /// </summary>
    /// <typeparam name="T"></typeparam>
    [DataContract]
    public class Result<T> : Result
    {
        /// <summary>
        /// 返回数据
        /// </summary>
        [DataMember(Name = "data", Order = 2)]
        public T Data { get; set; }

        /// <summary>
        /// 分页信息
        /// </summary>
        [DataMember(Name = "page", Order = 4)]
        public string Page { get; set; }
    }

    /// <summary>
    /// 返回结果
    /// </summary>
    /// <typeparam name="T1"></typeparam>
    /// <typeparam name="T2"></typeparam>
    public class Result<T1, T2> : Result
    {
        /// <summary>
        /// 返回数据
        /// </summary>
        [DataMember(Name = "data", Order = 2)]
        public T1 Data { get; set; }

        /// <summary>
        /// 分页信息
        /// </summary>
        [DataMember(Name = "page", Order = 4)]
        public string Page { get; set; }

        /// <summary>
        /// 返回数据2
        /// </summary>
        [DataMember(Name = "data2", Order = 5)]
        public T2 Data2 { get; set; }
    }

    /// <summary>
    /// 返回结果
    /// </summary>
    /// <typeparam name="T1"></typeparam>
    /// <typeparam name="T2"></typeparam>
    /// <typeparam name="T3"></typeparam>
    public class Result<T1, T2, T3> : Result
    {
        /// <summary>
        /// 返回数据
        /// </summary>
        [DataMember(Name = "data", Order = 2)]
        public T1 Data { get; set; }

        /// <summary>
        /// 分页信息
        /// </summary>
        [DataMember(Name = "page", Order = 4)]
        public string Page { get; set; }

        /// <summary>
        /// 返回数据2
        /// </summary>
        [DataMember(Name = "data2", Order = 5)]
        public T2 Data2 { get; set; }

        /// <summary>
        /// 返回数据3
        /// </summary>
        [DataMember(Name = "data3", Order = 6)]
        public T3 Data3 { get; set; }
    }
}
