using Mc.MallService.ContractModel.Pojo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel.DTO
{
    /// <summary>
    /// 商家配置信息
    /// </summary>
    [DataContract]
    public class ShopConfigDTO
    {
        /// <summary>
        /// 商家ID
        /// </summary>
        [DataMember(Name = "shopId")]
        public long ShopId { get; set; }

        /// <summary>
        /// 主数据系统项目id
        /// </summary>
        [DataMember(Name = "mallId")]
        public long MallId { get; set; }

        /// <summary>
        /// 核销口令(不可重复,字母加数字，最多12个)
        /// </summary>
        [DataMember(Name = "passwordForVerify")]
        public string PasswordForVerify { get; set; }

        /// <summary>
        /// 是否开启评论
        /// </summary>
        [DataMember(Name = "isComment")]
        public bool IsComment { get; set; }

        /// <summary>
        /// 微信转发
        /// </summary>
        [DataMember(Name = "weixinRelay")]
        public WeixinRelay WeixinRelay { get; set; }
    }
}
