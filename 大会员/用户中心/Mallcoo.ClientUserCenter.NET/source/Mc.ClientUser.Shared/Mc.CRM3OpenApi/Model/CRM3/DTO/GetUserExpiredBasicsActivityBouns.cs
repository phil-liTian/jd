using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    public class GetUserExpiredBasicsActivityBounsRequest : BaseRequest
    {
        /// <summary>
        /// 项目ID
        /// </summary>
        public long projectId;
        /// <summary>
        /// 用户id;from user id
        /// </summary>
        public long userId;

        /// <summary>
        /// 用户外部编号
        /// </summary>
        public String userRefId;

        /// <summary>
        /// 截止清零时间
        /// </summary>
        public DateTime clearTime;

        /// <summary>
        /// 积分清零计划类型，0或者空代表全部，1代表基础积分，2代表活动清零【非必填】
        /// </summary>
        public int clearPlanType;
        public GetUserExpiredBasicsActivityBounsRequest() { }
    }

    public class GetUserExpiredBasicsActivityBounsDTO
    {
        /// <summary>
        /// 积分清零积分
        /// </summary>
        public double bonus;
        /// <summary>
        /// 积分到期时间（清零时间）
        /// </summary>
        public DateTime clearTime;

        /// <summary>
        /// 积分清零计划类型，1代表基础积分，2代表活动清零
        /// </summary>
        public int clearPlanType;
    }

}
