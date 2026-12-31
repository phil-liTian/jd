using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity.PageBuild
{
    [BsonIgnoreExtraElements]
    public class RowDraft : Row, IDraft
    {
    }
}
