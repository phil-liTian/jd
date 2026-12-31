using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Response
{
    /// <summary>
    /// 员工开单作业活动返回参数
    /// </summary>
    public class GetStaffLaXinActInfoModel
    {
        /// <summary>
        /// 总分享数量（邀请）
        /// </summary>
        public int ShareCount { get; set; }

        /// <summary>
        /// 剩余数量
        /// </summary>
        public int RemainCount { get; set; }

        /// <summary>
        /// 是否可以邀请
        /// </summary>
        public bool CanInvite { get; set; }

        /// <summary>
        /// 按钮描述
        /// </summary>
        public string BtnDesc { get; set; }
    }
}
