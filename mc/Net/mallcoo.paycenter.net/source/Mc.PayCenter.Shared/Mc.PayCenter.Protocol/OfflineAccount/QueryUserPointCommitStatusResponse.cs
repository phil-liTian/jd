using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 查询用户积分提交状态返回参数
    /// </summary>
    public class QueryUserPointCommitStatusResponse
    {
        /// <summary>
        /// 是否有待提交积分
        /// </summary>
        public bool IsHasPendingPoint { get; set; }

        /// <summary>
        /// 弹窗图片
        /// </summary>
        public string BonusRemindPopupPhoto { get; set; }
    }
}
