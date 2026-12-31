using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Group
{
    /// <summary>
    /// 集团导入项目商品记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class GroupImportMallProductRecord:BaseEntity,Repository.IEntity.IAutoIncr<long>
    {
        public GroupImportMallProductRecord()
        {
            ExecuteTime=DateTime.Now;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            ImportProductIDList=new List<long>();
        }

        public GroupImportMallProductRecord(long groupID, long mallID, long channelID, List<long> categoryIdList, List<long> productIDList)
            :this()
        {
            GroupID = groupID;
            MallID = mallID;
            ChannelID = channelID;
            CategoryIdList = categoryIdList;
            ProductIDList = productIDList;
        }



        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 渠道ID
        /// </summary>
        public long ChannelID { get; set; }

        /// <summary>
        /// 分类
        /// </summary>
        public List<long> CategoryIdList { get; set; }

        /// <summary>
        /// 商品id集合
        /// </summary>
        public List<long> ProductIDList { get; set; }

        /// <summary>
        /// 已导入商品集合
        /// </summary>
        public List<long> ImportProductIDList { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int ExecuteCount { get; set; }

        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExecuteTime { get; set; }

        /// <summary>
        /// 执行状态 
        /// </summary>
        public ExecuteStatusEnum ExecuteStatus { get; set; }

        /// <summary>
        /// 任务执行描述
        /// </summary>
        public string Msg { get; set; }




    }
}
