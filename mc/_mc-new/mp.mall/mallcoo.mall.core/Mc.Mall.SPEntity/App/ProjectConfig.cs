
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Mc.Mall.Enum;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 集团商场（商场集团关系表）信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ProjectConfig : IAutoIncr<long>
    {  
        /// <summary>
        /// 唯一标示ID 与ProjectType值相等
        /// </summary>
       [BsonId]
        public long ID { get; set; }
   
        /// <summary>
        /// 集团名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// App名称拼音
        /// </summary>
        //public string PinYin { get; set; }

        /// <summary>
        /// App Logo
        /// </summary>
        //public string Logo { get; set; }

        /// <summary>
        /// 关联商场/商家ID列表
        /// </summary>
        public List<long> IDList { get; set; }
        /// <summary>
        /// 是否集团会员（会员集团通用）
        /// </summary>
        public bool IsGroupMember { get; set; }
        /// <summary>
        /// 是否集团积分（积分集团通用）
        /// </summary>
        public bool IsGroupBonus { get; set; }

        public Status Status { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// App类别 商场、商家、猫酷
        /// </summary>
        //public AppCategory Category { get; set; }


        /// <summary>
        /// App配置信息 构造函数
        /// </summary>
        public ProjectConfig()
        {
            IDList = new List<long>();
            CreateTime = UpdateTime = DateTime.Now;
            Status = Status.Normal;
            //Category = AppCategory.MallApp;
            IsGroupMember = false;
            IsGroupBonus = false;
        }
    }
}
