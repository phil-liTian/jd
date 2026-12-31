using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Content.Entity.Sales
{
    /// <summary>
    /// 审核分组
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class SalesAuditGroupItem : IAutoIncr<long>
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 分组名称
        /// </summary>
        public string GroupName { get; set; }
        /// <summary>
        /// 商户列表
        /// </summary>
        public List<long> ShopIdList { get; set; }
        /// <summary>
        /// 商户列表
        /// </summary>
        public List<ShopItem> ShopItemList { get; set; }
        /// <summary>
        /// 后台单商场账号
        /// </summary>
        public List<long> CmsUserIdList { get; set; }
        /// <summary>
        /// 后台单商场账号
        /// </summary>
        public List<GroupCmsUserItem> CmsUserItemList { get; set; }
        /// <summary>
        /// 状态【-1、删除；0、冻结；1、正常】
        /// </summary>
        public int Status {  get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人（上传者）
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        ///  修改人ID 
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

    }

    public class GroupCmsUserItem
    {
        public long CMSUserID { get; set; }
        public string CMSUserName { get; set; }
    }
    public class ShopItem
    {
        public long ShopID { get; set; }
        public string ShopName { get; set; }
    }
}
