using ShoppingMall.CMS.BusinessModel.ExcelModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    /// <summary>
    /// 拉新活动导出
    /// </summary>
    public class StaffLaXinActivityExcelModel: ExcelModelBase
    {
        /// <summary>
        /// 组局人ID
        /// </summary>
        [ExcelField("员工分享官UID", 0)]
        public long UID { get; set; }

        /// <summary>
        /// 组局人昵称
        /// </summary>
        [ExcelField("员工分享官昵称", 1)]
        public string NickName { get; set; }

        /// <summary>
        /// 组局人手机号
        /// </summary>
        [ExcelField("员工分享官手机号", 2)]
        public string Mobile { get; set; }

        /// <summary>
        /// 活动批次号
        /// </summary>
        [ExcelField("活动批次号", 3)]
        public string Batch { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        [ExcelField("状态", 4)]
        public string StatusDesc { get; set; }

        /// <summary>
        /// 开始时间描述
        /// </summary>
        [ExcelField("开始时间", 5)]
        public string StartTimeDesc { get; set; }
        /// <summary>
        /// 结束时间描述
        /// </summary>
        [ExcelField("结束时间", 6)]
        public string EndTimeDesc { get; set; }


        /// <summary>
        /// 完成时间描述
        /// </summary>
        [ExcelField("完成时间", 7)]
        public string ComposedTimeDesc { get; set; }

        /// <summary>
        /// 发展客户总数
        /// </summary>
        [ExcelField("发展客户总数", 8)]
        public int SharedQty { get; set; }

        /// <summary>
        /// 领取奖励人数
        /// </summary>
        [ExcelField("领取奖励", 9)]
        public string ReceivedNbrDesc { get; set; }

        /// <summary>
        /// 未领取奖励人数
        /// </summary>
        [ExcelField("未领取奖励", 10)]
        public string NoReceivedNbrDesc { get; set; }
    }
}
