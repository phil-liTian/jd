using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Models
{
    /// <summary>
    /// 检查对应的用户是否已做过授权
    /// </summary>
    public class CheckIsUserAuthoredCModel
    {
        /// <summary>
        /// 第三方开发者logo
        /// </summary>
        public string DevLogo { get; set; }
        /// <summary>
        /// 开发者名称
        /// </summary>
        public string DevName { get; set; }
        /// <summary>
        /// 用户在当前【开发者账号+项目（集团）】下的唯一标识(相当于用户ID)
        /// </summary>
        public string OpenUserID { get; set; }
        /// <summary>
        /// 临时票据
        /// </summary>
        public string Ticket { get; set; }
        /// <summary>
        /// 是否已经授权
        /// </summary>
        public bool IsAuth { get; set; }
    }
    
    public class CheckIsUserAuthoredResponse : ResponseModel<CheckIsUserAuthoredCModel>
    {

    }
}