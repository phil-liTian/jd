using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ViewModel
{
    public class CsTicketUserViewModel
    {
        /// <summary>
        /// 会员卡自增主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 卡ID
        /// </summary>
        public long? CardTypeID { get; set; }
        /// <summary>
        /// 积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 开卡时间
        /// </summary>
        public DateTime ApplyTime { get; set; }
        /// <summary>
        /// 绑卡时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 客户经理账号ID
        /// </summary>
        public long CmsUserID { get; set; }
        /// <summary>
        /// 客户经理账号
        /// </summary>
        public string CmsUserName { get; set; }
        /// <summary>
        /// 真实姓名
        /// </summary>
        public string RealName { get; set; }
    }
}
