using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    /// <summary>
    /// 获取用户到期的积分 入参
    /// </summary>
    public class GetUserExpiredBounsRequest : BaseRequest
    {
        public long projectId { get; set; }

        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }
        /// <summary>
        /// 截止清零时间
        /// </summary>
        public DateTime? clearTime;

        /// <summary>
        /// 积分清零计划类型，0或者空代表全部，1代表基础积分，2代表活动清零【非必填】
        /// </summary>
        public int? clearPlanType;
        public GetUserExpiredBounsRequest()
        {
        }
    }

    /// <summary>
    /// 获取用户到期的积分 出参
    /// </summary>
    public class UserExpiredBounsDTO
    {
        /// <summary>
        /// 积分清零积分
        /// </summary>
        public decimal bonus;

        /// <summary>
        /// 积分到期时间（清零时间）
        /// </summary>
        public DateTime clearTime;

        /// <summary>
        /// 清零详情
        /// </summary>
        public List<UserExpiredBounsDetilDTO> expiredBounsDetails;

        public UserExpiredBounsDTO()
        {
            expiredBounsDetails = new List<UserExpiredBounsDetilDTO>();
        }
    }

    /// <summary>
    /// 清零详情
    /// </summary>
    public class UserExpiredBounsDetilDTO
    {
        /// <summary>
        /// 积分清零积分
        /// </summary>
        public decimal bonus;
        /// <summary>
        /// 积分到期时间（清零时间）
        /// </summary>
        public DateTime clearTime;
    }
}
