using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class OneClickUpgradeMiniAppRequest
    {
        /// <summary>
        /// 小程序的ID列表
        /// </summary>
        public List<SubmitExpEntity> AppArray { get; set; }
    }
}