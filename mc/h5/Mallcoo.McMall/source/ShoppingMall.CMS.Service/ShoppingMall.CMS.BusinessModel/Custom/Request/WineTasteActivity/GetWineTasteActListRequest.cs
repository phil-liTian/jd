using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 获取品鉴会活动申请记录列表 接口入参
    /// </summary>
    public class GetWineTasteActListRequest : PageBase
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary> 
        /// 活动ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 申请人手机号
        /// </summary>
        public string ApplicantMobile { get; set; }

        /// <summary>
        /// 主办方名称（活动参与经销商名称）
        /// </summary>
        public string Sponsor { get; set; }

        /// <summary>
        /// 主办方名称联系电话
        /// </summary>
        public string Mobile { get; set; }
    }
}
