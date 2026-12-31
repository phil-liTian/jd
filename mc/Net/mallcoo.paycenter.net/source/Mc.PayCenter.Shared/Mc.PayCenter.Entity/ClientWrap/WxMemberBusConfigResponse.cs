using System.Collections.Generic;

namespace Mc.PayCenter.Entity
{
    public class WxMemberBusConfigResponse
    {
        /// <summary>
        /// 是否开启待补录积分提醒
        /// </summary>
        public bool IsWaitRecordBonusRemind { get; set; }
        /// <summary>
        /// 提示页面配置
        /// </summary>
        public List<int> BonusRemindPageList { get; set; }
        /// <summary>
        /// 弹窗图片
        /// </summary>
        public string BonusRemindPopupPhoto { get; set; }
        /// <summary>
        /// 是否开启车辆自动入场
        /// </summary>
        public bool IsAdmission { get; set; }
    }
}
