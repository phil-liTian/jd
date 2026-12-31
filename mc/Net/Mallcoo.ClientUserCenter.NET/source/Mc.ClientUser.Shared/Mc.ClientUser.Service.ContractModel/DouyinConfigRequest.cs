

using Mc.ClientUser.Entity.MemberCard;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;

namespace Mc.ClientUser.Service.ContractModel
{

    /// <summary>
    /// 获取抖音配置
    /// </summary>
    public class GetDouyinConfigRequest
    {
        /// <summary>
        /// 品牌ID
        /// </summary>
        public string AccountID { get; set; }
    }

}
