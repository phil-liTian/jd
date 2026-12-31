using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    [BsonIgnoreExtraElements]
    public class UserCardPageItem : BasePageItem
    {
        /// <summary>
        /// 会员卡样式（1大图、2小图标）
        /// </summary>
        public int UserCardStyle { get; set; }
        public UserCardPageItem()
        {
            PageAsse = PageAsse.UC_UserCard;
        }
    }
}
