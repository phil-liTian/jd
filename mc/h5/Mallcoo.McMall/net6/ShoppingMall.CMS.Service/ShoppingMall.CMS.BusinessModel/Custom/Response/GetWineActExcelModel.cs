using ShoppingMall.CMS.BusinessModel.ExcelModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    /// <summary>
    /// 获取酒局活动分页列表 导出ExcelModel
    /// </summary>
    public class GetWineActExcelModel : ExcelModelBase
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
        /// 活动批次号
        /// </summary>
        [ExcelField("活动批次号", 3)]
        public string ActNo { get; set; }

        /// <summary>
        /// 活动状态
        /// </summary>
        [ExcelField("组局状态", 4)]
        public string ActStatusDesc { get; set; }

        /// <summary>
        /// 酒局时间描述
        /// </summary>
        [ExcelField("组局时间", 5)]
        public string ActivityTimeDesc { get; set; }

        /// <summary>
        /// 酒局位置描述
        /// </summary>
        [ExcelField("组局地点", 6)]
        public string LocationDesc { get; set; }

        /// <summary>
        /// 酒局完成时间描述
        /// </summary>
        [ExcelField("组局完成时间", 7)]
        public string ComposedTimeDesc { get; set; }

        /// <summary>
        /// 参与人总数量
        /// </summary>
        [ExcelField("已参与人数量", 8)]
        public int ParticipantCount { get; set; }

        /// <summary>
        /// 参与人
        /// </summary>
        [ExcelField("参与人", 9)]
        public string ParticipantDesc { get; set; }
    }
}
