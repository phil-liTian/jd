using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using Mc.Mall.Enum;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.HGY
{
    /// <summary>
    /// 自定义会员权益——花果园购物中心
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class HGYCustomMemberRights : LBaseMPEntity
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 列表显示图片
        /// </summary>
        public string TitleImage { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; } = Status.Normal;

        /// <summary>
        /// 可作用到的会员卡
        /// long :key(会员卡等级id)
        /// string :value(会员卡等级名称)
        /// </summary>
        public Dictionary<string, long> SubCategoryIDs { get; set; } = new Dictionary<string, long>();

        /// <summary>
        /// 是否使用外部页面
        /// </summary>
        public bool IsOuterLink { get; set; }
        /// <summary>
        /// 外部页面地址
        /// </summary>
        public string OuterLinkUrl { get; set; }


        /// <summary>
        /// 富文本内容
        /// </summary>
        public string Content { get; set; }
        
    }
}
