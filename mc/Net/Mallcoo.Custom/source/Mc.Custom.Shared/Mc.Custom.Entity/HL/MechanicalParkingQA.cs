using Mc.Custom.Enum.GHHL;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.HL
{
    /// <summary>
    /// 恒隆 机械车位 会话
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class MechanicalParkingQA : LIDEntity
    {
        /// <summary>
        /// 机械车位订单编号
        /// </summary>
        [SubDisplayName("工单编号", 0)]
        public string OrderNo { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        [SubDisplayName("用户ID", 1)]
        public string UserID { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        [SubDisplayName("用户昵称", 2)]
        public string NickName { get; set; }

        /// <summary>
        /// 用户头像
        /// </summary>
        public string Avatar { get; set; }

        /// <summary>
        /// 消息内容
        /// </summary>
        [SubDisplayName("消息内容", 3)]
        public string Content { get; set; }

        /// <summary>
        /// 发消息人类型
        /// 0：用户
        /// 1：管理员
        /// 2：操作员
        /// </summary>
        public int ProduceType { get; set; }

        [SubDisplayName("发消息人类型", 4)]
        public string ProduceTypeTxT
        {
            get
            {
                switch (ProduceType)
                {
                    case 0: return "小程序用户";
                    case 1: return "车场管理员";
                    case 2: return "车场操作员";
                }
                return string.Empty;
            }
        }

        /// <summary>
        /// 已读列表，储存已读用户ID
        /// </summary>
        public List<string> ReadList { get; set; }
        ///// <summary>
        ///// 是否已读
        ///// </summary>
        //public bool AdminIsRead { get; set; }
        //public bool OperatorIsRead { get; set; }
        //public bool UserIsRead { get; set; }

        /// <summary>
        /// 记录状态 
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        [SubDisplayName("消息时间", 5)]
        public virtual DateTime CreateTime { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public MechanicalParkingQA()
        {
            CreateTime = DateTime.Now;
        }
    }



}
