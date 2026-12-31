using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Custom.MP.WebSite.Util.BI
{
    public class GetTagsResp
    {
        public List<DefaultTagModel> defaultTags { get; set; }

        public List<Segment> customeTags { get; set; }

        public List<HandTagModel> handTag { get; set; }

        public bool IsOpenSyncTags { get; set; }
    }

    public class DefaultTagModel
    {
        public long tagID { get; set; }

        public long projectID { get; set; }

        public long defaultGroupID { get; set; }

        public string defaultGroup { get; set; }

        public long defaultCategoryID { get; set; }

        public string defaultCategory { get; set; }

        public string tagName { get; set; }

        public int count { get; set; }

        public string showName { get; set; }
    }

    public class HandTagModel
    {
        public int tagID { get; set; }

        public string tagName { get; set; }

        public string desc { get; set; }

        public int count { get; set; }
    }
}