using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 提交关联工单返回参数
    /// </summary>
    public class SubmitRelateOrderResponse : ResponseModel<SubmitRelateApplyModel>
    {

    }

    public class SubmitRelateApplyModel
    {
        /// <summary>
        /// 是否提交成功
        /// </summary>
        public bool IsSuccess { get; set; }
    }
}