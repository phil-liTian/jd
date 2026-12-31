using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class UndoCodeAuditReuqest
    {
        public List<UndoCodeAuditEntity> AppArray { get; set; }
    }

    public class UndoCodeAuditEntity
    {
        /// <summary>
        /// 小程序的appid
        /// </summary>
        public long MiniAppId { get; set; }

        /// <summary>
        /// 小程序AppId
        /// </summary>
        public string AppId { get; set; }
    }
}