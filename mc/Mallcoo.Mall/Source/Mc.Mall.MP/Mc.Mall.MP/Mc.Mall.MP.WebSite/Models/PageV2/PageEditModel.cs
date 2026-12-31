using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Models.PageV2
{
    public class PageEditModel
    {
        public string pageData { get; set; }

        public string strPageItemList { get; set; }
        public string resListData { get; set; }
        public string rowResListData { get; set; }
        public string bottomResListData { get; set; }
        public string userInfoResListData { get; set; }

        public string htmlListData { get; set; }

        public int isPublish { get; set; }

        public string remark { get; set; }

        public int isValidate { get; set; }

        public string appId { get; set; }

        public long page_Id { get; set; }

        public string buoysysfun { get; set; }

        public long draftBuoyId { get; set; }
    }
}