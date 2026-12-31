using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models.Params.LiteApp
{
    public class ResetUserPrivacyRequest
    {
        public List<ResetUserPrivacyEntity> AppArray { get; set; }
    }

    public class ResetUserPrivacyEntity
    {
        public string AppId { get; set; }
        public long MiniAppId { get; set; }
    }
}