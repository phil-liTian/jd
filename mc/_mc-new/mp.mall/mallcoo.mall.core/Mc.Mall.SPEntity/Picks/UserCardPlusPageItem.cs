using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 付费会员卡 页面组件
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UserCardPlusPageItem : BasePageItem
    {
        public UserCardPlusPageItem()
        {
            PageAsse = PageAsse.UC_UserCardPlus;
        }
    }
}
