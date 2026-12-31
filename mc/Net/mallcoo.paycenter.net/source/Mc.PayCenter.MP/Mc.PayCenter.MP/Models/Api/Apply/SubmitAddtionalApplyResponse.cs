using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 增开进件申请返回参数
    /// </summary>
    public class SubmitAddtionalApplyResponse : ResponseModel<SubmitAddtionalApplyModel>
    {

    }

    public class SubmitAddtionalApplyModel
    {
        /// <summary>
        /// 是否提交成功
        /// </summary>
        public bool IsSuccess { get; set; }
    }
}