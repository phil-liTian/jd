using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Response
{
    /// <summary>
    /// 获取活动信息
    /// </summary>
    public class GetTasteActInfoModel
    {
        /// <summary>
        /// 活动编号
        /// </summary>
        public string ActID { get; set; }

        /// <summary>
        /// 主办方名称（活动参与经销商名称）
        /// </summary>
        public string Sponsor { get; set; }

        /// <summary>
        /// 主办方名称联系电话
        /// </summary>
        public string Mobile { get; set; }


        /// <summary>
        /// 主办方联系人
        /// </summary>
        public string Contacts { get; set; }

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
    }
}
