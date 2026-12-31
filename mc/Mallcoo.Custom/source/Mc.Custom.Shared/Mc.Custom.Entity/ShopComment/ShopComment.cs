using Mc.Custom.Enum.XC;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.ShopComment
{

    /// <summary>
    /// 自定义商户评论
    /// 
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ShopComment : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商户ID 
        /// </summary> /// ///
        public long ShopID { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary> 
        public string ShopName { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public int UID { get; set; }
        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 用户头像
        /// </summary>
        public string UserAvatar { get; set; }

        /// <summary>
        /// 评论内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 评论类型
        /// </summary>
        public int CommentType { get; set; }
        /// <summary>
        /// 评论图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        public bool IsDel { get; set; } = false;

        /// <summary>
        ///记录创建时间  
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

    }


    public class ShopInfo
    {
        //
        // 摘要:
        //     /// 所在楼层 ///
        public string FloorName;

        //
        // 摘要:
        //     /// 铺位号 ///
        public string DoorNo { get; set; }

        //
        // 摘要:
        //     /// 地址 ///
        public string Address { get; set; }

        //
        // 摘要:
        //     /// Logo ///
        public string Logo { get; set; }
        //
        // 摘要:
        //     /// 商户、品牌宣传图片(头图) ///
        public string Photo { get; set; }
        //
        // 摘要:
        //     /// 商户ID ///
        public long ShopID { get; set; }

        //
        // 摘要:
        //     /// 商户名称 ///
        public string ShopName { get; set; }


    }


}
