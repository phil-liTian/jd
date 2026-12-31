using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.MemberQuest
{
    /// <summary>
    /// 付费会员权益信息 - MemberPro库
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MemberPlusPrivilege : IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }
        public long MallID { get; set; }
        public int Status { get; set; }
        public bool Del { get; set; }
        public DateTime CreateTime { get; set; }
        public long CreatorID { get; set; }
        public string Creator { get; set; }
        public DateTime UpdateTime { get; set; }
        public long UpdatorID { get; set; }
        public string Updator { get; set; }
        public string Name { get; set; }
        public string SubName { get; set; }
        public int Rank { get; set; }
        public string Photo { get; set; }
        public int PrivilegeType { get; set; }
        public int PageType { get; set; }
        public string Content { get; set; }
        public string ThirdPageUrl { get; set; }
        public bool ProgressBarVisible { get; set; }
        public int ProgressBarCount { get; set; }
        public bool BottomMenuVisible { get; set; }
        public string BottomMenuName { get; set; }
        public string BottomMenuUrl { get; set; }
        public object AutoMarketingRules { get; set; }
        public string SupportCardList { get; set; }
    }
}
