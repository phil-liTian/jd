using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    /// <summary>
    /// 订单预检查DTO
    /// </summary>
    [DataContract]
    public class OrderPreCheckResponse
    {
        /// <summary>
        /// 是否成功
        /// </summary>
        [DataMember(Name = "IsSucess")]
        public bool IsSucess { get; set; }

        /// <summary>
        /// IsSucess=false时有值，表示错误的Title
        /// </summary>
        [DataMember(Name = "mtitle")]
        public string MessageTitle { get; set; }

        /// <summary>
        /// IsSucess=false时有值，表示错误的Message
        /// </summary>
        [DataMember(Name = "message")]
        public string Message { get; set; }

        /// <summary>
        /// 是否禁止购买
        /// </summary>
        [DataMember(Name = "forbidbuy")]
        public bool ForbidBuy { get; set; }

        /// <summary>
        /// 是否需要开卡
        /// </summary>
        [DataMember(Name = "needopencard")]
        public bool NeedOpenCard { get; set; }

    }
}
