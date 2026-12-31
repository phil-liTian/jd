using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 获取品鉴会活动配置列表分页 接口入参
    /// </summary>
    public class GetTastingActConfigListRequest : PageBase
    {
        /// <summary>
        /// 活动ID（主键）
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 主办方名称
        /// </summary>
        public string OrganizerName { get; set; }

        /// <summary>
        /// 联系人手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 主办方类型
        /// </summary>
        public TastingActOrganizerType OrganizerType { get; set; }

        /// <summary>
        /// 活动状态
        /// </summary>
        public TastingActConfigStatus ConfigStatus { get; set; }
    }
}
