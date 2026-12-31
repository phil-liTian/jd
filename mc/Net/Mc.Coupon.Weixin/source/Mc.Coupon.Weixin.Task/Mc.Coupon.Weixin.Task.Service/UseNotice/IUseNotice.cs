using Mc.Coupon.Weixin.Entity;
using Mc.Coupon.Weixin.Entity.Config;
using Mc.Coupon.Weixin.Enum.WxCoupon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.Task.Service.UseNotice
{
    /// <summary>
    /// 核销通知处理接口
    /// </summary>
    public interface IUseNotice
    {
        /// <summary>
        /// 检查通知类别（只处理自己的通知）
        /// </summary>
        /// <param name="noticeType"></param>
        /// <returns></returns>
        bool CheckNoticeType(NoticeType noticeType);

        /// <summary>
        /// 通知
        /// </summary>
        /// <param name="config"></param>
        /// <param name="task"></param>
        /// <returns></returns>
        Task<bool> Notice(UseNoticeConfig config, UseNoticeTask task);
    }
}
