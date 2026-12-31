using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 打款验证返回参数
    /// </summary>
    public class SubmitVerifyAmountResponse : ResponseModel<SubmitVerifyAmountModel>
    {

    }

    public class SubmitVerifyAmountModel
    {
        /// <summary>
        /// 是否验证成功
        /// </summary>
        public bool IsVerifySuccess { get; set; }
    }
}