using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 获取寻找活动列表Dto
    /// </summary>
    public class GetMedalsDto
    {
        /// <summary>
        /// 活动Id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 活动开始时间
        /// </summary>
        public DateTime BeginTime { get; set; }

        /// <summary>
        /// 活动结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 规则类型
        /// </summary>
        public MedalRuleType RuleType { get; set; }
        
        /// <summary>
        /// 规则列表
        /// </summary>
        public List<MemberRuleDto> RuleDtos { get; set; }

        /// <summary>
        /// 是否上线： true|已上线，false|已下线
        /// </summary>
        public bool IsOnline { get; set; }

        public GetMedalsDto() {
            RuleDtos = new List<MemberRuleDto>();
        }
    }

}
