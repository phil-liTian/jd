using Mallcoo.LiteApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class UpdateMiniAppPathMappingRequest
    {
        public long ID { get; set; }

        public string PagePath { get; set; }

        public string BusinessName { get; set; }
    }
}