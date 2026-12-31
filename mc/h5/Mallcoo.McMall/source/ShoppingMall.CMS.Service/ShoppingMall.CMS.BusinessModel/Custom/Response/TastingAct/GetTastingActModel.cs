using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    /// <summary>
    /// 获取酒局活动分页列表 接口回参
    /// </summary>
    public class GetTastingActModel
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 品鉴会活动ID（TastingActConfig.ID）
        /// </summary>
        public string TacID { get; set; }

        /// <summary>
        /// 组局人ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 组局人昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 组局人头像
        /// </summary>
        public string HeadImg { get; set; }

        /// <summary>
        /// 组局人手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 活动状态
        /// </summary>
        public WineActivityStatus ActStatus { get; set; }

        /// <summary>
        /// 活动状态描述
        /// </summary>
        public string ActStatusDesc { get; set; }

        /// <summary>
        /// 酒局时间
        /// </summary>
        public string ActivityTime { get; set; }

        /// <summary>
        /// 酒局时间描述
        /// </summary>
        public string ActivityTimeDesc { get; set; }

        /// <summary>
        /// 参与人总数量
        /// </summary>
        public int ParticipantCount { get; set; }

        /// <summary>
        /// 酒局位置描述
        /// </summary>
        public string LocationDesc { get; set; }

        /// <summary>
        /// 酒局完成时间描述
        /// </summary>
        public string ComposedTimeDesc { get; set; }

        /// <summary>
        /// 所属省id
        /// </summary>
        public int ProvinceID { get; set; }

        /// <summary>
        /// 所属省份名称
        /// </summary>
        public string Province { get; set; }

        /// <summary>
        /// 所属城市ID
        /// </summary>
        public int CityID { get; set; }

        /// <summary>
        /// 所属城市名称
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 合成时间
        /// </summary>
        public string ComposedTime { get; set; }

        /// <summary>
        /// 合成动画（true：已触发，false：未触发）
        /// </summary>
        public bool ComposedAnimate { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        public string CreateTime { get; set; }

        #region 活动配置信息
        /// <summary>
        /// 活动主办方类型描述
        /// </summary>
        public string OrganizerTypeDesc { get; set; }

        /// <summary>
        /// 活动主办方名称
        /// </summary>
        public string OrganizerName { get; set; }

        /// <summary>
        /// 联系人手机号
        /// </summary>
        public string OrganizerMobile { get; set; }
        #endregion
    }
}
