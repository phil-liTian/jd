using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 获取酒局活动分页列表 接口入参
    /// </summary>
    public class GetTastingActListRequest : PageBase
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 组局人ID
        /// </summary>
        public long ActUserID { get; set; }

        /// <summary>
        /// 组局人手机号
        /// </summary>
        public string ActMobile { get; set; }

        /// <summary>
        /// 组局状态
        /// </summary>
        public WineActivityStatus ActStatus { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public string TacID { get; set; }

        /// <summary>
        /// 组局完成时间-开始时间
        /// </summary>
        public DateTime? ComposedTimeStart { get; set; }

        /// <summary>
        /// 组局完成时间-结束时间
        /// </summary>
        public DateTime? ComposedTimeEnd { get; set; }

        #region 主办方相关信息查询
        /// <summary>
        /// 活动主办方类型描述
        /// </summary>
        public TastingActOrganizerType OrganizerType { get; set; }

        /// <summary>
        /// 活动主办方名称
        /// </summary>
        public string OrganizerName { get; set; }

        /// <summary>
        /// 活动主办方手机号
        /// </summary>
        public string OrganizerMobile { get; set; }
        #endregion
    }
}
