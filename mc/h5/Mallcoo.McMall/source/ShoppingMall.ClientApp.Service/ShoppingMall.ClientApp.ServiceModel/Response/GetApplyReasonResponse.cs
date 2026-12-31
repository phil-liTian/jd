using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Response
{
    public class GetApplyReasonResponse
    {
        /// <summary>
        /// 退款原因列表
        /// </summary>
       public List<ApplyReason> ApplyReasonList { get; set; }

        public GetApplyReasonResponse()
        {
            this.ApplyReasonList = new List<ApplyReason>();
        }
    }

    /// <summary>
    /// 退款原因
    /// </summary>
    public class ApplyReason
    {
        /// <summary>
        /// 退款原因描述
        /// </summary>
        public string ApplyReasonName { get; set; }

        /// <summary>
        /// 退款原因ID，可空
        /// </summary>
        public int ApplyReasonId { get; set; }

        /// <summary>
        /// 是否需要上传图片
        /// </summary>
        public bool NeedUploadPic { get; set; }
    }
}
