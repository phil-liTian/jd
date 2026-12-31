using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.HL
{
    public class ParkingOrder: LAPIMallCardAndUserEntity
    {
        /// <summary>
        /// 导出会员卡号
        /// </summary>
        [BsonIgnore]
        [SubDisplayName("会员卡号", 4)]
        public string ExportMallCard { get { return CardNo; } }
        /// <summary>
        /// 导出会员卡号
        /// </summary>
        [BsonIgnore]
        [SubDisplayName("会员手机", 3)]
        public string ExportMobile { get { return Mobile; } }
        /// <summary>
        /// 导出会员卡号
        /// </summary>
        [BsonIgnore]
        [SubDisplayName("会员等级", 5)]
        public string ExportCardName { get { return CardName; } }
        /// <summary>
        /// 导出会员卡号
        /// </summary>
        [BsonIgnore]
        [SubDisplayName("会员名称", 2)]
        public string ExportUserName { get { return UserName; } }
        /// <summary>
        /// 车库编号
        /// </summary>
        [SubDisplayName("车库编号",1)]
        public string ParkingNo { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        [SubDisplayName("订单编号", 0)]
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单状态
        /// 0:未安排操作员
        /// 1:已安排操作员
        /// 2:操作员已接单
        /// 3:操作员已到场
        /// 4:操作员操作结单
        /// 5:管理员后台操作结单
        /// 6:用户评价工单
        /// </summary>
        public int OrderStatus { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        [BsonIgnore]
        [SubDisplayName("订单状态", 0.1)]
        public string txtOrderStatus
        {
            get
            {
                switch (OrderStatus)
                {
                    case 0: return "未安排操作员";
                    case 1: return "已安排操作员";
                    case 2: return "操作员已接单";
                    case 3: return "操作员已到场";
                    case 4: return "操作员操作结单";
                    case 5: return "后台操作结单";
                    case 6: return "用户评价工单";
                }
                return string.Empty;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public List<ParkingOrderLog> Log { get; set; } = new List<ParkingOrderLog>();

        /// <summary>
        /// 指派操作人信息
        /// </summary>
        public OperationInfo Operation { get; set; }

        /// <summary>
        /// 是否指派了操作员
        /// </summary>
        [BsonIgnore]
        [SubDisplayName("是否指派操作员", 6)]
        public bool HasOperation
        {
            get
            {
                if (Operation == null)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
        }

        /// <summary>
        /// 是否产生对话
        /// </summary>
        [SubDisplayName("是否产生会话", 7)]
        public bool HasDialogue { get; set; }

        /// <summary>
        /// 是否有未回复信息 
        /// </summary>
        //[SubDisplayName("是否有未回复", 8)]
        public bool HasNoReply { get; set; }

        /// <summary>
        /// 订单时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        [SubDisplayName("订单时间", 0.2)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 是否有用户评价
        /// </summary>
        public bool HasAppraise { get; set; }

        /// <summary>
        /// 评价时间
        /// </summary>
        public DateTime? AppraiseTime { get; set; }

        /// <summary>
        /// 评价内容
        /// </summary>
        public string AppraiseContent { get; set; }
    }
    /// <summary>
    /// 车场订单操作日志
    /// </summary>
    public class ParkingOrderLog
    {
        /// <summary>
        /// 发生时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ProduceTime { get; set; }
        public string txtProduceTime
        {
            get { return ProduceTime.ToString("yyyy-MM-dd HH:mm:ss"); }
        }
        /// <summary>
        /// 操作人类型
        /// 0：用户
        /// 1：管理员
        /// 2：操作员
        /// </summary>
        public int ProduceMenberType { get; set; }
        /// <summary>
        /// 操作人类型
        /// </summary>
        [BsonIgnore]
        public string txtProduceMenberType
        {
            get
            {
                switch (ProduceMenberType)
                {
                    case 0:
                        return "用户";
                    case 1:
                        return "管理员";
                    case 2:
                        return "操作员";
                }
                return "";
            }
        }

        /// <summary>
        /// 触发人员工编号
        /// 用户则是用户id
        /// 管理员是用户id
        /// </summary>
        public string ProduceMenber { get; set; }
        /// <summary>
        /// 操作人名称
        /// </summary>
        public string ProduceMenberName { get; set; }

        /// <summary>
        /// 订单状态
        /// 0:未安排操作员
        /// 1:已安排操作员
        /// 2:操作员已接单
        /// 3:操作员已到场
        /// 4:操作员操作结单
        /// 5:后台操作结单
        /// 6:用户评价工单
        /// </summary>
        public int OrderStatus { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        [BsonIgnore]
        public string txtOrderStatus
        {
            get
            {
                switch (OrderStatus)
                {
                    case 0: return "未安排操作员";
                    case 1: return "已安排操作员";
                    case 2: return "操作员已接单";
                    case 3: return "操作员已到场";
                    case 4: return "操作员操作结单";
                    case 5: return "后台操作结单";
                    case 6: return "用户评价工单";
                }
                return string.Empty;
            }
        }
        /// <summary>
        /// 简要操作说明
        /// </summary>
        public string Explain { get; set; }
    }
    /// <summary>
    /// 指派操作人信息
    /// </summary>
    public class OperationInfo
    {
        /// <summary>
        /// 操作员员工编号
        /// </summary>
        public string EmployeeNo { get; set; }

        /// <summary>
        /// 指派时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ProduceTime { get; set; }

        /// <summary>
        /// 接单时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ReceivingTime { get; set; }

        /// <summary>
        /// 结单时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? EndTime { get; set; }
    }
}
