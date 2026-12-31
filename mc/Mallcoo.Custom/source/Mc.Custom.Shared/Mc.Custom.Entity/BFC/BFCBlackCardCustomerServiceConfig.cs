using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.BFC
{
    /// <summary>
    /// BFC黑卡客服
    /// </summary>
    public class BFCBlackCardCustomerServiceConfig : LBaseMPEntity
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 客服人员姓名
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 车牌号(弃用)
        /// </summary>
        public List<string> PlateNos { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public List<string> Mobiles { get; set; }
        /// <summary>
        /// 是否整日开启通知
        /// </summary>
        public bool IsAllDayNotify { get; set; }
        /// <summary>
        /// 每日开始时间
        /// </summary>
        public TimeSpan NotifyStartTime { get; set; }
        /// <summary>
        /// 每日结束时间
        /// </summary>
        public TimeSpan NotifyEndTime { get; set; }
        /// <summary>
        /// 状态 0.禁用,1.启用
        /// </summary>
        public int Status { get; set; }

    }

    public class BFCModifyUserAvatar
    {
        public long MallId { get; set; }
        public List<ModifyUserAvatar> UserAvatars { get; set; }
    }
    public class ModifyUserAvatar
    {
        public string Phone { get; set; }
        public string ImageUrl { get; set; }

    }

    public class ModifyUserAvatarLog : LBaseMPEntity
    {
        public string UserName { get; set; }
        public string Phone { get; set; }
        public string ImageUrl { get; set; }
        public string Message { get; set; }

    }
}
