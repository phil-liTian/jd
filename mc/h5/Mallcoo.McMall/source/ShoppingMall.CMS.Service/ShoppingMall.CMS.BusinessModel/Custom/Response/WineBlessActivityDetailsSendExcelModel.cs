using ShoppingMall.CMS.BusinessModel.ExcelModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    /// <summary>
    /// 发出祝福列表导出 Excel Model
    /// </summary>
    public class WineBlessActivityDetailsSendExcelModel : ExcelModelBase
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
        /// 祝福发起人ID
        /// </summary>
        [ExcelField("发出者ID", 6)]
        public long UID { get; set; }

        /// <summary>
        /// 发起人昵称
        /// </summary>
        [ExcelField("发起人昵称", 7)]
        public string UserName { get; set; }

        /// <summary>
        /// 祝福发起人手机号
        /// </summary>
        [ExcelField("发出者手机号", 8)]
        public string Mobile { get; set; }

        /// <summary>
        /// 祝福发起时间
        /// </summary>
        [ExcelField("发出时间", 9)]
        public string FirstTimeDesc { get; set; }

        /// <summary>
        /// 祝福发起人昵称
        /// </summary>
        [ExcelField("收下者姓名", 10)]
        public string AcceptNickName { get; set; }

        /// <summary>
        /// 祝福语
        /// </summary>
        [ExcelField("祝福语", 11)]
        public string BlessMsg { get; set; }

        /// <summary>
        /// 祝福是否已经被接受
        /// </summary>
        [ExcelField("是否收下", 12)]
        public string IsAccetpBlessDesc { get; set; }

        /// <summary>
        /// 祝福接受人昵称
        /// </summary>
        [ExcelField("收下者昵称", 13)]
        public string AcceptUserName { get; set; }

        /// <summary>
        /// 祝福接受人ID
        /// </summary>
        [ExcelField("收下者ID", 14)]
        public long AcceptUID { get; set; }

        /// <summary>
        /// 祝福接受人手机号
        /// </summary>
        [ExcelField("收下者手机号", 15)]
        public string AcceptMobile { get; set; }

        /// <summary>
        /// 祝福收下时间
        /// </summary>
        [ExcelField("收下时间", 16)]
        public string FirstAcceptTimeDesc { get; set; }

        /// <summary>
        /// 祝福发起人是否获得券
        /// </summary>
        [ExcelField("是否获得券", 17)]
        public string IsGetCouponDesc { get; set; }
    }
}
