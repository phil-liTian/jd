using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.TastingAct.Response
{
    /// <summary>
    /// 酒局活动Model
    /// </summary>
    public class TastingActivitySModel
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public long ID { get; set; }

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
        /// 活动状态
        /// </summary>
        public WineActivityStatus ActStatus { get; set; }

        /// <summary>
        /// 酒局时间
        /// </summary>
        public DateTime ActivityTime { get; set; }

        /// <summary>
        /// 参与人总数量
        /// </summary>
        public int ParticipantCount { get; set; }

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
        public DateTime ComposedTime { get; set; }

        /// <summary>
        /// 合成动画（true：已触发，false：未触发）
        /// </summary>
        public bool ComposedAnimate { get; set; }

        #region Model独有字段
        /// <summary>
        /// 酒局名称（自定义名称）
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 是否为自己组的局（true：是，false：不是）
        /// </summary>
        public bool IsMyWine { get; set; }

        /// <summary>
        /// 是否已点亮过（当前用户是否已经点亮过酒局）（当不是自己组的局时，此字段值有意义）（true：是，false：未点亮）
        /// </summary>
        public bool IsLighten { get; set; }

        /// <summary>
        /// 是否已领券（true：已领券，false：还未领券）
        /// 需要接续在 合成动画 流程后面
        /// </summary>
        public bool GetCoupon { get; set; }
        #endregion


        /// <summary>
        /// 是否已领酒（true：已领酒，false：未领酒）
        /// </summary>
        public bool IsOrder { get; set; }

        /// <summary>
        /// 参与人信息集合
        /// </summary>
        public List<TastingActParticipantSModel> ParticipantList { get; set; }
    }
}
