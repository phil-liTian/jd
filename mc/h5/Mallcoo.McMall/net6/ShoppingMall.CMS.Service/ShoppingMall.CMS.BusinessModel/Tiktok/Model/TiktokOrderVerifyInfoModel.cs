using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Tiktok.Model
{
    public class TiktokOrderVerifyInfoModel: TiktokOrderVerifyBaseModel
    {
        /// <summary>
        /// 核销时间
        /// </summary>
        public string VerifyTime { get; set; }

        /// <summary>
        /// 核销人
        /// </summary>
        public string VerifyUser { get; set; }

        /// <summary>
        /// 已核销券码
        /// </summary>
        public string VCode { get; set; }
    }
}
