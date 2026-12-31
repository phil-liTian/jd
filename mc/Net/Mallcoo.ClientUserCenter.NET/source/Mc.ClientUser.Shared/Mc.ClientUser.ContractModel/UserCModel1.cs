
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ContractModel
{
    /// <summary>
    /// 用户
    /// </summary>
    [DataContract]
    public class UserCModel1
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [DataMember(Name = "id")]
        public long ID { get; set; }
        /// <summary>
        /// 真实姓名
        /// </summary>
        [DataMember(Name = "n")]
        public string Name { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        [DataMember(Name = "nn")]
        public string NickName { get; set; }

        /// <summary>
        /// 头像
        /// </summary>
        [DataMember(Name = "ava")]
        public string Avatar { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        [DataMember(Name = "s")]
        public int Status { get; set; }
        /// <summary>
        /// 商场id
        /// </summary>
        [DataMember(Name = "mid")]
        public long? MallID { get; set; }

        public string Pwd { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        [DataMember(Name = "cn")]
        public string CardNo { get; set; }

        /// <summary>
        /// 会员卡类型ID
        /// </summary>
        [DataMember(Name = "ct")]
        public long CardTypeID { get; set; }
    }
}
