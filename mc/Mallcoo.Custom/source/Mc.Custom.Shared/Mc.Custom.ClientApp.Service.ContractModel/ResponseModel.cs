using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Mc.Custom.ClientApp.Service.ContractModel
{
    [DataContract]
    public class ResponseModel<TData> : ResponseModel
    {
        /// <summary>
        /// 响应数据
        /// </summary>
        [DataMember(Name = "d")]
        public TData Data { get; set; }

    }

    [DataContract]
    public class PageResponseModel<TData> : ResponseModel<TData>
    {
        /// <summary>
        /// 数据总数量
        /// </summary>
        [DataMember(Name = "c")]
        public long Count { get; set; }
        public PageModel pageModel;

        /// <summary>
        /// 是否是最后一页
        /// 值为null时不确定是不是最后一页
        /// </summary>
        [DataMember(Name = "IsLast")]
        public bool? IsLast
        {
            get
            {
                if (pageModel != null)
                {
                    if (pageModel.PageIndex * pageModel.PageSize >= Count)
                    {
                        return true;
                    }
                    return false;
                }
                else
                {
                    return null;
                }
            }
        }
    }

    /// <summary>
    /// 分页返回基类V2,提供 c:总数，p:分页信息，l:是否最后一页
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    [DataContract]
    public class PageResponseModelV2<TData> : ResponseModel<List<TData>>
    {
        /// <summary>
        /// 数据总数量
        /// </summary>
        [DataMember(Name = "c")]
        public long Count { get; set; }
        /// <summary>
        /// 分页参数
        /// </summary>
        [DataMember(Name = "p")]
        public PageModel PageModel;

        /// <summary>
        /// 是否是最后一页
        /// 值为null时不确定是不是最后一页
        /// </summary>
        [DataMember(Name = "l")]
        public bool? IsLast
        {
            get
            {
                if (PageModel != null)
                {
                    if (PageModel.PageIndex * PageModel.PageSize >= Count)
                    {
                        return true;
                    }
                    return false;
                }
                else
                {
                    return null;
                }
            }
        }
    }

    /// <summary>
    /// 响应基类
    /// </summary>
    [DataContract]
    public class ResponseModel : Raven.Rpc.IContractModel.ResponseModel<int>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public ResponseModel()
        {
            //默认为成功
            Code = 1;
        }
        /// <summary>
        /// 业务执行状态
        /// </summary>
        [DataMember(Name = "m")]
        public override int Code { get; set; }
        /// <summary>
        /// 消息
        /// </summary>
        [DataMember(Name = "e")]
        public override string Message { get; set; }
    }

    public class ReceiveResponse<T>
    {
        /// <summary>
        /// 返回数据
        /// </summary>
        public T d { get; set; }
        /// <summary>
        /// 返回代码
        /// </summary>
        public int m { get; set; }
        /// <summary>
        /// 异常信息
        /// </summary>
        public string e { get; set; }
    }
}
