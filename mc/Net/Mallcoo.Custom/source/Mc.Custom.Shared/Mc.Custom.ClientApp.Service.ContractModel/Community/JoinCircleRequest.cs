using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Community
{
    /// <summary>
    /// 加入圈子的请求体
    /// </summary>
    public class JoinCircleRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 圈子ID
        /// </summary>
        public long CircleID { get; set; }
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID},CircleID:{CircleID},UID:{UID}";
        }
    }
    /// <summary>
    /// 领取圈子券
    /// </summary>
    public class CollectCircleCouponRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 圈子ID
        /// </summary>
        public long CircleID { get; set; }
        /// <summary>
        /// 投放ID
        /// </summary>
        public long PutID { get; set; }
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }
    }
    /// <summary>
    /// 领取圈子券的返回体
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public class CollectCircleCouponResponse<TData> : ResponseModel<TData>
    {
        /// <summary>
        /// 券的剩余量
        /// </summary>
        [DataMember(Name = "RemainCount")]
        public long RemainCount { get; set; } = 0;
    }
    /// <summary>
    /// 退出圈子的请求体
    /// </summary>
    public class SecedeCircleRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 圈子ID
        /// </summary>
        public long CircleID { get; set; }
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID},CircleID:{CircleID},UID:{UID}";
        }
    }
}
