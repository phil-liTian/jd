using Mc.CardVoucher.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Service.ExpiredNotice
{
    public interface IExpiredNotice
    {
        /// <summary>
        /// 调用指定业务系统
        /// </summary>
        /// <param name="task">任务实体</param>
        /// <param name="pic">渠道实体</param>
        /// <returns></returns>
        Task CallBusiness(CouponExpiredNoticeTask task, PutInChannel pic);
    }
}
