using ShoppingMall.CMS.BusinessModel.ExcelModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    /// <summary>
    /// 收下祝福列表导出 Excel Model
    /// </summary>
    public class WineBlessActivityDetailsAcceptExcelModel : ExcelModelBase
    {
        /// <summary>
        /// 活动期数标识
        /// </summary>
        [ExcelField("活动期数", 0)]
        public string ActConfigRoundNo { get; set; }

        /// <summary>
        /// 活动开始时间
        /// </summary>
        [ExcelField("活动开始时间", 1)]
        public string ActStartTimeDesc { get; set; }

        /// <summary>
        /// 活动结束时间
        /// </summary>
        [ExcelField("活动结束时间", 2)]
        public string ActEndTimeDesc { get; set; }

        /// <summary>
        /// 活动状态
        /// </summary>
        [ExcelField("活动状态", 3)]
        public string ActStatus { get; set; }

        /// <summary>
        /// 单人领券上限
        /// </summary>
        [ExcelField("单人领券上限", 4)]
        public int UserLimitCount { get; set; }

        /// <summary>
        /// 主键
        /// </summary>
        [ExcelField("编号", 5)]
        public string ID { get; set; }

        /// <summary>
        /// 祝福发起时间
        /// </summary>
        [ExcelField("发出时间", 6)]
        public string FirstTimeDesc { get; set; }

        /// <summary>
        /// 祝福发起人昵称
        /// </summary>
        [ExcelField("发出者姓名", 7)]
        public string NickName { get; set; }

        /// <summary>
        /// 祝福语
        /// </summary>
        [ExcelField("祝福语", 8)]
        public string BlessMsg { get; set; }

        /// <summary>
        /// 祝福发起人ID
        /// </summary>
        [ExcelField("发出者ID", 9)]
        public long UID { get; set; }

        /// <summary>
        /// 祝福发起人手机号
        /// </summary>
        [ExcelField("发出者手机号", 10)]
        public string Mobile { get; set; }

        /// <summary>
        /// 祝福首次收下时间
        /// </summary>
        [ExcelField("收下时间", 11)]
        public string FirstAcceptTimeDesc { get; set; }

        /// <summary>
        /// 祝福接受人是否获得券
        /// </summary>
        [ExcelField("是否获得券", 12)]
        public string IsAcceptBlessDesc { get; set; }
    }
}
