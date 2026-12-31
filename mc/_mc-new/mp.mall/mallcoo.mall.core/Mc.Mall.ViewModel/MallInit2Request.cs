using Raven.Rpc.IContractModel;
using System;
using System.Runtime.Serialization;

namespace Mc.Mall.ViewModel
{
    [DataContract]
    public class MallInit2Request : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        [DataMember(Name = "mallId")]
        public long MallID { get; set; }
        /// <summary>
        /// 操作人用户名
        /// </summary>
        [DataMember(Name = "userName")]
        public string UserName { get; set; }
        /// <summary>
        /// 操作人用户ID
        /// </summary>
        [DataMember(Name = "userId")]
        public long UserID { get; set; }
        /// <summary>
        /// CRM类型
        /// </summary>
        [DataMember(Name = "crmType")]
        public int CRMType { get; set; }
        /// <summary>
        /// 是否测试商场
        /// </summary>
        [DataMember(Name = "isTest")]
        public bool IsTest { get; set; }
    }
}
