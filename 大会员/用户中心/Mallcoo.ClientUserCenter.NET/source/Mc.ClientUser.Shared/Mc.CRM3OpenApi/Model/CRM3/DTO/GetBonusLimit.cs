using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    /// <summary>
    /// 积分超上限查询，mp后台待处理事项使用 入参
    /// </summary>
    public class GetBonusLimitRequest:BaseRequest
    {
        public long projectId { get; set; }

        public GetBonusLimitRequest()
        {
        }
    }

    /// <summary>
    ///  积分超上限查询，mp后台待处理事项使用 出参
    /// </summary>
    public class GetBonusLimitResponse
    {
        /// <summary>
        /// 超上限积分处理方式：0代表消费积分积0分，其他积分直接驳回，1代表进超上限积分审核列表
        /// </summary>
        public int bonusLimitSetting;

        /// <summary>
        /// 积分超上限待审核行数
        /// </summary>
        public long bonusLimitCount;

        /// <summary>
        /// 重定向地址
        /// </summary>
        public string redirectUrl;

        public GetBonusLimitResponse()
        {
        }
    }
}
