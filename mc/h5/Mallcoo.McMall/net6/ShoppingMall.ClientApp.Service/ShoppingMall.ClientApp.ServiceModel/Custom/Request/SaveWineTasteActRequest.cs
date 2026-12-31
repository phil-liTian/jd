using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 保存品鉴活动申请
    /// </summary>
    public class SaveWineTasteActRequest: RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 主办方名称联系电话
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 活动时间
        /// </summary>
        public string ActTime { get; set; }

        /// <summary>
        ///  品鉴会酒桌数
        /// </summary>
        public int DeskNbr { get; set; }

        /// <summary>
        /// 参数人数
        /// </summary>
        public int ParticipantsNbr { get; set; }

        /// <summary>
        /// 申请人
        /// </summary>
        public string Applicant { get; set; }

        /// <summary>
        /// 活动编号  更新数据时传递
        /// </summary>
        public string ActID { get; set; }
    }
}
