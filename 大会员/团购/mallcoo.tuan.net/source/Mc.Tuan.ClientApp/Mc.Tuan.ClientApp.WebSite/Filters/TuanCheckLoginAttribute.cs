using Mc.Mobile.WebSite.Util.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Tuan.ClientApp.WebSite.Filters
{
    public class TuanCheckLoginAttribute: CheckLoginAttribute
    {

        const string TuanSourceId = "4";

        public TuanCheckLoginAttribute():base(businessSourceID: TuanSourceId)
        {

        }
    }
}