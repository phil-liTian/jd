using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    /// <summary>
    /// 廿享卡会员信息
    /// </summary>
   public  class XTDBankMemberModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long  UserID { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        public GenderType? Gender  { get; set; }
        /// <summary>
        /// 生日
        /// </summary>

        public DateTime? Birthday { get; set; }
        /// <summary>
        /// 婚姻状况
        /// </summary>
        public Marital? Marital { get; set; }
        /// <summary>
        /// 建行卡号
        /// </summary>
        public string Remark4 { get; set; }
        /// <summary>
        /// 验证状态   
        /// 0——代表用户有MUSE新天地卡并且手机号跟预留的手机号一致；
        /// 1——代表用户有MUSE新天地卡但手机号跟预留的手机号不一致；
        /// 2——代表用户没有绑卡或者用户没有MUSE新天地卡
        /// ""空表示没有验证
        /// </summary>
        public string VerifyStatus { get; set; }
    }
}
