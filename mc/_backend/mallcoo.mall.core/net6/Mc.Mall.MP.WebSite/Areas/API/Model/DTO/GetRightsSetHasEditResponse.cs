using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Mc.Mall.Enum;

namespace Mc.Mall.MP.WebSite.Areas.API.Model.DTO
{
    public class GetRightsSetHasEditResponse : APIResponse<RightsSetParamModel> { }

    public class RightsSetParamModel
    {

        public bool IsHasEdit { get; set; }

        public List<RightsSetParam> List { get; set; }
    }

    public class RightsSetParam
    {

        public long ID { get; set; }

        public string TypeName { get; set; }

        public string RightName { get; set; }

        public string RightTypeName { get; set; }

        public string OrderRecord { get; set; }

        public string Href { get; set; }

        public Status Status { get; set; } = Status.Normal;
    }
}