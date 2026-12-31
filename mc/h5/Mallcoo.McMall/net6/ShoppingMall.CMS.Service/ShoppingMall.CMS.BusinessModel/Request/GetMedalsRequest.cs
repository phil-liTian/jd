using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Request
{
    /// <summary>
    /// 获取勋章 列表接口入参
    /// </summary>
    public class GetMedalsRequest: PageBase
    {

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 活动类型
        /// </summary>
        public MemberActivityType ActivityType { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? BeginTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 是否上线： true|已上线，false|已下线
        /// </summary>
        public bool? IsOnline { get; set; }

        public GetMedalsRequest() {
            ActivityType = MemberActivityType.Medal;
        }

    }
}
