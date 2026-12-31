using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity.PageBuild
{
    [BsonIgnoreExtraElements]
    public class RowHtml: BasePageItem
    {
        public long PageID { get; set; }
        public long rowID { get; set; }
        public string HtmlCode { get; set; }
    }
}
