using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models.Params.Template
{
    /// <summary>
    /// 查询小程序版本列表
    /// </summary>
    public class GetAliAppVersionListRequest
    {
        public string AppId { get; set; }
        public long miniAppId { get; set;}
    }
}