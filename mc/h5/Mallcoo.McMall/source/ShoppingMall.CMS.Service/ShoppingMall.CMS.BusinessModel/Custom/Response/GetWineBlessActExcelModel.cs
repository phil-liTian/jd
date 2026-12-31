using ShoppingMall.CMS.BusinessModel.ExcelModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    /// <summary>
    /// 敬酒送祝福导出Excel Model
    /// </summary>
    public class GetWineBlessActExcelModel : ExcelModelBase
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
        [ExcelField("活动结束时间", 3)]
        public string ActStatus { get; set; }

        /// <summary>
        /// 单人领券上限
        /// </summary>
        [ExcelField("单人领券上限", 4)]
        public int UserLimitCount { get; set; }

        /// <summary>
        /// 发起人ID
        /// </summary>
        [ExcelField("发起人用户ID", 5)]
        public long UID { get; set; }

        /// <summary>
        /// 发起人昵称
        /// </summary>
        [ExcelField("发起人姓名", 6)]
        public string NickName { get; set; }

        /// <summary>
        /// 发起人手机号
        /// </summary>
        [ExcelField("发起人手机号", 7)]
        public string Mobile { get; set; }

        /// <summary>
        ///发起人身份。普通用户、分享官
        /// </summary>
        [ExcelField("发起人身份", 8)]
        public string Distributor { get; set; }

        /// <summary>
        /// 首次发起时间
        /// </summary>
        [ExcelField("首次祝福发起时间", 9)]
        public DateTime FirstTimeDesc { get; set; }

        /// <summary>
        /// 获得券数量
        /// </summary>
        [ExcelField("当前获得券数量", 10)]
        public int GetCouponSum { get; set; }

        /// <summary>
        /// 祝福榜排序
        /// </summary>
        [ExcelField("当前榜单排名", 11)]
        public int BlessSortNum { get; set; }

        /// <summary>
        /// 接受祝福总数
        /// </summary>
        [ExcelField("当前祝福成功数量", 12)]
        public int AcceptSum { get; set; }
    }
}
