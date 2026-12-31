using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel.CPT
{
    /// <summary>
    ///  开普勒 -   获取售后申请原因列表
    /// </summary>
    public class CPT_GetSaleReasonBModel
    {
       public string ApplyReasonName { get; set; }

        public int ApplyReasonId { get; set; }

        public bool NeedUploadPic { get; set; }
    }
}
