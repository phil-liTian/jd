using Mallcoo.LiteApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    
    public class GetWxMiniAppPathMappingPageModel
    {
        public Pager<GetWxMiniAppPathMappingPageEntity> MiniAppPathMappings { get; set; }
    }

    public class GetWxMiniAppPathMappingPageEntity
    {
        public long ID { get; set; }

        public string PagePath { get; set; }

        public string BusinessName { get; set; }

        public DateTime CreateTime { get; set; }

        public DateTime LastUpdateTime { get; set; }

        public string Creator { get; set; }

        public string Updator { get; set; }
    }


}