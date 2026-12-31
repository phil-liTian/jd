using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Areas.API.Model.DTO
{
    public class ChangeUserInfoRequest: BaseRequest
    {
        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActivityID { get; set; }



    }
}