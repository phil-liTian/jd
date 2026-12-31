using ShoppingMall.CMS.BusinessModel.ExcelModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    /// <summary>
    /// 获取品鉴会活动用户参与记录分页列表 导出ExcelModel
    /// </summary>
    public class GetTastingActExcelModel : ExcelModelBase
    {
        /// <summary>
        /// 组局人ID
        /// </summary>
        [ExcelField("组局人UID", 0)]
        public long UID { get; set; }

        /// <summary>
        /// 组局人昵称
        /// </summary>
        [ExcelField("组局人昵称", 1)]
        public string NickName { get; set; }

        /// <summary>
        /// 组局人手机号
        /// </summary>
        [ExcelField("组局人手机号", 2)]
        public string Mobile { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        [ExcelField("活动ID", 3)]
        public string TaID { get; set; }

        #region 活动配置信息
        /// <summary>
        /// 活动主办方类型描述
        /// </summary>
        [ExcelField("活动主办方类型", 4)]
        public string OrganizerTypeDesc { get; set; }

        /// <summary>
        /// 活动主办方名称
        /// </summary>
        [ExcelField("主办方名称", 5)]
        public string OrganizerName { get; set; }

        /// <summary>
        /// 联系人手机号
        /// </summary>
        [ExcelField("主办方手机号", 6)]
        public string OrganizerMobile { get; set; }
        #endregion

        /// <summary>
        /// 活动状态
        /// </summary>
        [ExcelField("组局状态", 7)]
        public string ActStatusDesc { get; set; }

        /// <summary>
        /// 酒局时间描述
        /// </summary>
        [ExcelField("组局时间", 8)]
        public string ActivityTimeDesc { get; set; }

        /// <summary>
        /// 酒局位置描述
        /// </summary>
        [ExcelField("组局地点", 9)]
        public string LocationDesc { get; set; }

        /// <summary>
        /// 酒局完成时间描述
        /// </summary>
        [ExcelField("组局完成时间", 10)]
        public string ComposedTimeDesc { get; set; }

        /// <summary>
        /// 参与人总数量
        /// </summary>
        [ExcelField("已参与人数量", 11)]
        public int ParticipantCount { get; set; }

        /// <summary>
        /// 参与人
        /// </summary>
        [ExcelField("参与人", 12)]
        public string ParticipantDesc { get; set; }
    }
}
