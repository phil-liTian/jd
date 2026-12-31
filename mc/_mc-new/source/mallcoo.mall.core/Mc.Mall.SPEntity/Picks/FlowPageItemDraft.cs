using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 瀑布流组件
    /// </summary>
    [BsonIgnoreExtraElements]
    public class FlowPageItemDraft : FlowPageItem, IDraft
    {
        public FlowPageItemDraft()
        {

        }
        public FlowPageItemDraft(PageAsse t)
            : base(t)
        {

        }
    }
}
