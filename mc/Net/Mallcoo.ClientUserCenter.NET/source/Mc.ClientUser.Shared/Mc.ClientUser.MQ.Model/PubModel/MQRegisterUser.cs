using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MQ.Model
{
    /// <summary>
    /// 用户注册事件
    /// </summary>
    public class MQRegisterUser
    {
        /// <summary>
        ///自增主键-用户ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 项目类型
        /// </summary>
        public long ProjectType { get; set; }
        /// <summary>
        ///// 商场id
        ///// </summary>
        public long MallID { get; set; }
        /// <summary>
        ///手机（登录账号）
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar { get; set; }
        /// <summary>
        /// 手机认证状态
        /// </summary>
        public MobileVerStatus MobileVerStatus { get; set; }
        /// <summary>
        /// 项目版来源UID
        /// </summary>
        public long PPUID { get; set; }
        /// <summary>
        /// 邀请人UID
        /// </summary>
        public long InvitedUID { get; set; }

        /// <summary>
        /// 设备来源
        /// </summary>
        public DataSource? DataSource { get; set; }
        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        public int BusinessSourceID { get; set; }
        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string BusinessSourceData { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
}
