using ShoppingMall.CMS.BusinessModel.ExcelModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    /// <summary>
    /// 获取品鉴会活动申请记录Excel实体
    /// </summary>
    public class GetWineTasteActExcelModel : ExcelModelBase
    {
        /// <summary> 
        /// 主键Id
        /// </summary>
        [ExcelField("活动申请ID", 0)]
        public string ID { get; set; }

        /// <summary>
        /// 申请人
        /// </summary>
        [ExcelField("申请人", 1)]
        public string Applicant { get; set; }

        /// <summary>
        /// 申请人手机号
        /// </summary>
        [ExcelField("申请人手机号", 2)]
        public string ApplicantMobile { get; set; }

        /// <summary>
        /// 主办方名称（活动参与经销商名称）
        /// </summary>
        [ExcelField("活动参与经销商名称", 3)]
        public string Sponsor { get; set; }

        /// <summary>
        /// 主办方联系人
        /// </summary>
        [ExcelField("联系人姓名", 4)]
        public string Contacts { get; set; }

        /// <summary>
        /// 主办方名称联系电话
        /// </summary>
        [ExcelField("联系人手机号", 5)]
        public string Mobile { get; set; }

        /// <summary>
        /// 参数人数
        /// </summary>
        [ExcelField("参与人数", 6)]
        public int ParticipantsNbr { get; set; }

        /// <summary>
        ///  品鉴会酒桌数
        /// </summary>
        [ExcelField("酒桌数", 7)]
        public int DeskNbr { get; set; }

        /// <summary>
        /// 活动时间
        /// </summary>
        [ExcelField("品鉴会开始时间", 8)]
        public DateTime ActTime { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        [ExcelField("提交时间", 9)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [ExcelField("最后编辑时间", 10)]
        public DateTime UpdateTime { get; set; }
    }
}
