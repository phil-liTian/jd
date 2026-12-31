using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.ERP
{
    /// <summary>
    /// 邮寄单、寄存单、转库单、出库单、转赠状态变更通知电商任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CustomOrderStatusTask: Repository.IEntity.IAutoIncr<long>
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
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 定制单ID
        /// </summary>
        public long COrderID { get; set; }

        /// <summary>
        /// 单据类型【1、邮寄单；2、寄存单；3、转库单；4、出库单；5、转赠；6、转赠取消】
        /// </summary>
        public int BillType { get; set; }

        /// <summary>
        /// 更改前状态
        /// </summary>
        public int BeforeChangeStatus { get; set; }

        /// <summary>
        /// 更改状态
        /// </summary>
        public int ChangeStatus { get; set; }

        /// <summary>
        /// 执行状态【1、排队中；2、处理中；3、处理成功；4、处理失败】
        /// </summary>
        public CustomOrderStatusTaskStatus ExecuteStatus { get; set; }

        /// <summary>
        /// 处理内容
        /// </summary>
        public string ExecuteContent { get; set; }

        /// <summary>
        /// 总共可执行次数
        /// </summary>
        public int ExecuteTotalCount { get; set; }

        /// <summary>
        /// 剩余可执行次数
        /// </summary>
        public int ExecuteRemainCount { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ExecuteTime { get; set; }

        public CustomOrderStatusTask() {
            CreateTime = DateTime.Now;
            ExecuteTotalCount = 3;
            ExecuteRemainCount = 3;
            ExecuteStatus = CustomOrderStatusTaskStatus.Queue;
        }
    }
}
