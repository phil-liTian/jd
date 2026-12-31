using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Other
{
    /// <summary>
    /// 商场数据字典
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MallDataDict : BaseEntity, Repository.IEntity.IAutoIncr<long>
    {

        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 字典类型
        /// </summary>
        public MallDataDictType DictType { get; set; }

        /// <summary>
        /// 内容
        /// </summary>
        public string Content { get; set; }


        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public MallDataDict()
        {
            CreateTime=DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="uname"></param>
        public MallDataDict(long mallID,long uid,string uname)
        {
            MallID = mallID;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
            Creator = uname;
            CreatorID = uid;
            Updator = uname;
            UpdatorID = uid;
        }
    }
}
