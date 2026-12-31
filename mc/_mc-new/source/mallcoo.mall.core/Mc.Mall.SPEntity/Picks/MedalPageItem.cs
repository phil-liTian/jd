using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 勋章
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MedalPageItem : BasePageItem
    {

        /// <summary>
        /// 勋章构造
        /// </summary>
        public MedalPageItem()
        {
            PageAsse = Enum.PageAsse.Medal;
        }
    }
}
